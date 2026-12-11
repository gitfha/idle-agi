using System;
using IdleAGI.Core.Economy;

namespace IdleAGI.Core.Numbers
{
    /// <summary>Formats an amount in its currency's style: FLOP for Compute, RP for Research, $ for Funding.</summary>
    public static class CurrencyFormatter
    {
        public static string Format(Currency currency, double amount, bool scientific = false)
        {
            switch (currency)
            {
                case Currency.Compute:
                    return NumberFormatter.FormatFlop(amount, scientific);
                case Currency.Research:
                    return NumberFormatter.FormatShort(amount, scientific) + " RP";
                case Currency.Funding:
                    return "$" + NumberFormatter.FormatShort(amount, scientific);
                default:
                    throw new ArgumentOutOfRangeException(nameof(currency), currency, null);
            }
        }

        public static string FormatRate(Currency currency, double perSecond, bool scientific = false)
        {
            return Format(currency, perSecond, scientific) + "/s";
        }
    }
}
