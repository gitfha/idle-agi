using System;
using System.Globalization;

namespace IdleAGI.Core.Numbers
{
    /// <summary>
    /// Turns large doubles into short, phone-friendly strings (GDD: Number display).
    /// Values are truncated, never rounded up, so the UI never shows more than the player has.
    /// </summary>
    public static class NumberFormatter
    {
        // SI prefixes up to quetta (10^30), the newest ones.
        private static readonly string[] SiPrefixes = { "", "k", "M", "G", "T", "P", "E", "Z", "Y", "R", "Q" };

        // Generic idle suffixes for non-compute values (Research etc.).
        private static readonly string[] ShortSuffixes = { "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc" };

        // Tongue-in-cheek units past quetta. Placeholder magnitudes: tune with design.
        private const double DysonFlop = 1e33;
        private const double MatrioshkaFlop = 1e36;
        private const double FunUnitLimit = 1e39;

        /// <summary>Formats an amount of compute in FLOP with SI prefixes, e.g. "1.23 MFLOP".</summary>
        public static string FormatFlop(double value, bool scientific = false, CultureInfo culture = null)
        {
            culture = culture ?? CultureInfo.InvariantCulture;
            if (!IsFinite(value))
            {
                return "∞ FLOP";
            }

            double abs = Math.Abs(value);
            if (scientific && abs >= 1000d)
            {
                return FormatScientific(value, culture) + " FLOP";
            }

            if (abs >= FunUnitLimit)
            {
                return FormatScientific(value, culture) + " FLOP";
            }

            if (abs >= MatrioshkaFlop)
            {
                return FormatMantissa(value / MatrioshkaFlop, culture) + " Matrioshkas";
            }

            if (abs >= DysonFlop)
            {
                return FormatMantissa(value / DysonFlop, culture) + " Dysons";
            }

            return FormatWithSuffixes(value, SiPrefixes, culture, " ", "FLOP");
        }

        /// <summary>Formats a generic amount with short suffixes, e.g. "4.56K".</summary>
        public static string FormatShort(double value, bool scientific = false, CultureInfo culture = null)
        {
            culture = culture ?? CultureInfo.InvariantCulture;
            if (!IsFinite(value))
            {
                return "∞";
            }

            double abs = Math.Abs(value);
            int maxGroup = ShortSuffixes.Length - 1;
            if ((scientific && abs >= 1000d) || abs >= Math.Pow(1000d, maxGroup + 1))
            {
                return FormatScientific(value, culture);
            }

            return FormatWithSuffixes(value, ShortSuffixes, culture, string.Empty, string.Empty);
        }

        /// <summary>Formats a duration in seconds as e.g. "6h 12m", "4m 05s" or "12s".</summary>
        public static string FormatDuration(double seconds)
        {
            if (!IsFinite(seconds) || seconds < 0d)
            {
                seconds = 0d;
            }

            long total = (long)Math.Floor(seconds);
            long hours = total / 3600;
            long minutes = (total % 3600) / 60;
            long secs = total % 60;

            if (hours > 0)
            {
                return string.Format(CultureInfo.InvariantCulture, "{0}h {1}m", hours, minutes);
            }

            if (minutes > 0)
            {
                return string.Format(CultureInfo.InvariantCulture, "{0}m {1:00}s", minutes, secs);
            }

            return string.Format(CultureInfo.InvariantCulture, "{0}s", secs);
        }

        private static string FormatWithSuffixes(double value, string[] suffixes, CultureInfo culture, string separator, string unit)
        {
            double abs = Math.Abs(value);
            if (abs < 1000d)
            {
                string small = Truncate(value, 1).ToString("0.#", culture);
                return string.IsNullOrEmpty(unit) ? small : small + " " + unit;
            }

            int group = (int)Math.Floor(Math.Log10(abs) / 3d);
            double scaled = abs / Math.Pow(1000d, group);

            // Guard against Log10 landing just under an exact power of 1000.
            if (scaled >= 1000d)
            {
                group++;
                scaled /= 1000d;
            }

            group = Math.Min(group, suffixes.Length - 1);
            scaled = abs / Math.Pow(1000d, group);

            string number = FormatMantissa(Math.Sign(value) * scaled, culture);
            return number + separator + suffixes[group] + unit;
        }

        /// <summary>Three significant digits, truncated: 1.23, 12.3, 123.</summary>
        private static string FormatMantissa(double value, CultureInfo culture)
        {
            double abs = Math.Abs(value);
            int decimals = abs < 10d ? 2 : abs < 100d ? 1 : 0;
            return Truncate(value, decimals).ToString("F" + decimals, culture);
        }

        private static string FormatScientific(double value, CultureInfo culture)
        {
            int exponent = (int)Math.Floor(Math.Log10(Math.Abs(value)));
            double mantissa = value / Math.Pow(10d, exponent);
            return Truncate(mantissa, 2).ToString("F2", culture) + "e" + exponent.ToString(CultureInfo.InvariantCulture);
        }

        private static double Truncate(double value, int decimals)
        {
            double factor = Math.Pow(10d, decimals);

            // Small epsilon so 1.15 * 100 = 114.99999 still displays as 1.15.
            return Math.Sign(value) * Math.Floor(Math.Abs(value) * factor + 1e-9) / factor;
        }

        private static bool IsFinite(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }
    }
}
