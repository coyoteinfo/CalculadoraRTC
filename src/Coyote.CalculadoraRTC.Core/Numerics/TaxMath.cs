// Adapted from Receita Federal do Brasil (c) 2026, MIT. See THIRD-PARTY-NOTICES.txt.
using System;
using System.Collections.Generic;

namespace Coyote.CalculadoraRTC.Core.Numerics
{
    /// <summary>Shared ArredondamentoUtils policy: exact intermediates and HALF_EVEN publication.</summary>
    public static class TaxMath
    {
        public const int FiscalValueScale = 2;
        public const int MinimumRateScale = 2;
        public const int MaximumRateScale = 4;
        public const int DivisionPrecision = 34;
        public const int InputRateIntegerDigits = 3;
        public const int InputRateDecimalPlaces = 34;
        public const int InputValueIntegerDigits = 13;

        public static ExactDecimal Multiply(ExactDecimal left, ExactDecimal right)
        { return left == null || right == null ? null : left.Multiply(right); }

        public static ExactDecimal Subtract(ExactDecimal left, ExactDecimal right)
        { return left == null || right == null ? null : left.Subtract(right); }

        public static ExactDecimal Divide(ExactDecimal dividend, ExactDecimal divisor)
        { return dividend == null || divisor == null ? null : dividend.Divide(divisor, DivisionPrecision); }

        public static ExactDecimal Total(IEnumerable<ExactDecimal> values)
        {
            if (values == null) throw new ArgumentNullException("values");
            var total = ExactDecimal.Zero;
            foreach (var value in values) total = total.Add(value);
            return total;
        }

        public static ExactDecimal PercentToFraction(ExactDecimal value)
        { return value == null ? null : value.MovePoint(-2); }

        public static ExactDecimal FractionToPercent(ExactDecimal value)
        { return value == null ? null : value.MovePoint(2); }

        public static ExactDecimal RoundFiscalValue(ExactDecimal value)
        { return value == null ? null : value.SetScale(FiscalValueScale); }

        public static ExactDecimal RoundPublishedRate(ExactDecimal value)
        { return value == null ? null : value.SetScale(MaximumRateScale); }

        public static ExactDecimal RoundRate(ExactDecimal value, int? places)
        { return value == null || places == null ? value : value.SetScale(places.Value); }

        /// <summary>Input contract: non-null, non-negative shares. Ties favor the earlier share.</summary>
        public static IList<ExactDecimal> AllocateFiscalValue(IList<ExactDecimal> exactShares)
        {
            if (exactShares == null) throw new ArgumentNullException("exactShares");
            var total = RoundFiscalValue(Total(exactShares));
            var shares = new List<ExactDecimal>(exactShares.Count);
            var remainders = new List<ExactDecimal>(exactShares.Count);
            var order = new List<int>(exactShares.Count);
            for (int i = 0; i < exactShares.Count; i++)
            {
                var truncated = exactShares[i].SetScale(FiscalValueScale, true);
                shares.Add(truncated);
                remainders.Add(exactShares[i].Subtract(truncated));
                order.Add(i);
            }
            order.Sort((a, b) =>
            {
                int comparison = remainders[b].CompareTo(remainders[a]);
                return comparison == 0 ? a.CompareTo(b) : comparison;
            });
            int missingCents = checked((int)total.Subtract(Total(shares)).MovePoint(2).Coefficient);
            var cent = ExactDecimal.Parse("0.01");
            for (int k = 0; k < missingCents; k++)
            {
                int index = order[k % order.Count];
                shares[index] = shares[index].Add(cent);
            }
            return shares;
        }

        public static string FormatCurrency(ExactDecimal value)
        {
            Require(value);
            return value.SetScale(FiscalValueScale).ToString();
        }

        public static string FormatRate(ExactDecimal value)
        {
            Require(value);
            var stripped = value.SetScale(MaximumRateScale).StripTrailingZeros();
            return (stripped.Scale < MinimumRateScale ? stripped.SetScale(MinimumRateScale) : stripped).ToString();
        }

        public static string FormatQuantity(ExactDecimal value)
        {
            Require(value);
            return value.StripTrailingZeros().Scale <= 0
                ? value.SetScale(0).ToString() : value.SetScale(4).ToString();
        }

        private static void Require(ExactDecimal value)
        {
            if (value == null) throw new ArgumentNullException("value");
        }
    }
}
