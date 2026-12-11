using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using LiveModConfig.Common.Discovery;
using LiveModConfig.Common.Systems;
using Microsoft.Xna.Framework;
using Newtonsoft.Json;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace LiveModConfig.Common.Editing;

internal static class ConfigEditor
{
    // Native SaveChanges sends the entire pending config. Avoid sending a second
    // clone of the stale active config while the previous request is in flight.
    // Native server reply messages are shown in chat; no optimistic local write.
    private sealed record PendingRequest(IReadOnlyList<(ConfigEntry Entry, object Value)> Changes, bool Complete, long SentAt);
    private static readonly Dictionary<ModConfig, PendingRequest> pendingRequests = new(ReferenceEqualityComparer.Instance);
    private static ulong lastPoll;

    internal static void ClearPending()
    {
        pendingRequests.Clear();
        lastPoll = 0;
    }

    private static bool IsWaiting(ModConfig config)
    {
        if (!pendingRequests.TryGetValue(config, out var request))
            return false;
        // Observed values are not a correlated server acknowledgement.
        bool observed = false;
        try { observed = ConfigTransactionPolicy.Observed(request.Changes, request.Complete, entry => Read(config, entry)); }
        catch { /* A failed observation is not an acknowledgement. Keep waiting until timeout. */ }
        if (observed || Stopwatch.GetElapsedTime(request.SentAt).TotalSeconds >= 5)
        {
            pendingRequests.Remove(config);
            DebugLog.Event("RequestTitle", config.FullName,
                observed ? "Observed" : "Unconfirmed");
            return false;
        }
        return true;
    }

    internal static void PollPending(Mod owner)
    {
        ulong now = Main.GameUpdateCount;
        if (pendingRequests.Count == 0 || (now >= lastPoll && now - lastPoll < 30))
            return;
        lastPoll = now;
        foreach (ModConfig config in pendingRequests.Keys.ToArray())
        {
            try { IsWaiting(config); }
            catch (Exception ex)
            {
                owner.Logger.Warn($"Live Mod Config pending check failed: {config.FullName}: {ex.GetType().Name}");
            }
        }
    }

    internal static object Read(ModConfig config, ConfigEntry entry) =>
        entry.Member switch
        {
            FieldInfo field => field.GetValue(config),
            PropertyInfo property => property.GetValue(config),
            _ => throw new NotSupportedException()
        };

    internal static bool TrySave(Mod owner, ConfigDescriptor descriptor, ConfigEntry entry,
        object proposed, out string status, bool allowUnverifiedCustomEditors = false)
    {
        status = "SaveFailed";
        ModConfig config = descriptor.Config;
        try
        {
            ConfigAccess.ClearSeriesPermissionCache();
            allowUnverifiedCustomEditors &= LiveModConfigClientConfig.Relaxed;
            if (!ConfigAccess.CanEdit(config))
            {
                status = "ReadOnly";
                return false;
            }

            if (!ConfigFilter.TryDescribe(config, entry.Member, out ConfigEntry current, allowUnverifiedCustomEditors))
                return false;

            if (!SeriesConfigControls.CanAdjust(config, current.Member) ||
                !SeriesConfigControls.IsBatchChoice(config, current.Member, proposed))
            {
                status = "DependencyDisabled";
                return false;
            }

            bool remote = ConfigAccess.IsRemoteServerConfig(config);
            if (remote && IsWaiting(config))
            {
                status = "WaitingForServer";
                return false;
            }

            if (!TryValidateValue(config, current, proposed, false, out object value, out status))
                return false;

            if (Equals(Read(config, current), value))
            {
                status = "Saved";
                return true;
            }

            // Never modify the active instance directly. SaveChanges checks the
            // load-time snapshot, persists accepted values and calls OnChanged.
            ModConfig pending = ConfigManager.GeneratePopulatedClone(config);
            if (pending == null || ReferenceEquals(pending, config))
                return false;

            Write(pending, current, value);
            // Observe the actual clone, not a second implementation of linked setters.
            bool complete = false;
            var changes = remote ? CaptureChanges(config, pending, descriptor.Entries,
                allowUnverifiedCustomEditors, out complete) : null;
            // A fresh permission check immediately before native submission.
            ConfigAccess.ClearSeriesPermissionCache();
            allowUnverifiedCustomEditors &= LiveModConfigClientConfig.Relaxed;
            if (!ConfigAccess.CanEdit(config) ||
                !ConfigFilter.TryDescribe(config, current.Member, out _, allowUnverifiedCustomEditors) ||
                !SeriesConfigControls.CanAdjust(config, current.Member))
            {
                status = "ReadOnly";
                return false;
            }
            ConfigSaveResult result = config.SaveChanges(pending, silent: true, broadcast: remote);
            if (result == ConfigSaveResult.RequestSentToServer)
            {
                pendingRequests[config] = new PendingRequest(changes ?? Array.Empty<(ConfigEntry, object)>(), complete, Stopwatch.GetTimestamp());
                status = "RequestSent";
                return true; // submitted, not accepted; active value is refreshed from the server
            }
            if (result == ConfigSaveResult.Success)
            {
                status = "Saved";
                return true;
            }

            status = result == ConfigSaveResult.NeedsReload ? "NeedsReload" : "SaveFailed";
            return false;
        }
        catch (Exception ex)
        {
            // A third-party setter/OnChanged can throw, including after persistence.
            // Do not retry automatically or claim rollback; UI reads the active value.
            owner.Logger.Warn($"Live Mod Config edit failed: {config.FullName}/{entry.Member.Name}: {ex.GetType().Name}");
            return false;
        }
        finally
        {
            DebugLog.Edit(config.FullName + "/" + entry.Member.Name, status);
        }
    }

    private static void Write(ModConfig config, ConfigEntry entry, object value)
    {
        if (entry.Member is FieldInfo field) field.SetValue(config, value);
        else if (entry.Member is PropertyInfo property) property.SetValue(config, value);
        else throw new NotSupportedException();
    }

    // Only already-discovered eligible members, only at an explicit remote
    // submission. Failed observation must not block an otherwise native edit.
    private static IReadOnlyList<(ConfigEntry Entry, object Value)> CaptureChanges(
        ModConfig active, ModConfig pending, IReadOnlyList<ConfigEntry> entries,
        bool relaxed, out bool complete)
    {
        var changes = new List<(ConfigEntry, object)>();
        complete = true;
        foreach (ConfigEntry entry in entries)
        {
            try
            {
                if (!ConfigFilter.TryDescribe(active, entry.Member, out var current, relaxed))
                    continue;
                object before = Read(active, current), after = Read(pending, current);
                if (!Equals(before, after)) changes.Add((current, after));
            }
            catch { complete = false; }
        }
        return changes;
    }

    private static bool TryValidateValue(ModConfig config, ConfigEntry current, object proposed,
        bool restoringDefault, out object value, out string status)
    {
        value = null;
        status = "SaveFailed";
        if (NumericSpec.TryCreate(current, out NumericSpec numeric))
        {
            if (proposed is not int && proposed is not float && proposed is not double)
                return false;
            double number = NumericSpec.ToNumber(proposed);
            if (!double.IsFinite(number) || number < numeric.Min || number > numeric.Max)
            {
                status = "InvalidNumber";
                return false;
            }
            // Native author defaults need not sit on the slider step grid.
            value = restoringDefault ? proposed : numeric.Normalize(number, current.ValueType);
        }
        else if (current.ValueType == typeof(bool) && proposed is bool)
            value = proposed;
        else if (current.ValueType == typeof(string) && proposed is string text)
        {
            if (AdditionalValueTypes.HasStringOptions(current))
            {
                if (!AdditionalValueTypes.Options(current).Contains(text, StringComparer.Ordinal))
                    return false;
            }
            else if (!AdditionalValueTypes.IsValidText(text))
            {
                status = "InvalidText";
                return false;
            }
            value = text;
        }
        else if (current.ValueType == typeof(Color) && proposed is Color color)
        {
            if (AdditionalValueTypes.NoAlpha(current) && Read(config, current) is Color existing)
                color.A = existing.A;
            value = color;
        }
        else if (current.ValueType.IsEnum && proposed != null &&
            proposed.GetType() == current.ValueType && Enum.IsDefined(current.ValueType, proposed))
            value = proposed;
        else
            return false;

        return true;
    }

    // Restore only the selected configuration's currently eligible scalar
    // members, not the whole mod or the search/favorites subset.
    internal static bool TryRestoreDefaults(Mod owner, ConfigDescriptor descriptor,
        out string status, bool allowUnverifiedCustomEditors)
    {
        status = "SaveFailed";
        ModConfig config = descriptor.Config;
        try
        {
            ConfigAccess.ClearSeriesPermissionCache();
            allowUnverifiedCustomEditors &= LiveModConfigClientConfig.Relaxed;
            if (!ConfigAccess.CanEdit(config))
            {
                status = "ReadOnly";
                return false;
            }

            if (ConfigAccess.IsRemoteServerConfig(config) && IsWaiting(config))
            {
                status = "WaitingForServer";
                return false;
            }

            // Same populated clone and serializer as native tML Reset().
            // Do not reset the active config or the clone we will submit.
            ModConfig defaults = ConfigManager.GeneratePopulatedClone(config);
            ModConfig pending = ConfigManager.GeneratePopulatedClone(config);
            if (defaults == null || pending == null || ReferenceEquals(defaults, config) ||
                ReferenceEquals(pending, config) || ReferenceEquals(defaults, pending))
                return false;
            JsonConvert.PopulateObject("{}", defaults, ConfigManager.serializerSettings);

            var targets = new List<(ConfigEntry Entry, object Value)>();
            foreach (ConfigEntry entry in descriptor.Entries)
            {
                // Recheck every member and effective filter at commit time.
                if (!ConfigFilter.TryDescribe(config, entry.Member, out ConfigEntry current,
                        allowUnverifiedCustomEditors))
                    return false;

                object proposed = Read(defaults, current);
                if (!TryValidateValue(config, current, proposed, true, out object value, out _))
                {
                    status = "ResetInvalidDefault";
                    return false;
                }
                targets.Add((current, value));
            }

            if (targets.All(target => Equals(Read(config, target.Entry), target.Value)))
            {
                status = "DefaultsRestored";
                return true;
            }

            // Include initially equal fields: an earlier setter may have
            // changed one. Apply once in native member order, then verify all.
            if (!ConfigTransactionPolicy.ApplyTargets(targets,
                    entry => Read(pending, entry), (entry, value) => Write(pending, entry, value)))
            {
                status = "ResetInvalidDefault";
                return false;
            }

            ConfigAccess.ClearSeriesPermissionCache();
            allowUnverifiedCustomEditors &= LiveModConfigClientConfig.Relaxed;
            if (!ConfigAccess.CanEdit(config) || targets.Any(target =>
                !ConfigFilter.TryDescribe(config, target.Entry.Member, out _, allowUnverifiedCustomEditors)))
            {
                status = "ReadOnly";
                return false;
            }

            bool remote = ConfigAccess.IsRemoteServerConfig(config);
            bool complete = false;
            var changes = remote ? CaptureChanges(config, pending, descriptor.Entries,
                allowUnverifiedCustomEditors, out complete) : null;
            ConfigSaveResult result = config.SaveChanges(pending, silent: true, broadcast: remote);
            if (result == ConfigSaveResult.RequestSentToServer)
            {
                pendingRequests[config] = new PendingRequest(changes ?? Array.Empty<(ConfigEntry, object)>(), complete, Stopwatch.GetTimestamp());
                status = "RequestSent";
                return true;
            }
            if (result == ConfigSaveResult.Success)
            {
                status = "DefaultsRestored";
                return true;
            }
            status = result == ConfigSaveResult.NeedsReload ? "NeedsReload" : "SaveFailed";
            return false;
        }
        catch (Exception ex)
        {
            owner.Logger.Warn($"Live Mod Config restore defaults failed: {config.FullName}: {ex.GetType().Name}");
            return false;
        }
        finally
        {
            DebugLog.Edit(config.FullName, status);
        }
    }
}
