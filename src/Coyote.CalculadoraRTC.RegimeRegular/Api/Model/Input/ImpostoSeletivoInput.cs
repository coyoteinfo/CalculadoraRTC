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
    public sealed class ImpostoSeletivoInput
    {
        [DataMember(Name = "cst")]
        public string Cst { get; set; }
        [DataMember(Name = "cClassTrib")]
        public string CClassTrib { get; set; }
        [DataMember(Name = "baseCalculo")]
        public ExactDecimal BaseCalculo { get; set; }
        [DataMember(Name = "quantidade")]
        public ExactDecimal Quantidade { get; set; }
        [DataMember(Name = "unidade")]
        public string Unidade { get; set; }
        [DataMember(Name = "impostoInformado")]
        public ExactDecimal ImpostoInformado { get; set; }
        public ExactDecimal GetValorImpostoSeletivoInformado() { return ImpostoInformado ?? ExactDecimal.Zero; }
    }
}
