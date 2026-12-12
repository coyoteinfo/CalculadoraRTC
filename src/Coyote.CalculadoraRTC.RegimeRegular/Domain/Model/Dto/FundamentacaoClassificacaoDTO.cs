// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Dto
{
    [DataContract]
    public sealed class FundamentacaoClassificacaoDTO : IEquatable<FundamentacaoClassificacaoDTO>
    {
        [DataMember(Name = "textoCurto")]
        public string TextoCurto { get; private set; }
        [DataMember(Name = "memoriaCalculo")]
        public string MemoriaCalculo { get; private set; }
        public FundamentacaoClassificacaoDTO(string textoCurto, string memoriaCalculo)
        {
            TextoCurto = textoCurto;
            MemoriaCalculo = memoriaCalculo;
        }
        public bool Equals(FundamentacaoClassificacaoDTO other)
        {
            return other != null && object.Equals(TextoCurto, other.TextoCurto) && object.Equals(MemoriaCalculo, other.MemoriaCalculo);
        }
        public override bool Equals(object obj) { return Equals(obj as FundamentacaoClassificacaoDTO); }
        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 0;
                hash = hash * 31 + (object.Equals(TextoCurto, null) ? 0 : TextoCurto.GetHashCode());
                hash = hash * 31 + (object.Equals(MemoriaCalculo, null) ? 0 : MemoriaCalculo.GetHashCode());
                return hash;
            }
        }
        public override string ToString()
        {
            return "FundamentacaoClassificacaoDTO[" + "textoCurto=" + ((object.Equals(TextoCurto, null) ? "null" : TextoCurto.ToString())) + ", " + "memoriaCalculo=" + ((object.Equals(MemoriaCalculo, null) ? "null" : MemoriaCalculo.ToString())) + "]";
        }
    }
}
