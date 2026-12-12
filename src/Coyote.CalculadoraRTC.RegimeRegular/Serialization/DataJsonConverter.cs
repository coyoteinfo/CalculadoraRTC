using System;
using System.Globalization;
using System.Text.RegularExpressions;
using Newtonsoft.Json;

namespace Coyote.CalculadoraRTC.RegimeRegular.Serialization
{
    internal sealed class DataJsonConverter : JsonConverter
    {
        public override bool CanConvert(Type type) { type = Nullable.GetUnderlyingType(type) ?? type; return type == typeof(DateTime) || type == typeof(DateTimeOffset); }
        public override object ReadJson(JsonReader reader, Type type, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;
            string valor = Convert.ToString(reader.Value, CultureInfo.InvariantCulture);
            bool offset = (Nullable.GetUnderlyingType(type) ?? type) == typeof(DateTimeOffset);
            string pattern = offset ? @"\A[0-9]{4}-[0-9]{2}-[0-9]{2}T[0-9]{2}:[0-9]{2}:[0-9]{2}([+-][0-9]{2}:[0-9]{2}|Z)\z" : @"\A[0-9]{4}-[0-9]{2}-[0-9]{2}\z";
            string formato = offset ? "yyyy-MM-dd'T'HH:mm:ssXXX" : "yyyy-MM-dd";
            string exemplo = offset ? "2026-01-05T13:45:00-03:00 ou 2026-05-22T10:57:23Z" : "2026-01-05";
            DateTime data; DateTimeOffset dataOffset;
            if (Regex.IsMatch(valor ?? "", pattern))
            {
                if (!offset && DateTime.TryParseExact(valor, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out data)) return data;
                if (offset && DateTimeOffset.TryParseExact(valor, new[] { "yyyy-MM-dd'T'HH:mm:sszzz", "yyyy-MM-dd'T'HH:mm:ss'Z'" }, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out dataOffset)) return dataOffset;
            }
            string caminho = reader.Path; int ponto = caminho.LastIndexOf('.');
            string nome = ponto < 0 ? caminho : caminho.Substring(ponto + 1);
            throw new JsonSerializationException("Campo '" + nome + "' [" + valor + "] inválido. Formato esperado: '" + formato + "'. Exemplo de valor: '" + exemplo + "'");
        }
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value == null) { writer.WriteNull(); return; }
            if (value is DateTimeOffset)
            {
                var data = (DateTimeOffset)value;
                string sufixo = data.Offset == TimeSpan.Zero ? "'Z'" : "zzz";
                writer.WriteValue(data.ToString("yyyy-MM-dd'T'HH:mm:ss.FFFFFFF" + sufixo, CultureInfo.InvariantCulture));
            }
            else writer.WriteValue(((DateTime)value).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        }
    }
}
