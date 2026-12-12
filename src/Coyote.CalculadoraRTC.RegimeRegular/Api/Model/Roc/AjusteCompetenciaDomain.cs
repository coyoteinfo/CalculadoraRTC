// Adaptado da Receita Federal do Brasil, MIT (2026).
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.Calculadora.Enumeration;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class AjusteCompetenciaDomain
    {
        [DataMember(Name = "competApur", EmitDefaultValue = false)]
        public string CompetApur { get; set; }
        [DataMember(Name = "vIBS", EmitDefaultValue = false)]
        public ExactDecimal VIBS { get; set; }
        [DataMember(Name = "vCBS", EmitDefaultValue = false)]
        public ExactDecimal VCBS { get; set; }
    }
}
