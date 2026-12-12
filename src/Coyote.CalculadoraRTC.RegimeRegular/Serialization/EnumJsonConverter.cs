using System;
using System.Globalization;
using System.Reflection;
using Newtonsoft.Json;

namespace Coyote.CalculadoraRTC.RegimeRegular.Serialization
{
    internal sealed class EnumJsonConverter : JsonConverter
    {
        public override bool CanConvert(Type type)
        {
            type = Nullable.GetUnderlyingType(type) ?? type;
            return type.IsEnum || (type.Namespace != null && type.Namespace.StartsWith("Coyote.CalculadoraRTC.RegimeRegular.", StringComparison.Ordinal) && type.Namespace.EndsWith(".Enumeration", StringComparison.Ordinal) && type.GetMethod("Values", BindingFlags.Public | BindingFlags.Static) != null);
        }
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value == null) { writer.WriteNull(); return; }
            Type type = value.GetType();
            var codigo = CodigoNumerico(type) ? type.GetProperty("Codigo") : null;
            if (codigo != null) { writer.WriteValue(Convert.ToInt64(codigo.GetValue(value, null), CultureInfo.InvariantCulture)); return; }
            if (type.Name == "SituacaoOperacaoNfse") { writer.WriteValue((string)type.GetProperty("Valor").GetValue(value, null)); return; }
            writer.WriteValue(value.ToString());
        }
        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;
            Type type = Nullable.GetUnderlyingType(objectType) ?? objectType;
            string valor = Convert.ToString(reader.Value, CultureInfo.InvariantCulture);
            if (type.IsEnum)
            {
                if (reader.TokenType == JsonToken.Integer) { int n = Convert.ToInt32(reader.Value, CultureInfo.InvariantCulture); var values = Enum.GetValues(type); if (n >= 0 && n < values.Length) return values.GetValue(n); }
                else { try { object parsed = Enum.Parse(type, valor, false); if (Enum.IsDefined(type, parsed)) return parsed; } catch (ArgumentException) { } }
                throw new JsonSerializationException("Valor inválido para " + type.Name + ": " + valor);
            }
            var valuesMethod = type.GetMethod("Values", BindingFlags.Public | BindingFlags.Static);
            foreach (object item in (Array)valuesMethod.Invoke(null, null))
            {
                var codigo = CodigoNumerico(type) ? type.GetProperty("Codigo") : null;
                if (codigo != null && Convert.ToString(codigo.GetValue(item, null), CultureInfo.InvariantCulture) == valor) return item;
                if (type.Name == "SituacaoOperacaoNfse" && (string)type.GetProperty("Valor").GetValue(item, null) == valor) return item;
                if (codigo == null && type.Name != "SituacaoOperacaoNfse" && item.ToString() == valor) return item;
            }
            if (type.Name == "BaseCalculoNatureza" || type.Name == "PapelAtorEnum")
                return type.GetMethod("FromString", BindingFlags.Public | BindingFlags.Static).Invoke(null, new object[] { valor });
            throw new JsonSerializationException("Valor inválido para " + type.Name + ": " + valor);
        }
        private static bool CodigoNumerico(Type type)
        {
            switch (type.Name)
            {
                case "TipoEnteGovernamental": case "TipoOperacaoGovernamental":
                case "OpcaoSimplesNacional": case "RegimeApuracaoIbsCbsSN":
                case "LocalFornecimento": case "LocalIncidencia": return true;
                default: return false;
            }
        }
    }
}
