using System.Numerics;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.Core.Tests
{
    public class ExactDecimalTests
    {
        [Theory]
        [InlineData("1", "3", "0.3333333333333333333333333333333333")]
        [InlineData("0.0001", "3", "0.00003333333333333333333333333333333333")]
        [InlineData("-1", "3", "-0.3333333333333333333333333333333333")]
        [InlineData("1", "-3", "-0.3333333333333333333333333333333333")]
        [InlineData("1.00", "2", "0.50")]
        [InlineData("1", "2.00", "0.5")]
        [InlineData("0.00", "2", "0.00")]
        [InlineData("1000", "1", "1000")]
        [InlineData("2", "3", "0.6666666666666666666666666666666667")]
        [InlineData("12345678901234567890123456789012345", "10", "1234567890123456789012345678901234")]
        [InlineData("12345678901234567890123456789012355", "10", "1234567890123456789012345678901236")]
        [InlineData("99999999999999999999999999999999995", "10", "10000000000000000000000000000000000")]
        public void DivisionMatchesBigDecimalDecimal128(string left, string right, string expected)
        {
            var actual = TaxMath.Divide(ExactDecimal.Parse(left), ExactDecimal.Parse(right));
            // ToPlainString can hide negative scale; numeric equality is checked here.
            Assert.Equal(expected, actual.ToString());
        }

        [Theory]
        [InlineData("+1.20", "1.20", 2)]
        [InlineData(".50", "0.50", 2)]
        [InlineData("1.", "1", 0)]
        [InlineData("1E+3", "1000", -3)]
        [InlineData("1.23e-3", "0.00123", 5)]
        [InlineData("-0.00", "0.00", 2)]
        public void ParsePreservesScale(string input, string expected, int scale)
        {
            var value = ExactDecimal.Parse(input);
            Assert.Equal(expected, value.ToString());
            Assert.Equal(scale, value.Scale);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" 1")]
        [InlineData("1,20")]
        [InlineData("NaN")]
        [InlineData("1e")]
        [InlineData("1\n")]
        public void RejectsInvalidNotation(string input)
        { Assert.Throws<FormatException>(() => ExactDecimal.Parse(input)); }

        [Fact]
        public void ArbitraryPrecisionOperationsDoNotSilentlyLoseDigits()
        {
            var large = ExactDecimal.Parse("9999999999999999999999999999999999999999.1234567890123456789012345678901234");
            Assert.Equal("19999999999999999999999999999999999999998.2469135780246913578024691357802468",
                large.Multiply(ExactDecimal.Parse("2")).ToString());
            Assert.Equal(large, large.Add(ExactDecimal.One).Subtract(ExactDecimal.One));
            Assert.Equal("0.90", ExactDecimal.One.Subtract(ExactDecimal.Parse("0.10")).ToString());
            Assert.Equal("100000", TaxMath.FractionToPercent(ExactDecimal.Parse("1E+3")).ToString());
            Assert.Equal(0, TaxMath.PercentToFraction(ExactDecimal.Parse("1E+3")).Scale);
        }

        [Fact]
        public void ComparisonIsNumericButEqualityIncludesScale()
        {
            var left = ExactDecimal.Parse("1.0");
            var right = ExactDecimal.Parse("1.00");
            Assert.Equal(0, left.CompareTo(right));
            Assert.NotEqual(left, right);
            Assert.Equal(left, ExactDecimal.Parse("1.0"));
            Assert.Equal(left.GetHashCode(), ExactDecimal.Parse("1.0").GetHashCode());
            Assert.True(ExactDecimal.Parse("-2").CompareTo(left) < 0);
            Assert.True(left.CompareTo(null) > 0);
        }

        [Fact]
        public void ScaleOverflowFailsExplicitly()
        {
            Assert.Throws<OverflowException>(() => new ExactDecimal(BigInteger.One, int.MaxValue).Multiply(ExactDecimal.Parse("0.1")));
            Assert.Throws<OverflowException>(() => ExactDecimal.Parse("1e2147483648"));
            Assert.Throws<ArgumentNullException>(() => ExactDecimal.Parse(null!));
        }

        [Fact]
        public void ExtremeScalesCompareAndRoundWithoutExpansion()
        {
            var tiny = ExactDecimal.Parse("1e-2147483647");
            var huge = ExactDecimal.Parse("1e2147483647");
            var zero = new ExactDecimal(BigInteger.Zero, int.MinValue);
            Assert.Equal(0, zero.CompareTo(ExactDecimal.Zero));
            Assert.True(tiny.CompareTo(huge) < 0);
            Assert.Equal("0.00", TaxMath.RoundFiscalValue(tiny).ToString());
            Assert.Equal(0, ExactDecimal.Parse("12.0").CompareTo(ExactDecimal.Parse("1.2e1")));
            Assert.Throws<OverflowException>(() => huge.ToString());
            Assert.Throws<OverflowException>(() => huge.Add(ExactDecimal.One));
            Assert.Throws<OverflowException>(() => ExactDecimal.Parse(new string('0', 100001)));
        }
    }
}
