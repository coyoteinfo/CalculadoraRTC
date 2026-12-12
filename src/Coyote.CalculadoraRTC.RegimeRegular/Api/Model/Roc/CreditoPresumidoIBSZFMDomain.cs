// Adaptado da Receita Federal do Brasil, MIT (2026).
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.Calculadora.Enumeration;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class CreditoPresumidoIBSZFMDomain
    {
        [DataMember(Name = "competApur", EmitDefaultValue = false)]
        public string CompetApur { get; set; }
        [DataMember(Name = "tpCredPresIBSZFM", EmitDefaultValue = false)]
        public int? TpCredPresIBSZFM { get; set; }
        [DataMember(Name = "vCredPresIBSZFM", EmitDefaultValue = false)]
        public ExactDecimal VCredPresIBSZFM { get; set; } = ExactDecimal.Zero;
        public static BuilderImpl Builder() { return new BuilderImpl(); }
        public sealed class BuilderImpl
        {
            private string _competApur;
            private int? _tpCredPresIBSZFM;
            private ExactDecimal _vCredPresIBSZFM = ExactDecimal.Zero;
            public BuilderImpl CompetApur(string value) { _competApur = value; return this; }
            public BuilderImpl TpCredPresIBSZFM(int? value) { _tpCredPresIBSZFM = value; return this; }
            public BuilderImpl VCredPresIBSZFM(ExactDecimal value) { _vCredPresIBSZFM = value; return this; }
            public CreditoPresumidoIBSZFMDomain Build() { return new CreditoPresumidoIBSZFMDomain { CompetApur = _competApur, TpCredPresIBSZFM = _tpCredPresIBSZFM, VCredPresIBSZFM = _vCredPresIBSZFM }; }
        }
    }
}
