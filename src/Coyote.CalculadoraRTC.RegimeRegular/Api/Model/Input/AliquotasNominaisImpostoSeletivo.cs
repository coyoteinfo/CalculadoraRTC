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
    public class AliquotasNominaisImpostoSeletivo
    {
        [DataMember(Name = "adValorem")]
        public ExactDecimal AdValorem { get; set; }
        [DataMember(Name = "adRem")]
        public ExactDecimal AdRem { get; set; }
    }
}
