// Adaptado da Receita Federal do Brasil, MIT (2026).
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Output
{
    [DataContract]
    public class GrupoMonofasiaOutput
    {
        [DataMember(Name = "tributoMonofasico", EmitDefaultValue = false)]
        public GrupoEtapaMonofasiaOutput TributoMonofasico { get; set; }
        [DataMember(Name = "tributoSujeitoRetencao", EmitDefaultValue = false)]
        public GrupoEtapaMonofasiaOutput TributoSujeitoRetencao { get; set; }
        [DataMember(Name = "tributoRetido", EmitDefaultValue = false)]
        public GrupoEtapaMonofasiaOutput TributoRetido { get; set; }
        [DataMember(Name = "tributoDiferido", EmitDefaultValue = false)]
        public GrupoDiferimentoMonofasiaOutput TributoDiferido { get; set; }
        public override string ToString() { return "GrupoMonofasiaOutput(" + "tributoMonofasico=" + (TributoMonofasico == null ? "null" : TributoMonofasico.ToString()) + ", " + "tributoSujeitoRetencao=" + (TributoSujeitoRetencao == null ? "null" : TributoSujeitoRetencao.ToString()) + ", " + "tributoRetido=" + (TributoRetido == null ? "null" : TributoRetido.ToString()) + ", " + "tributoDiferido=" + (TributoDiferido == null ? "null" : TributoDiferido.ToString()) + ")"; }
        public static BuilderImpl Builder() { return new BuilderImpl(); }
        public sealed class BuilderImpl
        {
            private GrupoEtapaMonofasiaOutput _TributoMonofasico;
            private GrupoEtapaMonofasiaOutput _TributoSujeitoRetencao;
            private GrupoEtapaMonofasiaOutput _TributoRetido;
            private GrupoDiferimentoMonofasiaOutput _TributoDiferido;
            public BuilderImpl TributoMonofasico(GrupoEtapaMonofasiaOutput value) { _TributoMonofasico = value; return this; }
            public BuilderImpl TributoSujeitoRetencao(GrupoEtapaMonofasiaOutput value) { _TributoSujeitoRetencao = value; return this; }
            public BuilderImpl TributoRetido(GrupoEtapaMonofasiaOutput value) { _TributoRetido = value; return this; }
            public BuilderImpl TributoDiferido(GrupoDiferimentoMonofasiaOutput value) { _TributoDiferido = value; return this; }
            public GrupoMonofasiaOutput Build() { return new GrupoMonofasiaOutput { TributoMonofasico = _TributoMonofasico, TributoSujeitoRetencao = _TributoSujeitoRetencao, TributoRetido = _TributoRetido, TributoDiferido = _TributoDiferido }; }
        }
    }
}
