using System;
using System.Globalization;
using System.Text;
using System.Numerics;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    internal static class FormatacaoMensagem
    {
        internal static string Formatar(string formato, params object[] argumentos)
        {
            var texto = new StringBuilder();
            int argumento = 0;
            for (int i = 0; i < formato.Length; i++)
            {
                if (formato[i] != '%') { texto.Append(formato[i]); continue; }
                if (++i >= formato.Length) throw new FormatException("Formato incompleto");
                char conversao = formato[i];
                if (conversao == '%') { texto.Append('%'); continue; }
                if (conversao == 'n') { texto.Append(Environment.NewLine); continue; }
                if (conversao != 's' && conversao != 'd') throw new FormatException("Conversão de formato inválida: " + conversao);
                if (argumento >= argumentos.Length) throw new FormatException("Argumento de formato ausente");
                object valor = argumentos[argumento++];
                if (valor == null) texto.Append("null");
                else if (valor is DateTime) texto.Append(((DateTime)valor).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                else if (valor is ExactDecimal) texto.Append(DecimalJava((ExactDecimal)valor));
                else if (valor is bool) texto.Append((bool)valor ? "true" : "false");
                else if (valor is IFormattable) texto.Append(((IFormattable)valor).ToString(null, CultureInfo.InvariantCulture));
                else texto.Append(valor.ToString());
            }
            return texto.ToString();
        }

        private static string DecimalJava(ExactDecimal valor)
        {
            string digitos = BigInteger.Abs(valor.Coefficient).ToString(CultureInfo.InvariantCulture);
            long expoente = (long)digitos.Length - valor.Scale - 1;
            if (valor.Scale >= 0 && expoente >= -6) return valor.ToString();
            string sinal = valor.Coefficient.Sign < 0 ? "-" : "";
            string mantissa = digitos.Length == 1 ? digitos : digitos.Substring(0, 1) + "." + digitos.Substring(1);
            return sinal + mantissa + "E" + (expoente >= 0 ? "+" : "") + expoente.ToString(CultureInfo.InvariantCulture);
        }
    }
}
