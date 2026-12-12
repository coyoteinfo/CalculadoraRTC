// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Dto
{
    [DataContract]
    public sealed class SituacaoTributariaCalculoDTO : IEquatable<SituacaoTributariaCalculoDTO>
    {
        [DataMember(Name = "id")]
        public long? Id { get; private set; }
        [DataMember(Name = "codigo")]
        public string Codigo { get; private set; }
        [DataMember(Name = "inGrupoIbsCbs")]
        public bool? InGrupoIbsCbs { get; private set; }
        [DataMember(Name = "inGrupoIbsCbsMono")]
        public bool? InGrupoIbsCbsMono { get; private set; }
        [DataMember(Name = "inGrupoReducao")]
        public bool? InGrupoReducao { get; private set; }
        [DataMember(Name = "inGrupoDiferimento")]
        public bool? InGrupoDiferimento { get; private set; }
        [DataMember(Name = "inGrupoTransferenciaCredito")]
        public bool? InGrupoTransferenciaCredito { get; private set; }
        [DataMember(Name = "inGrupoCreditoPresumidoIbsZfm")]
        public bool? InGrupoCreditoPresumidoIbsZfm { get; private set; }
        [DataMember(Name = "inGrupoAjusteCompetencia")]
        public bool? InGrupoAjusteCompetencia { get; private set; }
        public SituacaoTributariaCalculoDTO(long? id, string codigo, bool? inGrupoIbsCbs, bool? inGrupoIbsCbsMono, bool? inGrupoReducao, bool? inGrupoDiferimento, bool? inGrupoTransferenciaCredito, bool? inGrupoCreditoPresumidoIbsZfm, bool? inGrupoAjusteCompetencia)
        {
            Id = id;
            Codigo = codigo;
            InGrupoIbsCbs = inGrupoIbsCbs;
            InGrupoIbsCbsMono = inGrupoIbsCbsMono;
            InGrupoReducao = inGrupoReducao;
            InGrupoDiferimento = inGrupoDiferimento;
            InGrupoTransferenciaCredito = inGrupoTransferenciaCredito;
            InGrupoCreditoPresumidoIbsZfm = inGrupoCreditoPresumidoIbsZfm;
            InGrupoAjusteCompetencia = inGrupoAjusteCompetencia;
        }
        public bool Equals(SituacaoTributariaCalculoDTO other)
        {
            return other != null && object.Equals(Id, other.Id) && object.Equals(Codigo, other.Codigo) && object.Equals(InGrupoIbsCbs, other.InGrupoIbsCbs) && object.Equals(InGrupoIbsCbsMono, other.InGrupoIbsCbsMono) && object.Equals(InGrupoReducao, other.InGrupoReducao) && object.Equals(InGrupoDiferimento, other.InGrupoDiferimento) && object.Equals(InGrupoTransferenciaCredito, other.InGrupoTransferenciaCredito) && object.Equals(InGrupoCreditoPresumidoIbsZfm, other.InGrupoCreditoPresumidoIbsZfm) && object.Equals(InGrupoAjusteCompetencia, other.InGrupoAjusteCompetencia);
        }
        public override bool Equals(object obj) { return Equals(obj as SituacaoTributariaCalculoDTO); }
        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 0;
                hash = hash * 31 + (object.Equals(Id, null) ? 0 : Id.GetHashCode());
                hash = hash * 31 + (object.Equals(Codigo, null) ? 0 : Codigo.GetHashCode());
                hash = hash * 31 + (object.Equals(InGrupoIbsCbs, null) ? 0 : InGrupoIbsCbs.GetHashCode());
                hash = hash * 31 + (object.Equals(InGrupoIbsCbsMono, null) ? 0 : InGrupoIbsCbsMono.GetHashCode());
                hash = hash * 31 + (object.Equals(InGrupoReducao, null) ? 0 : InGrupoReducao.GetHashCode());
                hash = hash * 31 + (object.Equals(InGrupoDiferimento, null) ? 0 : InGrupoDiferimento.GetHashCode());
                hash = hash * 31 + (object.Equals(InGrupoTransferenciaCredito, null) ? 0 : InGrupoTransferenciaCredito.GetHashCode());
                hash = hash * 31 + (object.Equals(InGrupoCreditoPresumidoIbsZfm, null) ? 0 : InGrupoCreditoPresumidoIbsZfm.GetHashCode());
                hash = hash * 31 + (object.Equals(InGrupoAjusteCompetencia, null) ? 0 : InGrupoAjusteCompetencia.GetHashCode());
                return hash;
            }
        }
        public override string ToString()
        {
            return "SituacaoTributariaCalculoDTO[" + "id=" + ((object.Equals(Id, null) ? "null" : Id.ToString())) + ", " + "codigo=" + ((object.Equals(Codigo, null) ? "null" : Codigo.ToString())) + ", " + "inGrupoIbsCbs=" + ((object.Equals(InGrupoIbsCbs, null) ? "null" : InGrupoIbsCbs.Value.ToString().ToLowerInvariant())) + ", " + "inGrupoIbsCbsMono=" + ((object.Equals(InGrupoIbsCbsMono, null) ? "null" : InGrupoIbsCbsMono.Value.ToString().ToLowerInvariant())) + ", " + "inGrupoReducao=" + ((object.Equals(InGrupoReducao, null) ? "null" : InGrupoReducao.Value.ToString().ToLowerInvariant())) + ", " + "inGrupoDiferimento=" + ((object.Equals(InGrupoDiferimento, null) ? "null" : InGrupoDiferimento.Value.ToString().ToLowerInvariant())) + ", " + "inGrupoTransferenciaCredito=" + ((object.Equals(InGrupoTransferenciaCredito, null) ? "null" : InGrupoTransferenciaCredito.Value.ToString().ToLowerInvariant())) + ", " + "inGrupoCreditoPresumidoIbsZfm=" + ((object.Equals(InGrupoCreditoPresumidoIbsZfm, null) ? "null" : InGrupoCreditoPresumidoIbsZfm.Value.ToString().ToLowerInvariant())) + ", " + "inGrupoAjusteCompetencia=" + ((object.Equals(InGrupoAjusteCompetencia, null) ? "null" : InGrupoAjusteCompetencia.Value.ToString().ToLowerInvariant())) + "]";
        }
    }
}
