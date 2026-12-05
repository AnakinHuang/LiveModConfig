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

internal readonly record struct NumericSpec(double Min, double Max, double Step)
{
    internal static bool TryCreate(ConfigEntry entry, out NumericSpec spec)
    {
        spec = default;
        if (entry.ValueType != typeof(int) && entry.ValueType != typeof(float) &&
            entry.ValueType != typeof(double))
            return false;

        // Only expose numbers with an explicitly declared finite range in v0.2.
        // A generic editor must not invent a potentially unsafe range.
        var range = entry.Member.GetCustomAttribute<RangeAttribute>();
        if (range == null)
            return false;

        double min = ToNumber(range.Min);
        double max = ToNumber(range.Max);
        var increment = entry.Member.GetCustomAttribute<IncrementAttribute>();
        double step = increment == null
            ? (entry.ValueType == typeof(int) ? 1d : 0.01d)
            : ToNumber(increment.Increment);

        if (!double.IsFinite(min) || !double.IsFinite(max) || !double.IsFinite(step) ||
            !double.IsFinite(max - min) || max <= min || step <= 0 ||
            !double.IsFinite((max - min) / step) ||
            (entry.ValueType == typeof(int) &&
             (min < int.MinValue || max > int.MaxValue || min != Math.Truncate(min) ||
              max != Math.Truncate(max) || step != Math.Truncate(step))) ||
            (entry.ValueType == typeof(float) &&
             (!float.IsFinite((float)min) || !float.IsFinite((float)max))))
            return false;

        spec = new NumericSpec(min, max, step);
        return true;
    }

    // A float attribute such as 0.1f means the decimal step 0.1, not
    // the longer binary approximation obtained by widening it to double.
    // Round-trip text preserves the original float, including tiny values.
    internal static double ToNumber(object value) =>
        value is float single
            ? double.Parse(single.ToString("R", CultureInfo.InvariantCulture),
                NumberStyles.Float, CultureInfo.InvariantCulture)
            : Convert.ToDouble(value, CultureInfo.InvariantCulture);

    private static bool TryExactDecimal(double value, out decimal result) =>
        decimal.TryParse(value.ToString("R", CultureInfo.InvariantCulture),
            NumberStyles.Float, CultureInfo.InvariantCulture, out result) &&
        (double)result == value;

    private double Snap(double value)
    {
        // For ordinary decimal ranges, snap exactly on the declared grid.
        // Do not use an arbitrary epsilon: small legitimate steps must survive.
        if (TryExactDecimal(Min, out decimal min) &&
            TryExactDecimal(Max, out decimal max) &&
            TryExactDecimal(Step, out decimal step) && step > 0 &&
            TryExactDecimal(value, out decimal number))
        {
            try
            {
                decimal snapped = min + decimal.Round((number - min) / step,
                    0, MidpointRounding.AwayFromZero) * step;
                return (double)Math.Clamp(snapped, min, max);
            }
            catch (OverflowException)
            {
                // Valid extreme ranges may exceed decimal arithmetic.
            }
        }

        // Preserve support for finite ranges/steps outside decimal's domain.
        return Math.Clamp(Min + Math.Round((value - Min) / Step,
            MidpointRounding.AwayFromZero) * Step, Min, Max);
    }

    internal double Next(double value, int direction)
    {
        if (TryExactDecimal(value, out decimal number) &&
            TryExactDecimal(Step, out decimal step) && step > 0)
        {
            try
            {
                return Math.Clamp((double)(number + direction * step), Min, Max);
            }
            catch (OverflowException) { }
        }
        return Math.Clamp(value + direction * Step, Min, Max);
    }

    internal object Normalize(double value, Type type)
    {
        if (!double.IsFinite(value))
            throw new ArgumentOutOfRangeException(nameof(value));
        // Both declared endpoints are legal, even if the interval is not
        // divisible by Step (e.g. 0..104, step 10). Keep normalization
        // idempotent at these endpoints when the editor validates again.
        if (value <= Min)
            value = Min;
        else if (value >= Max)
            value = Max;
        else
            value = Snap(value);
        if (type == typeof(int))
            return checked((int)Math.Round(value));
        if (type == typeof(float))
            return (float)value;
        return value;
    }
}

internal static class ConfigEditor
{
    // Native SaveChanges sends the entire pending config. Avoid sending a second
    // clone of the stale active config while the previous request is in flight.
    // Native server reply messages are shown in chat; no optimistic local write.
    private sealed record PendingRequest(IReadOnlyList<(ConfigEntry Entry, object Value)> Changes, long SentAt);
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
        bool observed = request.Changes.All(change => Equals(Read(config, change.Entry), change.Value));
        if (observed || Stopwatch.GetElapsedTime(request.SentAt).TotalSeconds >= 5)
        {
            pendingRequests.Remove(config);
            DebugLog.Event("RequestTitle", config.FullName,
                DebugLog.L(observed ? "Observed" : "Unconfirmed"));
            return false;
        }
        return true;
    }

    internal static void PollPending(Mod owner)
    {
        ulong now = Main.GameUpdateCount;
        if (pendingRequests.Count == 0 || now - lastPoll < 30)
            return;
        lastPoll = now;
        foreach (ModConfig config in pendingRequests.Keys.ToArray())
        {
            try { IsWaiting(config); }
            catch (Exception ex)
            {
                pendingRequests.Remove(config);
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

    internal static bool TrySave(Mod owner, ModConfig config, ConfigEntry entry,
        object proposed, out string status, bool allowUnverifiedCustomEditors = false)
    {
        status = "SaveFailed";
        try
        {
            if (!ConfigAccess.CanEdit(config))
            {
                status = "ReadOnly";
                return false;
            }

            if (!ConfigFilter.TryDescribe(config, entry.Member, out ConfigEntry current, allowUnverifiedCustomEditors))
                return false;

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

            switch (current.Member)
            {
                case FieldInfo field:
                    field.SetValue(pending, value);
                    break;
                case PropertyInfo property:
                    property.SetValue(pending, value);
                    break;
                default:
                    return false;
            }

            ConfigSaveResult result = config.SaveChanges(pending, silent: true, broadcast: remote);
            if (result == ConfigSaveResult.RequestSentToServer)
            {
                pendingRequests[config] = new PendingRequest(new[] { (current, value) }, Stopwatch.GetTimestamp());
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

            var changes = new List<(ConfigEntry Entry, object Value)>();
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
                if (!Equals(Read(config, current), value))
                    changes.Add((current, value));
            }

            if (changes.Count == 0)
            {
                status = "DefaultsRestored";
                return true;
            }

            foreach (var change in changes)
            {
                switch (change.Entry.Member)
                {
                    case FieldInfo field:
                        field.SetValue(pending, change.Value);
                        break;
                    case PropertyInfo property:
                        property.SetValue(pending, change.Value);
                        break;
                    default:
                        return false;
                }
            }

            // Detect a setter that rejects or changes a requested value.
            // Do not submit a partially applied batch.
            if (changes.Any(change => !Equals(Read(pending, change.Entry), change.Value)))
            {
                status = "ResetInvalidDefault";
                return false;
            }
            if (!ConfigAccess.CanEdit(config))
            {
                status = "ReadOnly";
                return false;
            }

            bool remote = ConfigAccess.IsRemoteServerConfig(config);
            ConfigSaveResult result = config.SaveChanges(pending, silent: true, broadcast: remote);
            if (result == ConfigSaveResult.RequestSentToServer)
            {
                pendingRequests[config] = new PendingRequest(changes, Stopwatch.GetTimestamp());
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
