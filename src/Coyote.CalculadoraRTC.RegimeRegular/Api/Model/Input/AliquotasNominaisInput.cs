// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.BaseCalculo;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.Calculadora.Enumeration;
using Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Entity;
using Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input
{
    [DataContract]
    public class AliquotasNominaisInput
    {
        [DataMember(Name = "cbs")]
        public ExactDecimal Cbs { get; set; }
        [DataMember(Name = "ibsEstadual")]
        public ExactDecimal IbsEstadual { get; set; }
        [DataMember(Name = "ibsMunicipal")]
        public ExactDecimal IbsMunicipal { get; set; }
        [DataMember(Name = "impostoSeletivo")]
        public AliquotasNominaisImpostoSeletivo ImpostoSeletivo { get; set; }
    }
}
