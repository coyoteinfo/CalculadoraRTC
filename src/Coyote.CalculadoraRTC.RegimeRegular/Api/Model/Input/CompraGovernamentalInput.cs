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
    public class CompraGovernamentalInput
    {
        [DataMember(Name = "tpEnteGov")]
        public TipoEnteGovernamental TpEnteGov { get; set; }
        [DataMember(Name = "tpOperGov")]
        public TipoOperacaoGovernamental TpOperGov { get; set; }
    }
}
