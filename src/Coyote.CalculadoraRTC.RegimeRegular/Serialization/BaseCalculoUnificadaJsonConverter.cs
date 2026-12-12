using System;
using System.Reflection;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.BaseCalculo;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.BaseCalculo.Enumeration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Coyote.CalculadoraRTC.RegimeRegular.Serialization
{
    internal sealed class BaseCalculoUnificadaJsonConverter : JsonConverter
    {
        public override bool CanConvert(Type type) { return type == typeof(BaseCalculoUnificadaInput); }
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            var entrada = (BaseCalculoUnificadaInput)value;
            if (entrada == null) { writer.WriteNull(); return; }
            writer.WriteStartObject();
            if (entrada.AnoFatoGerador.HasValue) { writer.WritePropertyName("anoFatoGerador"); writer.WriteValue(entrada.AnoFatoGerador.Value); }
            if (entrada.TipoDocumento.HasValue) { writer.WritePropertyName("tipoDocumento"); writer.WriteValue(entrada.TipoDocumento.Value); }
            if (entrada.Natureza != null) { writer.WritePropertyName("natureza"); serializer.Serialize(writer, entrada.Natureza); }
            if (entrada.Componentes != null)
                foreach (var p in typeof(ComponentesBaseCalculoInput).GetProperties())
                {
                    var atributo = (DataMemberAttribute)Attribute.GetCustomAttribute(p, typeof(DataMemberAttribute));
                    var valor = p.GetValue(entrada.Componentes, null);
                    if (atributo == null || valor == null) continue;
                    writer.WritePropertyName(atributo.Name); serializer.Serialize(writer, valor);
                }
            writer.WriteEndObject();
        }
        public override object ReadJson(JsonReader reader, Type type, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;
            var obj = JObject.Load(reader); var entrada = new BaseCalculoUnificadaInput(); JToken token;
            if (obj.TryGetValue("anoFatoGerador", out token)) entrada.AnoFatoGerador = token.Type == JTokenType.Null ? (int?)null : token.ToObject<int>(serializer);
            if (obj.TryGetValue("tipoDocumento", out token)) entrada.TipoDocumento = token.Type == JTokenType.Null ? (int?)null : token.ToObject<int>(serializer);
            if (obj.TryGetValue("natureza", out token)) entrada.Natureza = token.Type == JTokenType.Null ? null : token.ToObject<BaseCalculoNatureza>(serializer);
            foreach (PropertyInfo p in typeof(ComponentesBaseCalculoInput).GetProperties())
            {
                var atributo = (DataMemberAttribute)Attribute.GetCustomAttribute(p, typeof(DataMemberAttribute));
                if (atributo != null && obj.TryGetValue(atributo.Name, out token)) p.SetValue(entrada.Componentes, token.Type == JTokenType.Null ? null : token.ToObject<ExactDecimal>(serializer), null);
            }
            return entrada;
        }
    }
}
