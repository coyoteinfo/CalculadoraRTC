using System.Globalization;
using System.Numerics;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.Core.Tests
{
    public class JavaOracleTests
    {
        public static IEnumerable<object[]> OfficialResults()
        {
            return File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "JavaOracle.tsv"))
                .Select(line => line.Split('\t').Cast<object>().ToArray());
        }

        [Theory]
        [MemberData(nameof(OfficialResults))]
        public void MatchesUnmodifiedOfficialJava(string operation, string left, string right, string expected, string scale)
        {
            var a = ExactDecimal.Parse(left);
            var b = ExactDecimal.Parse(right);
            if (scale == "-")
            {
                string text = operation switch
                {
                    "currencyText" => TaxMath.FormatCurrency(a),
                    "rateText" => TaxMath.FormatRate(a),
                    "quantityText" => TaxMath.FormatQuantity(a),
                    _ => throw new InvalidOperationException(operation)
                };
                Assert.Equal(expected, text);
                return;
            }
            var actual = operation switch
            {
                "multiply" => TaxMath.Multiply(a, b),
                "subtract" => TaxMath.Subtract(a, b),
                "divide" => TaxMath.Divide(a, b),
                "percent" => TaxMath.PercentToFraction(a),
                "fraction" => TaxMath.FractionToPercent(a),
                "fiscal" => TaxMath.RoundFiscalValue(a),
                "rate" => TaxMath.RoundPublishedRate(a),
                "tens" => TaxMath.RoundRate(a, -1),
                _ => throw new InvalidOperationException(operation)
            };
            Assert.Equal(expected, actual.ToString());
            Assert.Equal(int.Parse(scale, CultureInfo.InvariantCulture), actual.Scale);
        }
    }
}
