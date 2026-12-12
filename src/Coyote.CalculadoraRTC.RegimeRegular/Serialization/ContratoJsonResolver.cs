using System;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Coyote.CalculadoraRTC.RegimeRegular.Serialization
{
    internal sealed class ContratoJsonResolver : DefaultContractResolver
    {
        protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
        {
            var property = base.CreateProperty(member, memberSerialization);
            string formato;
            if (MapeamentoRoc.Formatos.TryGetValue(member.DeclaringType.Name + "." + property.PropertyName, out formato))
                property.Converter = formato == "moeda" || formato == "aliquota" || formato == "quantidade" ? (Newtonsoft.Json.JsonConverter)new ExactDecimalJsonConverter(formato) : new CodigoFiscalJsonConverter(formato);
            string[] ordem;
            if (MapeamentoRoc.Ordem.TryGetValue(member.DeclaringType.Name, out ordem))
            {
                int i = Array.IndexOf(ordem, property.PropertyName);
                if (i >= 0) property.Order = i;
            }
            var anterior = property.ShouldSerialize;
            property.ShouldSerialize = o => (anterior == null || anterior(o)) && property.ValueProvider.GetValue(o) != null;
            return property;
        }
    }
}
