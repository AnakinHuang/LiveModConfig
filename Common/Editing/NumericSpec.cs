using System;
using System.Globalization;
using System.Reflection;
using LiveModConfig.Common.Discovery;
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
                // On signed grids containing zero, a negative half step
                // should round away from zero just like a positive one.
                // Shifted grids retain their declared origin.
                decimal origin = min < 0 && max >= 0 && min % step == 0 ? 0 : min;
                decimal snapped = origin + decimal.Round((number - origin) / step,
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
                // Max may be a legal endpoint between grid ticks. A single
                // minus click should go 104 -> 100, not 104 -> 94 -> 90.
                if (direction == -1 && value == Max && TryExactDecimal(Min, out decimal min))
                {
                    decimal remainder = (number - min) % step;
                    if (remainder != 0)
                        return (double)(number - remainder);
                }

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
