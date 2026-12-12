using System;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Output
{
    [DataContract]
    public class GrupoEtapaMonofasiaOutput
    {
        [DataMember(Name = "quantidade", EmitDefaultValue = false)] public ExactDecimal Quantidade { get; set; }
        [DataMember(Name = "aliquotaAdRem", EmitDefaultValue = false)] public ExactDecimal AliquotaAdRem { get; set; }
        [DataMember(Name = "valor", EmitDefaultValue = false)] public ExactDecimal Valor { get; set; }

        public static GrupoEtapaMonofasiaOutput Merge(GrupoEtapaMonofasiaOutput g1, GrupoEtapaMonofasiaOutput g2)
        {
            if (g1 == null) return g2;
            if (g2 == null) return g1;
            // O segundo argumento de requireNonNullElse é avaliado mesmo quando o primeiro não é nulo.
            if (g2.Quantidade == null) throw new ArgumentNullException("quantidade");
            if (g2.AliquotaAdRem == null) throw new ArgumentNullException("aliquotaAdRem");
            return new GrupoEtapaMonofasiaOutput { Quantidade = g1.Quantidade ?? g2.Quantidade, AliquotaAdRem = g1.AliquotaAdRem ?? g2.AliquotaAdRem, Valor = (g1.Valor ?? ExactDecimal.Zero).Add(g2.Valor ?? ExactDecimal.Zero) };
        }
        public override string ToString() { return "GrupoEtapaMonofasiaOutput(" + "quantidade=" + (Quantidade == null ? "null" : Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception.FormatacaoMensagem.Formatar("%s", Quantidade)) + ", " + "aliquotaAdRem=" + (AliquotaAdRem == null ? "null" : Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception.FormatacaoMensagem.Formatar("%s", AliquotaAdRem)) + ", " + "valor=" + (Valor == null ? "null" : Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception.FormatacaoMensagem.Formatar("%s", Valor)) + ")"; }
        public static BuilderImpl Builder() { return new BuilderImpl(); }
        public sealed class BuilderImpl
        {
            private ExactDecimal _Quantidade;
            private ExactDecimal _AliquotaAdRem;
            private ExactDecimal _Valor;
            public BuilderImpl Quantidade(ExactDecimal value) { _Quantidade = value; return this; }
            public BuilderImpl AliquotaAdRem(ExactDecimal value) { _AliquotaAdRem = value; return this; }
            public BuilderImpl Valor(ExactDecimal value) { _Valor = value; return this; }
            public GrupoEtapaMonofasiaOutput Build() { return new GrupoEtapaMonofasiaOutput { Quantidade = _Quantidade, AliquotaAdRem = _AliquotaAdRem, Valor = _Valor }; }
        }
    }
}
