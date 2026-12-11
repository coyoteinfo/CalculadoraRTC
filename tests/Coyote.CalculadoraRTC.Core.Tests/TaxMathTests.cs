// Cases adapted from Receita Federal do Brasil (c) 2026, MIT.
using System.Globalization;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.Core.Tests
{
    public class TaxMathTests
    {
        private const string IntegralCbs = "1.6839379378389463610262954";
        private static ExactDecimal D(string value) { return ExactDecimal.Parse(value); }

        [Fact]
        public void OfficialExactArithmeticAndPercentageCases()
        {
            Assert.Equal(D("1.51554414405505172492366586"), TaxMath.Multiply(D("0.9"), D(IntegralCbs)));
            Assert.Equal(D("0.90"), TaxMath.Subtract(ExactDecimal.One, D("0.10")));
            var fraction = TaxMath.PercentToFraction(D(IntegralCbs));
            Assert.Equal(D("0.016839379378389463610262954"), fraction);
            Assert.Equal(D(IntegralCbs), TaxMath.FractionToPercent(fraction));
            Assert.Equal(D("16631.49"), TaxMath.RoundFiscalValue(TaxMath.Multiply(D("987654.32"), fraction)));
        }

        [Fact]
        public void OfficialNearMidpointIsNotRoundedUpEarly()
        {
            var exact = TaxMath.Multiply(TaxMath.Multiply(D("32902.73"), D("0.5")), TaxMath.PercentToFraction(D("1.3663")));
            Assert.Equal(D("224.774999995"), exact);
            Assert.Equal(D("224.77"), TaxMath.RoundFiscalValue(exact));
        }

        [Theory]
        [InlineData("2.005", "2.00")]
        [InlineData("2.015", "2.02")]
        [InlineData("-2.005", "-2.00")]
        [InlineData("-2.015", "-2.02")]
        [InlineData("0", "0.00")]
        [InlineData("-0.005", "0.00")]
        [InlineData("9999999999999.995", "10000000000000.00")]
        [InlineData("2.00500000000000000000000000000000001", "2.01")]
        [InlineData("2.00499999999999999999999999999999999", "2.00")]
        public void FiscalValuesUseHalfEven(string value, string expected)
        { Assert.Equal(D(expected), TaxMath.RoundFiscalValue(D(value))); }

        [Theory]
        [InlineData("0.12345", "0.1234")]
        [InlineData("0.12355", "0.1236")]
        [InlineData("8.8", "8.8000")]
        [InlineData("3.52492", "3.5249")]
        public void OfficialPublishedRateCases(string value, string expected)
        { Assert.Equal(D(expected), TaxMath.RoundPublishedRate(D(value))); }

        [Fact]
        public void OfficialDocumentRateAndTotals()
        {
            Assert.Equal(D("1.68"), TaxMath.RoundRate(D(IntegralCbs), 2));
            var value = D(IntegralCbs);
            Assert.Same(value, TaxMath.RoundRate(value, null));
            Assert.Equal(D("6.41"), TaxMath.Total(new[] { D("2.00"), D("4.41") }));
            Assert.Equal(ExactDecimal.Zero, TaxMath.Total(Array.Empty<ExactDecimal>()));
        }

        [Theory]
        [InlineData("804.37", "804.37")]
        [InlineData("0", "0.00")]
        [InlineData("0E-8", "0.00")]
        public void OfficialCurrencyFormatting(string value, string expected)
        { Assert.Equal(expected, TaxMath.FormatCurrency(D(value))); }

        [Theory]
        [InlineData(IntegralCbs, "1.6839")]
        [InlineData("0.01867380622521988789135487", "0.0187")]
        [InlineData("2.8780", "2.878")]
        [InlineData("0.2080", "0.208")]
        [InlineData("0.2000", "0.20")]
        [InlineData("0", "0.00")]
        [InlineData("60.0000", "60.00")]
        public void OfficialRateFormatting(string value, string expected)
        { Assert.Equal(expected, TaxMath.FormatRate(D(value))); }

        [Theory]
        [InlineData("1000.000", "1000")]
        [InlineData("55.55", "55.5500")]
        [InlineData("0.0001", "0.0001")]
        [InlineData("1.00001", "1.0000")]
        public void QuantityFormattingChecksIntegerBeforeRounding(string value, string expected)
        { Assert.Equal(expected, TaxMath.FormatQuantity(D(value))); }

        [Fact]
        public void OfficialAllocationCases()
        {
            foreach (var row in new[] { new[] { "1.80", "0.55", "0.71", "0.54" }, new[] { "0.20", "0.06", "0.08", "0.06" } })
            {
                var exact = new[] { "10", "13", "10" }.Select(v => TaxMath.Divide(D(row[0]).Multiply(D(v)), D("33"))).ToList();
                Assert.Equal(row.Skip(1).Select(D), TaxMath.AllocateFiscalValue(exact));
            }
            Assert.Empty(TaxMath.AllocateFiscalValue(new List<ExactDecimal>()));
            Assert.Equal(new[] { D("0.00"), D("0.00") }, TaxMath.AllocateFiscalValue(new[] { D("0"), D("0") }));
            Assert.Equal(new[] { D("2.00") }, TaxMath.AllocateFiscalValue(new[] { D("2.005") }));
            Assert.Equal(new[] { D("0.01"), D("0.00"), D("0.00") },
                TaxMath.AllocateFiscalValue(new[] { D("0.0033333333"), D("0.0033333333"), D("0.0033333333") }));
        }

        [Fact]
        public void AllocationAndFormattingPropertiesWithFixedSeed()
        {
            var random = new Random(20261117);
            for (int sample = 0; sample < 2000; sample++)
            {
                var values = Enumerable.Range(0, random.Next(1, 13)).Select(_ =>
                    new ExactDecimal(random.Next(5000000), 6)).ToList();
                var shares = TaxMath.AllocateFiscalValue(values);
                Assert.Equal(TaxMath.RoundFiscalValue(TaxMath.Total(values)), TaxMath.Total(shares));
                for (int i = 0; i < shares.Count; i++)
                {
                    Assert.Equal(2, shares[i].Scale);
                    var difference = shares[i].Subtract(values[i]);
                    Assert.True(difference.CompareTo(D("-0.01")) > 0 && difference.CompareTo(D("0.01")) < 0);
                    Assert.Equal(0, shares[i].CompareTo(D(TaxMath.FormatCurrency(shares[i]))));
                    var rate = TaxMath.RoundPublishedRate(values[i]);
                    Assert.Equal(0, rate.CompareTo(D(TaxMath.FormatRate(rate))));
                }
            }
        }

        [Fact]
        public void OfficialNullPropagationAndDotNetExceptions()
        {
            Assert.Null(TaxMath.Multiply(null, ExactDecimal.One));
            Assert.Null(TaxMath.Multiply(ExactDecimal.One, null));
            Assert.Null(TaxMath.Subtract(null, ExactDecimal.One));
            Assert.Null(TaxMath.Subtract(ExactDecimal.One, null));
            Assert.Null(TaxMath.Divide(null, ExactDecimal.One));
            Assert.Null(TaxMath.Divide(ExactDecimal.One, null));
            Assert.Null(TaxMath.PercentToFraction(null));
            Assert.Null(TaxMath.FractionToPercent(null));
            Assert.Null(TaxMath.RoundFiscalValue(null));
            Assert.Null(TaxMath.RoundPublishedRate(null));
            Assert.Null(TaxMath.RoundRate(null, 2));
            Assert.Throws<DivideByZeroException>(() => TaxMath.Divide(ExactDecimal.One, ExactDecimal.Zero));
            Assert.Throws<ArgumentNullException>(() => TaxMath.Total(null));
            Assert.Throws<ArgumentNullException>(() => TaxMath.Total(new ExactDecimal[] { null! }));
            Assert.Throws<ArgumentNullException>(() => TaxMath.FormatCurrency(null));
            Assert.Throws<ArgumentNullException>(() => TaxMath.FormatRate(null));
            Assert.Throws<ArgumentNullException>(() => TaxMath.FormatQuantity(null));
        }
    }
}
