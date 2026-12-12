// Adaptado da Receita Federal do Brasil, MIT (2026).
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.Calculadora.Enumeration;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class IBSCBSCreditoPresumidoDomain
    {
        [DataMember(Name = "pCredPres", EmitDefaultValue = false)]
        public ExactDecimal PCredPres { get; set; }
        [DataMember(Name = "vCredPres", EmitDefaultValue = false)]
        public ExactDecimal VCredPres { get; set; }
        [DataMember(Name = "vCredPresCondSus", EmitDefaultValue = false)]
        public ExactDecimal VCredPresCondSus { get; set; }
    }
}
