using System;
using System.Globalization;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Services
{
    internal static class ConversaoDecimal
    {
        internal static ExactDecimal ParaExato(decimal? valor)
        {
            if (!valor.HasValue)
            {
                return null;
            }

            return ExactDecimal.Parse(valor.Value.ToString(CultureInfo.InvariantCulture));
        }

        internal static decimal? ParaDecimal(ExactDecimal valor)
        {
            if (valor == null)
            {
                return null;
            }

            decimal resultado = decimal.Parse(
                valor.ToString(),
                NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture);

            if (ExactDecimal.Parse(resultado.ToString(CultureInfo.InvariantCulture)).CompareTo(valor) != 0)
            {
                throw new OverflowException("O resultado nao pode ser representado exatamente como decimal.");
            }

            return resultado;
        }
    }
}
