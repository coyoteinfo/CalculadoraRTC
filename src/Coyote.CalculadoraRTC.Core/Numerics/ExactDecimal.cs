using System;
using System.Globalization;
using System.Numerics;
using System.Text.RegularExpressions;

namespace Coyote.CalculadoraRTC.Core.Numerics
{
    /// <summary>
    /// Immutable coefficient × 10^(-scale). Implements only the BigDecimal operations
    /// required by the shared RTC policy. Equality includes scale; comparison does not.
    /// </summary>
    public sealed class ExactDecimal : IComparable<ExactDecimal>, IEquatable<ExactDecimal>
    {
        // Resource budget for text parsing and expansion, far above the official field widths.
        private const int MaximumExpansion = 100000;
        public static readonly ExactDecimal Zero = new ExactDecimal(BigInteger.Zero, 0);
        public static readonly ExactDecimal One = new ExactDecimal(BigInteger.One, 0);

        public BigInteger Coefficient { get; private set; }
        public int Scale { get; private set; }

        public ExactDecimal(BigInteger coefficient, int scale)
        {
            Coefficient = coefficient;
            Scale = scale;
        }

        /// <summary>Parses invariant decimal notation, including scientific notation, without rounding.</summary>
        public static ExactDecimal Parse(string value)
        {
            if (value == null) throw new ArgumentNullException("value");
            CheckExpansion(value.Length);
            var match = Regex.Match(value, @"\A([+-]?)(?:([0-9]+)(?:\.([0-9]*))?|\.([0-9]+))(?:[eE]([+-]?[0-9]+))?\z");
            if (!match.Success) throw new FormatException("Invalid decimal value.");
            string fraction = match.Groups[4].Success ? match.Groups[4].Value : match.Groups[3].Value;
            string digits = match.Groups[2].Value + fraction;
            int exponent = match.Groups[5].Success
                ? int.Parse(match.Groups[5].Value, CultureInfo.InvariantCulture) : 0;
            int scale = checked(fraction.Length - exponent);
            var coefficient = BigInteger.Parse(match.Groups[1].Value + digits, CultureInfo.InvariantCulture);
            return new ExactDecimal(coefficient, scale);
        }

        public ExactDecimal Add(ExactDecimal other)
        {
            Require(other, "other");
            int scale = Math.Max(Scale, other.Scale);
            return new ExactDecimal(AtScale(scale) + other.AtScale(scale), scale);
        }

        public ExactDecimal Subtract(ExactDecimal other)
        {
            Require(other, "other");
            int scale = Math.Max(Scale, other.Scale);
            return new ExactDecimal(AtScale(scale) - other.AtScale(scale), scale);
        }

        public ExactDecimal Multiply(ExactDecimal other)
        {
            Require(other, "other");
            return new ExactDecimal(Coefficient * other.Coefficient, checked(Scale + other.Scale));
        }

        internal ExactDecimal MovePoint(int places)
        {
            int scale = checked(Scale - places);
            if (Coefficient.IsZero) return new ExactDecimal(BigInteger.Zero, Math.Max(0, scale));
            return scale < 0
                ? new ExactDecimal(Coefficient * Power(checked(-scale)), 0)
                : new ExactDecimal(Coefficient, scale);
        }

        internal ExactDecimal SetScale(int scale, bool truncate = false)
        {
            if (Coefficient.IsZero) return new ExactDecimal(BigInteger.Zero, scale);
            if (scale >= Scale) return new ExactDecimal(AtScale(scale), scale);
            long removed = (long)Scale - scale;
            if (removed > Digits(BigInteger.Abs(Coefficient)))
                return new ExactDecimal(BigInteger.Zero, scale);
            return new ExactDecimal(RoundQuotient(Coefficient, Power((int)removed), truncate), scale);
        }

        internal ExactDecimal Divide(ExactDecimal divisor, int precision)
        {
            Require(divisor, "divisor");
            if (divisor.Coefficient.IsZero) throw new DivideByZeroException();
            int preferredScale = checked(Scale - divisor.Scale);
            if (Coefficient.IsZero) return new ExactDecimal(BigInteger.Zero, preferredScale);
            var numerator = BigInteger.Abs(Coefficient);
            var denominator = BigInteger.Abs(divisor.Coefficient);
            int exponent = Digits(numerator) - Digits(denominator);
            bool below = exponent >= 0
                ? numerator < denominator * Power(exponent)
                : numerator * Power(checked(-exponent)) < denominator;
            if (below) exponent--;
            int shift = checked(precision - 1 - exponent);
            int scale = checked(preferredScale + shift);
            if (shift >= 0) numerator *= Power(shift);
            else denominator *= Power(checked(-shift));
            bool exact = numerator % denominator == BigInteger.Zero;
            var quotient = RoundQuotient(numerator, denominator, false);
            if (Digits(quotient) > precision)
            {
                quotient /= 10;
                scale = checked(scale - 1);
            }
            if (exact)
            {
                while (scale > preferredScale && quotient % 10 == 0)
                {
                    quotient /= 10;
                    scale--;
                }
            }
            return new ExactDecimal(quotient * Coefficient.Sign * divisor.Coefficient.Sign, scale);
        }

        internal ExactDecimal StripTrailingZeros()
        {
            if (Coefficient.IsZero) return Zero;
            var coefficient = Coefficient;
            int scale = Scale;
            while (coefficient % 10 == 0)
            {
                coefficient /= 10;
                scale = checked(scale - 1);
            }
            return new ExactDecimal(coefficient, scale);
        }

        public int CompareTo(ExactDecimal other)
        {
            if (other == null) return 1;
            if (Coefficient.Sign != other.Coefficient.Sign) return Coefficient.Sign.CompareTo(other.Coefficient.Sign);
            if (Scale == other.Scale || Coefficient.IsZero) return Coefficient.CompareTo(other.Coefficient);
            string left = BigInteger.Abs(Coefficient).ToString(CultureInfo.InvariantCulture);
            string right = BigInteger.Abs(other.Coefficient).ToString(CultureInfo.InvariantCulture);
            int magnitude = ((long)left.Length - Scale).CompareTo((long)right.Length - other.Scale);
            if (magnitude != 0) return magnitude * Coefficient.Sign;
            for (int i = 0; i < Math.Max(left.Length, right.Length); i++)
            {
                int comparison = (i < left.Length ? left[i] : '0').CompareTo(i < right.Length ? right[i] : '0');
                if (comparison != 0) return comparison * Coefficient.Sign;
            }
            return 0;
        }

        public bool Equals(ExactDecimal other)
        {
            return other != null && Scale == other.Scale && Coefficient == other.Coefficient;
        }

        public override bool Equals(object obj) { return Equals(obj as ExactDecimal); }
        public override int GetHashCode() { return Coefficient.GetHashCode() ^ Scale; }

        public override string ToString()
        {
            string digits = BigInteger.Abs(Coefficient).ToString(CultureInfo.InvariantCulture);
            string sign = Coefficient.Sign < 0 ? "-" : "";
            if (Scale <= 0 && Coefficient.IsZero) return "0";
            CheckExpansion(Scale <= 0 ? digits.Length - (long)Scale : Math.Max(digits.Length, (long)Scale + 1));
            if (Scale <= 0) return Coefficient.IsZero ? "0" : sign + digits + new string('0', checked(-Scale));
            if (digits.Length <= Scale) digits = new string('0', checked(Scale - digits.Length + 1)) + digits;
            return sign + digits.Insert(digits.Length - Scale, ".");
        }

        private BigInteger AtScale(int scale)
        {
            return Coefficient.IsZero ? BigInteger.Zero : Coefficient * Power(checked(scale - Scale));
        }

        private static BigInteger Power(int exponent)
        {
            CheckExpansion(exponent);
            return BigInteger.Pow(10, exponent);
        }

        private static void CheckExpansion(long length)
        {
            if (length > MaximumExpansion) throw new OverflowException("Decimal expansion exceeds the resource limit.");
        }
        private static int Digits(BigInteger value) { return value.ToString(CultureInfo.InvariantCulture).Length; }
        private static void Require(ExactDecimal value, string name)
        {
            if (value == null) throw new ArgumentNullException(name);
        }

        private static BigInteger RoundQuotient(BigInteger numerator, BigInteger denominator, bool truncate)
        {
            BigInteger remainder;
            var quotient = BigInteger.DivRem(numerator, denominator, out remainder);
            int comparison = (BigInteger.Abs(remainder) * 2).CompareTo(denominator);
            if (!truncate && (comparison > 0 || (comparison == 0 && !quotient.IsEven)))
                quotient += numerator.Sign;
            return quotient;
        }
    }
}
