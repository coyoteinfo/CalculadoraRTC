// Adaptado da Receita Federal do Brasil, MIT (2026).
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class DiferimentoDomain
    {
        [DataMember(Name = "pDif", EmitDefaultValue = false)]
        public ExactDecimal PDif { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "vDif", EmitDefaultValue = false)]
        public ExactDecimal VDif { get; set; } = ExactDecimal.Zero;
        public static BuilderImpl Builder() { return new BuilderImpl(); }
        public sealed class BuilderImpl
        {
            private ExactDecimal _PDif = ExactDecimal.Zero;
            private ExactDecimal _VDif = ExactDecimal.Zero;
            public BuilderImpl PDif(ExactDecimal value) { _PDif = value; return this; }
            public BuilderImpl VDif(ExactDecimal value) { _VDif = value; return this; }
            public DiferimentoDomain Build() { return new DiferimentoDomain { PDif = _PDif, VDif = _VDif }; }
        }
    }
}
