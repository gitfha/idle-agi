using IdleAGI.Core.Numbers;
using NUnit.Framework;

namespace IdleAGI.Core.Tests
{
    public class NumberFormatterTests
    {
        [TestCase(0, "0 FLOP")]
        [TestCase(0.15, "0.1 FLOP")]
        [TestCase(15, "15 FLOP")]
        [TestCase(999.99, "999.9 FLOP")]
        [TestCase(1000, "1.00 kFLOP")]
        [TestCase(1234, "1.23 kFLOP")]
        [TestCase(12345, "12.3 kFLOP")]
        [TestCase(999999, "999 kFLOP")]
        [TestCase(1e6, "1.00 MFLOP")]
        [TestCase(3.14e23, "314 ZFLOP")]
        [TestCase(1e24, "1.00 YFLOP")]
        [TestCase(2e27, "2.00 RFLOP")]
        [TestCase(5e30, "5.00 QFLOP")]
        [TestCase(2e33, "2.00 Dysons")]
        [TestCase(7e36, "7.00 Matrioshkas")]
        [TestCase(1e40, "1.00e40 FLOP")]
        public void FormatFlop_UsesSiPrefixes(double value, string expected)
        {
            Assert.That(NumberFormatter.FormatFlop(value), Is.EqualTo(expected));
        }

        [Test]
        public void FormatFlop_TruncatesInsteadOfRoundingUp()
        {
            // 1.999k must not show as 2.00k, or the player would think they can afford a 2k item.
            Assert.That(NumberFormatter.FormatFlop(1999), Is.EqualTo("1.99 kFLOP"));
        }

        [Test]
        public void FormatFlop_ScientificToggle()
        {
            Assert.That(NumberFormatter.FormatFlop(123456, scientific: true), Is.EqualTo("1.23e5 FLOP"));
            Assert.That(NumberFormatter.FormatFlop(12, scientific: true), Is.EqualTo("12 FLOP"));
        }

        [TestCase(950, "950")]
        [TestCase(4560, "4.56K")]
        [TestCase(7.89e9, "7.89B")]
        [TestCase(1e12, "1.00T")]
        public void FormatShort_UsesIdleSuffixes(double value, string expected)
        {
            Assert.That(NumberFormatter.FormatShort(value), Is.EqualTo(expected));
        }

        [TestCase(5, "5s")]
        [TestCase(245, "4m 05s")]
        [TestCase(6 * 3600 + 12 * 60, "6h 12m")]
        [TestCase(-3, "0s")]
        public void FormatDuration(double seconds, string expected)
        {
            Assert.That(NumberFormatter.FormatDuration(seconds), Is.EqualTo(expected));
        }
    }
}
