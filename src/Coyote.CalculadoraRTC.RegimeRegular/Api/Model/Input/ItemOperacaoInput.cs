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
    public sealed class ItemOperacaoInput : IEquatable<ItemOperacaoInput>
    {
        [DataMember(Name = "numero")]
        public int? Numero { get; set; }
        [DataMember(Name = "ncm")]
        public string Ncm { get; set; }
        [DataMember(Name = "nbs")]
        public string Nbs { get; set; }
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
        [DataMember(Name = "impostoSeletivo")]
        public ImpostoSeletivoInput ImpostoSeletivo { get; set; }
        [DataMember(Name = "tributacaoRegular")]
        public TributacaoRegularInput TributacaoRegular { get; set; }
        [DataMember(Name = "gComponentesBC")]
        public ComponentesBaseCalculoInput GComponentesBC { get; set; }
        [DataMember(Name = "aliquotasNominais")]
        public AliquotasNominaisInput AliquotasNominais { get; set; }
        public void AjustarNcm(TipoDfe tipoDfe) { if (tipoDfe != null && tipoDfe.PermiteNcmZero && (Ncm == "00" || Ncm == "00000000")) Ncm = null; }
        public bool Equals(ItemOperacaoInput other) { return other != null && Numero == other.Numero; }
        public override bool Equals(object obj) { return Equals(obj as ItemOperacaoInput); }
        public override int GetHashCode() { return Numero.HasValue ? Numero.Value.GetHashCode() : 0; }
    }
}
