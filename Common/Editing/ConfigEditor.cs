using System;
using System.Globalization;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using Microsoft.Xna.Framework;
using System.Linq;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using LiveModConfig.Common.Discovery;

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

        double min = Convert.ToDouble(range.Min, CultureInfo.InvariantCulture);
        double max = Convert.ToDouble(range.Max, CultureInfo.InvariantCulture);
        var increment = entry.Member.GetCustomAttribute<IncrementAttribute>();
        double step = increment == null
            ? (entry.ValueType == typeof(int) ? 1d : 0.01d)
            : Convert.ToDouble(increment.Increment, CultureInfo.InvariantCulture);

        if (!double.IsFinite(min) || !double.IsFinite(max) || !double.IsFinite(step) ||
            !double.IsFinite(max - min) || max <= min || step <= 0 ||
            !double.IsFinite((max - min) / step) ||
            (entry.ValueType == typeof(int) &&
             (min < int.MinValue || max > int.MaxValue || min != Math.Truncate(min) ||
              max != Math.Truncate(max) || step != Math.Truncate(step))) ||
            (entry.ValueType == typeof(float) &&
             (min < -float.MaxValue || max > float.MaxValue)))
            return false;

        spec = new NumericSpec(min, max, step);
        return true;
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
        {
            double snapped = Min + Math.Round((value - Min) / Step,
                MidpointRounding.AwayFromZero) * Step;
            value = Math.Clamp(snapped, Min, Max);
        }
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
    private sealed record PendingRequest(ConfigEntry Entry, object Value, long SentAt);
    private static readonly Dictionary<ModConfig, PendingRequest> pendingRequests = new(ReferenceEqualityComparer.Instance);

    internal static void ClearPending() => pendingRequests.Clear();

    private static bool IsWaiting(ModConfig config)
    {
        if (!pendingRequests.TryGetValue(config, out var request))
            return false;
        if (Stopwatch.GetElapsedTime(request.SentAt).TotalSeconds >= 5 ||
            Equals(Read(config, request.Entry), request.Value))
        {
            pendingRequests.Remove(config);
            return false;
        }
        return true;
    }
    internal static object Read(ModConfig config, ConfigEntry entry) =>
        entry.Member switch
        {
            FieldInfo field => field.GetValue(config),
            PropertyInfo property => property.GetValue(config),
            _ => throw new NotSupportedException()
        };

    internal static bool TrySave(Mod owner, ModConfig config, ConfigEntry entry,
        object proposed, out string status)
    {
        status = "SaveFailed";
        try
        {
            if (!ConfigAccess.CanEdit(config))
            {
                status = "ReadOnly";
                return false;
            }

            if (!ConfigFilter.TryDescribe(config, entry.Member, out ConfigEntry current))
                return false;

            bool remote = ConfigAccess.IsRemoteServerConfig(config);
            if (remote && IsWaiting(config))
            {
                status = "WaitingForServer";
                return false;
            }

            object value;
            if (NumericSpec.TryCreate(current, out NumericSpec numeric))
            {
                if (proposed is not int && proposed is not float && proposed is not double)
                    return false;
                double number = Convert.ToDouble(proposed, CultureInfo.InvariantCulture);
                if (!double.IsFinite(number) || number < numeric.Min || number > numeric.Max)
                {
                    status = "InvalidNumber";
                    return false;
                }
                value = numeric.Normalize(number, current.ValueType);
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
                pendingRequests[config] = new PendingRequest(current, value, Stopwatch.GetTimestamp());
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
    }
}
