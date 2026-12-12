// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Dto
{
    [DataContract]
    public sealed class ClassificacaoTributariaCalculoDTO : IEquatable<ClassificacaoTributariaCalculoDTO>
    {
        [DataMember(Name = "id")]
        public long? Id { get; private set; }
        [DataMember(Name = "codigo")]
        public string Codigo { get; private set; }
        [DataMember(Name = "tipoAliquota")]
        public string TipoAliquota { get; private set; }
        [DataMember(Name = "inGrupoMonofasiaPadrao")]
        public bool? InGrupoMonofasiaPadrao { get; private set; }
        [DataMember(Name = "inGrupoMonofasiaReten")]
        public bool? InGrupoMonofasiaReten { get; private set; }
        [DataMember(Name = "inGrupoMonofasiaRet")]
        public bool? InGrupoMonofasiaRet { get; private set; }
        [DataMember(Name = "inGrupoMonofasiaDiferimento")]
        public bool? InGrupoMonofasiaDiferimento { get; private set; }
        [DataMember(Name = "inGrupoReducao")]
        public bool? InGrupoReducao { get; private set; }
        public ClassificacaoTributariaCalculoDTO(long? id, string codigo, string tipoAliquota, bool? inGrupoMonofasiaPadrao, bool? inGrupoMonofasiaReten, bool? inGrupoMonofasiaRet, bool? inGrupoMonofasiaDiferimento, bool? inGrupoReducao)
        {
            Id = id;
            Codigo = codigo;
            TipoAliquota = tipoAliquota;
            InGrupoMonofasiaPadrao = inGrupoMonofasiaPadrao;
            InGrupoMonofasiaReten = inGrupoMonofasiaReten;
            InGrupoMonofasiaRet = inGrupoMonofasiaRet;
            InGrupoMonofasiaDiferimento = inGrupoMonofasiaDiferimento;
            InGrupoReducao = inGrupoReducao;
        }
        public bool Equals(ClassificacaoTributariaCalculoDTO other)
        {
            return other != null && object.Equals(Id, other.Id) && object.Equals(Codigo, other.Codigo) && object.Equals(TipoAliquota, other.TipoAliquota) && object.Equals(InGrupoMonofasiaPadrao, other.InGrupoMonofasiaPadrao) && object.Equals(InGrupoMonofasiaReten, other.InGrupoMonofasiaReten) && object.Equals(InGrupoMonofasiaRet, other.InGrupoMonofasiaRet) && object.Equals(InGrupoMonofasiaDiferimento, other.InGrupoMonofasiaDiferimento) && object.Equals(InGrupoReducao, other.InGrupoReducao);
        }
        public override bool Equals(object obj) { return Equals(obj as ClassificacaoTributariaCalculoDTO); }
        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 0;
                hash = hash * 31 + (object.Equals(Id, null) ? 0 : Id.GetHashCode());
                hash = hash * 31 + (object.Equals(Codigo, null) ? 0 : Codigo.GetHashCode());
                hash = hash * 31 + (object.Equals(TipoAliquota, null) ? 0 : TipoAliquota.GetHashCode());
                hash = hash * 31 + (object.Equals(InGrupoMonofasiaPadrao, null) ? 0 : InGrupoMonofasiaPadrao.GetHashCode());
                hash = hash * 31 + (object.Equals(InGrupoMonofasiaReten, null) ? 0 : InGrupoMonofasiaReten.GetHashCode());
                hash = hash * 31 + (object.Equals(InGrupoMonofasiaRet, null) ? 0 : InGrupoMonofasiaRet.GetHashCode());
                hash = hash * 31 + (object.Equals(InGrupoMonofasiaDiferimento, null) ? 0 : InGrupoMonofasiaDiferimento.GetHashCode());
                hash = hash * 31 + (object.Equals(InGrupoReducao, null) ? 0 : InGrupoReducao.GetHashCode());
                return hash;
            }
        }
        public override string ToString()
        {
            return "ClassificacaoTributariaCalculoDTO[" + "id=" + ((object.Equals(Id, null) ? "null" : Id.ToString())) + ", " + "codigo=" + ((object.Equals(Codigo, null) ? "null" : Codigo.ToString())) + ", " + "tipoAliquota=" + ((object.Equals(TipoAliquota, null) ? "null" : TipoAliquota.ToString())) + ", " + "inGrupoMonofasiaPadrao=" + ((object.Equals(InGrupoMonofasiaPadrao, null) ? "null" : InGrupoMonofasiaPadrao.Value.ToString().ToLowerInvariant())) + ", " + "inGrupoMonofasiaReten=" + ((object.Equals(InGrupoMonofasiaReten, null) ? "null" : InGrupoMonofasiaReten.Value.ToString().ToLowerInvariant())) + ", " + "inGrupoMonofasiaRet=" + ((object.Equals(InGrupoMonofasiaRet, null) ? "null" : InGrupoMonofasiaRet.Value.ToString().ToLowerInvariant())) + ", " + "inGrupoMonofasiaDiferimento=" + ((object.Equals(InGrupoMonofasiaDiferimento, null) ? "null" : InGrupoMonofasiaDiferimento.Value.ToString().ToLowerInvariant())) + ", " + "inGrupoReducao=" + ((object.Equals(InGrupoReducao, null) ? "null" : InGrupoReducao.Value.ToString().ToLowerInvariant())) + "]";
        }
    }
}
