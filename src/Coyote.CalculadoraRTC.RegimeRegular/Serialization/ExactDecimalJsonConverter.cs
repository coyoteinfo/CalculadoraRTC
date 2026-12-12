using System;
using System.Globalization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Newtonsoft.Json;

namespace Coyote.CalculadoraRTC.RegimeRegular.Serialization
{
    internal sealed class ExactDecimalJsonConverter : JsonConverter
    {
        private readonly string formato;
        public ExactDecimalJsonConverter(string formato = null) { this.formato = formato; }
        public override bool CanConvert(Type objectType) { return objectType == typeof(ExactDecimal); }
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            var numero = (ExactDecimal)value;
            if (numero == null) { writer.WriteNull(); return; }
            if (formato == null) { writer.WriteRawValue(numero.ToString()); return; }
            if (numero.CompareTo(ExactDecimal.Zero) < 0)
            {
                string nome = formato == "moeda" ? "TDec1302" : formato == "aliquota" ? "TDec_0302_04" : "TDec_1104OpRTC";
                throw new JsonSerializationException("Números negativos não são permitidos para " + nome);
            }
            writer.WriteValue(formato == "moeda" ? TaxMath.FormatCurrency(numero) : formato == "aliquota" ? TaxMath.FormatRate(numero) : TaxMath.FormatQuantity(numero));
        }
        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;
            if (reader.TokenType != JsonToken.Integer && reader.TokenType != JsonToken.Float && reader.TokenType != JsonToken.String)
                throw new JsonSerializationException("Valor decimal inválido: " + reader.TokenType);
            var text = Convert.ToString(reader.Value, CultureInfo.InvariantCulture);
            try { return ExactDecimal.Parse(text); }
            catch (Exception ex) when (ex is FormatException || ex is OverflowException || ex is ArgumentNullException)
            { throw new JsonSerializationException("Valor decimal inválido: " + text, ex); }
        }
    }
}
