using System;
using System.Text.RegularExpressions;
using Newtonsoft.Json;

namespace Coyote.CalculadoraRTC.RegimeRegular.Serialization
{
    internal sealed class CodigoFiscalJsonConverter : JsonConverter
    {
        private readonly string tipo;
        public CodigoFiscalJsonConverter(string tipo) { this.tipo = tipo; }
        public override bool CanConvert(Type type) { return type == typeof(string); }
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            var texto = (string)value;
            if (texto == null) { writer.WriteNull(); return; }
            bool valido = tipo == "unidade" ? texto.Length >= 1 && texto.Length <= 6 : Regex.IsMatch(texto, tipo == "cst" ? @"\A[0-9]{3}\z" : @"\A[0-9]{6}\z");
            if (!valido) throw new JsonSerializationException(tipo == "unidade" ? "uTrib deve ter entre 1 e 6 caracteres" : tipo == "cst" ? "TCST deve ser uma string de exatamente 3 dígitos numéricos" : "TcClassTrib deve ser uma string de exatamente 6 dígitos numéricos");
            writer.WriteValue(texto);
        }
        public override bool CanRead { get { return false; } }
        public override object ReadJson(JsonReader reader, Type type, object existingValue, JsonSerializer serializer) { throw new NotSupportedException(); }
    }
}
