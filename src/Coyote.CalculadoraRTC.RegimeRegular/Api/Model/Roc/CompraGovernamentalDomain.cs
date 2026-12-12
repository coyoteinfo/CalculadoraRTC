// Adaptado da Receita Federal do Brasil, MIT (2026).
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.Calculadora.Enumeration;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class CompraGovernamentalDomain
    {
        [DataMember(Name = "tpEnteGov", EmitDefaultValue = false)]
        public TipoEnteGovernamental TpEnteGov { get; set; }
        [DataMember(Name = "pRedutor", EmitDefaultValue = false)]
        public ExactDecimal PRedutor { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "tpOperGov", EmitDefaultValue = false)]
        public TipoOperacaoGovernamental TpOperGov { get; set; }
    }
}
