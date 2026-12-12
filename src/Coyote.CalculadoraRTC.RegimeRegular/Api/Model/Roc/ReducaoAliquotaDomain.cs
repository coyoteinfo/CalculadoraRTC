// Adaptado da Receita Federal do Brasil, MIT (2026).
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class ReducaoAliquotaDomain
    {
        [DataMember(Name = "pRedAliq", EmitDefaultValue = false)]
        public ExactDecimal PRedAliq { get; set; }
        [DataMember(Name = "pAliqEfet", EmitDefaultValue = false)]
        public ExactDecimal PAliqEfet { get; set; }
        public static BuilderImpl Builder() { return new BuilderImpl(); }
        public sealed class BuilderImpl
        {
            private ExactDecimal _PRedAliq;
            private ExactDecimal _PAliqEfet;
            public BuilderImpl PRedAliq(ExactDecimal value) { _PRedAliq = value; return this; }
            public BuilderImpl PAliqEfet(ExactDecimal value) { _PAliqEfet = value; return this; }
            public ReducaoAliquotaDomain Build() { return new ReducaoAliquotaDomain { PRedAliq = _PRedAliq, PAliqEfet = _PAliqEfet }; }
        }
    }
}
