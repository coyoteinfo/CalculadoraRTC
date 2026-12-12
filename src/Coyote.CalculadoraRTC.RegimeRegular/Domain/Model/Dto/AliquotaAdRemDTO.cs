// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Dto
{
    [DataContract]
    public sealed class AliquotaAdRemDTO : IEquatable<AliquotaAdRemDTO>
    {
        [DataMember(Name = "valor")]
        public ExactDecimal Valor { get; private set; }
        [DataMember(Name = "unidadeMedida")]
        public string UnidadeMedida { get; private set; }
        public AliquotaAdRemDTO(ExactDecimal valor, string unidadeMedida)
        {
            Valor = valor;
            UnidadeMedida = unidadeMedida;
        }
        public bool Equals(AliquotaAdRemDTO other)
        {
            return other != null && object.Equals(Valor, other.Valor) && object.Equals(UnidadeMedida, other.UnidadeMedida);
        }
        public override bool Equals(object obj) { return Equals(obj as AliquotaAdRemDTO); }
        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 0;
                hash = hash * 31 + (object.Equals(Valor, null) ? 0 : Valor.GetHashCode());
                hash = hash * 31 + (object.Equals(UnidadeMedida, null) ? 0 : UnidadeMedida.GetHashCode());
                return hash;
            }
        }
        public override string ToString()
        {
            return "AliquotaAdRemDTO[" + "valor=" + ((object.Equals(Valor, null) ? "null" : Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception.FormatacaoMensagem.Formatar("%s", Valor))) + ", " + "unidadeMedida=" + ((object.Equals(UnidadeMedida, null) ? "null" : UnidadeMedida.ToString())) + "]";
        }
    }
}
