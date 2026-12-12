// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Dto
{
    [DataContract]
    public sealed class TratamentoClassificacaoDTO : IEquatable<TratamentoClassificacaoDTO>
    {
        [DataMember(Name = "idTratamentoTributario")]
        public long? IdTratamentoTributario { get; private set; }
        [DataMember(Name = "idClassificacaoTributaria")]
        public long? IdClassificacaoTributaria { get; private set; }
        [DataMember(Name = "inIncompativelComSuspensao")]
        public bool InIncompativelComSuspensao { get; private set; }
        [DataMember(Name = "inExigeGrupoDesoneracao")]
        public bool InExigeGrupoDesoneracao { get; private set; }
        public TratamentoClassificacaoDTO(long? idTratamentoTributario, long? idClassificacaoTributaria, bool inIncompativelComSuspensao, bool inExigeGrupoDesoneracao)
        {
            IdTratamentoTributario = idTratamentoTributario;
            IdClassificacaoTributaria = idClassificacaoTributaria;
            InIncompativelComSuspensao = inIncompativelComSuspensao;
            InExigeGrupoDesoneracao = inExigeGrupoDesoneracao;
        }
        public bool Equals(TratamentoClassificacaoDTO other)
        {
            return other != null && object.Equals(IdTratamentoTributario, other.IdTratamentoTributario) && object.Equals(IdClassificacaoTributaria, other.IdClassificacaoTributaria) && object.Equals(InIncompativelComSuspensao, other.InIncompativelComSuspensao) && object.Equals(InExigeGrupoDesoneracao, other.InExigeGrupoDesoneracao);
        }
        public override bool Equals(object obj) { return Equals(obj as TratamentoClassificacaoDTO); }
        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 0;
                hash = hash * 31 + (object.Equals(IdTratamentoTributario, null) ? 0 : IdTratamentoTributario.GetHashCode());
                hash = hash * 31 + (object.Equals(IdClassificacaoTributaria, null) ? 0 : IdClassificacaoTributaria.GetHashCode());
                hash = hash * 31 + (object.Equals(InIncompativelComSuspensao, null) ? 0 : InIncompativelComSuspensao.GetHashCode());
                hash = hash * 31 + (object.Equals(InExigeGrupoDesoneracao, null) ? 0 : InExigeGrupoDesoneracao.GetHashCode());
                return hash;
            }
        }
        public override string ToString()
        {
            return "TratamentoClassificacaoDTO[" + "idTratamentoTributario=" + ((object.Equals(IdTratamentoTributario, null) ? "null" : IdTratamentoTributario.ToString())) + ", " + "idClassificacaoTributaria=" + ((object.Equals(IdClassificacaoTributaria, null) ? "null" : IdClassificacaoTributaria.ToString())) + ", " + "inIncompativelComSuspensao=" + ((InIncompativelComSuspensao.ToString().ToLowerInvariant())) + ", " + "inExigeGrupoDesoneracao=" + ((InExigeGrupoDesoneracao.ToString().ToLowerInvariant())) + "]";
        }
    }
}
