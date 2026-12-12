// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Dto
{
    [DataContract]
    public sealed class AliquotaAdValoremDTO : IEquatable<AliquotaAdValoremDTO>
    {
        [DataMember(Name = "valor")]
        public ExactDecimal Valor { get; private set; }
        public AliquotaAdValoremDTO(ExactDecimal valor)
        {
            Valor = valor;
        }
        public bool Equals(AliquotaAdValoremDTO other)
        {
            return other != null && object.Equals(Valor, other.Valor);
        }
        public override bool Equals(object obj) { return Equals(obj as AliquotaAdValoremDTO); }
        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 0;
                hash = hash * 31 + (object.Equals(Valor, null) ? 0 : Valor.GetHashCode());
                return hash;
            }
        }
        public override string ToString()
        {
            return "AliquotaAdValoremDTO[" + "valor=" + ((object.Equals(Valor, null) ? "null" : Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception.FormatacaoMensagem.Formatar("%s", Valor))) + "]";
        }
    }
}
