// Adaptado da Receita Federal do Brasil, MIT (2026).
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.Calculadora.Enumeration;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class TransferenciaCreditoDomain
    {
        [DataMember(Name = "vIBS", EmitDefaultValue = false)]
        public ExactDecimal VIBS { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "vCBS", EmitDefaultValue = false)]
        public ExactDecimal VCBS { get; set; } = ExactDecimal.Zero;
        public static BuilderImpl Builder() { return new BuilderImpl(); }
        public sealed class BuilderImpl
        {
            private ExactDecimal _vIBS = ExactDecimal.Zero;
            private ExactDecimal _vCBS = ExactDecimal.Zero;
            public BuilderImpl VIBS(ExactDecimal value) { _vIBS = value; return this; }
            public BuilderImpl VCBS(ExactDecimal value) { _vCBS = value; return this; }
            public TransferenciaCreditoDomain Build() { return new TransferenciaCreditoDomain { VIBS = _vIBS, VCBS = _vCBS }; }
        }
    }
}
