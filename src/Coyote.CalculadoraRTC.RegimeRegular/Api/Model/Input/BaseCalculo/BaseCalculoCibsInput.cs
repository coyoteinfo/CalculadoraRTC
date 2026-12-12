// Adaptado da Receita Federal do Brasil, MIT (2026).
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.BaseCalculo
{
    [DataContract]
    public sealed class BaseCalculoCibsInput
    {
        [DataMember(Name = "anoFatoGerador")]
        public int? AnoFatoGerador { get; set; }
        [DataMember(Name = "valorBem")]
        public ExactDecimal ValorBem { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "ajusteAcrescimos")]
        public ExactDecimal AjusteAcrescimos { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "juros")]
        public ExactDecimal Juros { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "multas")]
        public ExactDecimal Multas { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "encargos")]
        public ExactDecimal Encargos { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "frete")]
        public ExactDecimal Frete { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "impostoSeletivo")]
        public ExactDecimal ImpostoSeletivo { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "outrosTributos")]
        public ExactDecimal OutrosTributos { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "demaisImportancias")]
        public ExactDecimal DemaisImportancias { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "icms")]
        public ExactDecimal Icms { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "iss")]
        public ExactDecimal Iss { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "pis")]
        public ExactDecimal Pis { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "pisImportacao")]
        public ExactDecimal PisImportacao { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "cofins")]
        public ExactDecimal Cofins { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "cofinsImportacao")]
        public ExactDecimal CofinsImportacao { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "cosip")]
        public ExactDecimal Cosip { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "ipi")]
        public ExactDecimal Ipi { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "descontoIncondicional")]
        public ExactDecimal DescontoIncondicional { get; set; } = ExactDecimal.Zero;
    }
}
