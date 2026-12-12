using System;
using System.Globalization;
using System.Text.RegularExpressions;
using Coyote.CalculadoraRTC.Core.Numerics;
using Newtonsoft.Json;

namespace Coyote.CalculadoraRTC.RegimeRegular.Serialization
{
    /// <summary>Configuração JSON para os contratos migrados da Calculadora RTC.</summary>
    public static class CalculadoraJson
    {
        public static string Serializar(object value) { return JsonConvert.SerializeObject(value, CriarConfiguracao()); }
        public static T Desserializar<T>(string json)
        {
            VerificarPrecisaoNumerica(json);
            return JsonConvert.DeserializeObject<T>(json, CriarConfiguracao());
        }
        private static void VerificarPrecisaoNumerica(string json)
        {
            if (json == null) throw new ArgumentNullException("json");
            // O leitor Newtonsoft usa System.Decimal para tokens fracionários. Não aceitar
            // números que ele arredondaria ou cuja escala descartaria silenciosamente.
            foreach (Match token in Regex.Matches(json, "\"(?:\\\\.|[^\"\\\\])*\"|-?[0-9]+(?:\\.[0-9]+)?(?:[eE][+-]?[0-9]+)?"))
            {
                string texto = token.Value;
                if (texto[0] == '"' || (texto.IndexOf('.') < 0 && texto.IndexOf('e') < 0 && texto.IndexOf('E') < 0)) continue;
                decimal numero;
                if (!decimal.TryParse(texto, NumberStyles.Float, CultureInfo.InvariantCulture, out numero) ||
                    !ExactDecimal.Parse(texto).Equals(ExactDecimal.Parse(numero.ToString(CultureInfo.InvariantCulture))))
                    throw new JsonSerializationException("Número JSON excede a precisão ou escala suportada pelo leitor: " + texto);
            }
        }
        private static JsonSerializerSettings CriarConfiguracao()
        {
            var settings = new JsonSerializerSettings { ContractResolver = new ContratoJsonResolver(), DateParseHandling = DateParseHandling.None, FloatParseHandling = FloatParseHandling.Decimal, MissingMemberHandling = MissingMemberHandling.Ignore, NullValueHandling = NullValueHandling.Include };
            settings.Converters.Add(new BaseCalculoUnificadaJsonConverter());
            settings.Converters.Add(new ExactDecimalJsonConverter());
            settings.Converters.Add(new DataJsonConverter());
            settings.Converters.Add(new EnumJsonConverter());
            return settings;
        }
    }
}
