using System;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Output
{
    [DataContract]
    public class GrupoDiferimentoMonofasiaOutput
    {
        [DataMember(Name = "valorDiferimento", EmitDefaultValue = false)] public ExactDecimal ValorDiferimento { get; set; }
        [DataMember(Name = "percentualDiferimento", EmitDefaultValue = false)] public ExactDecimal PercentualDiferimento { get; set; }

        public static GrupoDiferimentoMonofasiaOutput Merge(GrupoDiferimentoMonofasiaOutput g1, GrupoDiferimentoMonofasiaOutput g2)
        {
            if (g1 == null) return g2;
            if (g2 == null) return g1;
            var valor = (g1.ValorDiferimento ?? ExactDecimal.Zero).Add(g2.ValorDiferimento ?? ExactDecimal.Zero);
            if (g2.PercentualDiferimento == null) throw new ArgumentNullException("percentualDiferimento");
            return new GrupoDiferimentoMonofasiaOutput { PercentualDiferimento = g1.PercentualDiferimento ?? g2.PercentualDiferimento, ValorDiferimento = valor };
        }
        public override string ToString() { return "GrupoDiferimentoMonofasiaOutput(" + "valorDiferimento=" + (ValorDiferimento == null ? "null" : Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception.FormatacaoMensagem.Formatar("%s", ValorDiferimento)) + ", " + "percentualDiferimento=" + (PercentualDiferimento == null ? "null" : Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception.FormatacaoMensagem.Formatar("%s", PercentualDiferimento)) + ")"; }
        public static BuilderImpl Builder() { return new BuilderImpl(); }
        public sealed class BuilderImpl
        {
            private ExactDecimal _ValorDiferimento;
            private ExactDecimal _PercentualDiferimento;
            public BuilderImpl ValorDiferimento(ExactDecimal value) { _ValorDiferimento = value; return this; }
            public BuilderImpl PercentualDiferimento(ExactDecimal value) { _PercentualDiferimento = value; return this; }
            public GrupoDiferimentoMonofasiaOutput Build() { return new GrupoDiferimentoMonofasiaOutput { ValorDiferimento = _ValorDiferimento, PercentualDiferimento = _PercentualDiferimento }; }
        }
    }
}
