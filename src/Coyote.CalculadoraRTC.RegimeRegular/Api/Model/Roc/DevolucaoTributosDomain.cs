// Adaptado da Receita Federal do Brasil, MIT (2026).
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.Calculadora.Enumeration;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class DevolucaoTributosDomain
    {
        [DataMember(Name = "pDevTrib", EmitDefaultValue = false)]
        public ExactDecimal PDevTrib { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "vDevTrib", EmitDefaultValue = false)]
        public ExactDecimal VDevTrib { get; set; } = ExactDecimal.Zero;
        public static BuilderImpl Builder() { return new BuilderImpl(); }
        public sealed class BuilderImpl
        {
            private ExactDecimal _pDevTrib = ExactDecimal.Zero;
            private ExactDecimal _vDevTrib = ExactDecimal.Zero;
            public BuilderImpl PDevTrib(ExactDecimal value) { _pDevTrib = value; return this; }
            public BuilderImpl VDevTrib(ExactDecimal value) { _vDevTrib = value; return this; }
            public DevolucaoTributosDomain Build() { return new DevolucaoTributosDomain { PDevTrib = _pDevTrib, VDevTrib = _vDevTrib }; }
        }
    }
}
