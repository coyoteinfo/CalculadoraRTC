using System;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.Calculadora.Enumeration;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class TributacaoCompraGovernamentalDomain
    {
        [DataMember(Name = "pAliqIBSUF", EmitDefaultValue = false)] public ExactDecimal PAliqIBSUF { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "vTribIBSUF", EmitDefaultValue = false)] public ExactDecimal VTribIBSUF { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "pAliqIBSMun", EmitDefaultValue = false)] public ExactDecimal PAliqIBSMun { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "vTribIBSMun", EmitDefaultValue = false)] public ExactDecimal VTribIBSMun { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "pAliqCBS", EmitDefaultValue = false)] public ExactDecimal PAliqCBS { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "vTribCBS", EmitDefaultValue = false)] public ExactDecimal VTribCBS { get; set; } = ExactDecimal.Zero;

        public void ZerarValores()
        {
            PAliqIBSUF = ExactDecimal.Zero; VTribIBSUF = ExactDecimal.Zero;
            PAliqIBSMun = ExactDecimal.Zero; VTribIBSMun = ExactDecimal.Zero;
            PAliqCBS = ExactDecimal.Zero; VTribCBS = ExactDecimal.Zero;
        }

        public TributacaoCompraGovernamentalDomain GetValoresEfetivos(TipoEnteGovernamental ente, ExactDecimal transferenciaCBS, DateTime? data, ExactDecimal baseCalculo)
        {
            if (ente == null) return null;
            if (!data.HasValue) throw new ArgumentNullException("data", "Data do fato gerador obrigatória");
            if (transferenciaCBS == null) throw new ArgumentNullException("transferenciaCBS", "Percentual de transferência da CBS obrigatória");
            if (data.Value.Date < new DateTime(2027, 1, 1)) return this;
            ExactDecimal soma = PAliqCBS.Add(PAliqIBSUF).Add(PAliqIBSMun);
            if (ente.IsUniao()) return ComAliquotas(soma, ExactDecimal.Zero, ExactDecimal.Zero, baseCalculo);
            ExactDecimal cbs = TaxMath.RoundPublishedRate(PAliqCBS.Subtract(PAliqCBS.Multiply(TaxMath.PercentToFraction(transferenciaCBS))));
            ExactDecimal recebedor = soma.Subtract(cbs);
            if (ente.IsEstado()) return ComAliquotas(cbs, recebedor, ExactDecimal.Zero, baseCalculo);
            if (ente.IsMunicipio()) return ComAliquotas(cbs, ExactDecimal.Zero, recebedor, baseCalculo);
            return ComAliquotas(cbs, ExactDecimal.Zero, ExactDecimal.Zero, baseCalculo);
        }

        private static TributacaoCompraGovernamentalDomain ComAliquotas(ExactDecimal cbs, ExactDecimal uf, ExactDecimal municipio, ExactDecimal baseCalculo)
        {
            return new TributacaoCompraGovernamentalDomain {
                PAliqCBS = cbs, VTribCBS = Valor(baseCalculo, cbs), PAliqIBSUF = uf, VTribIBSUF = Valor(baseCalculo, uf),
                PAliqIBSMun = municipio, VTribIBSMun = Valor(baseCalculo, municipio)
            };
        }

        private static ExactDecimal Valor(ExactDecimal baseCalculo, ExactDecimal aliquota)
        { return TaxMath.RoundFiscalValue(TaxMath.Multiply(baseCalculo, TaxMath.PercentToFraction(aliquota))); }
        public static BuilderImpl Builder() { return new BuilderImpl(); }
        public sealed class BuilderImpl
        {
            private ExactDecimal _PAliqIBSUF = ExactDecimal.Zero;
            private ExactDecimal _VTribIBSUF = ExactDecimal.Zero;
            private ExactDecimal _PAliqIBSMun = ExactDecimal.Zero;
            private ExactDecimal _VTribIBSMun = ExactDecimal.Zero;
            private ExactDecimal _PAliqCBS = ExactDecimal.Zero;
            private ExactDecimal _VTribCBS = ExactDecimal.Zero;
            public BuilderImpl PAliqIBSUF(ExactDecimal value) { _PAliqIBSUF = value; return this; }
            public BuilderImpl VTribIBSUF(ExactDecimal value) { _VTribIBSUF = value; return this; }
            public BuilderImpl PAliqIBSMun(ExactDecimal value) { _PAliqIBSMun = value; return this; }
            public BuilderImpl VTribIBSMun(ExactDecimal value) { _VTribIBSMun = value; return this; }
            public BuilderImpl PAliqCBS(ExactDecimal value) { _PAliqCBS = value; return this; }
            public BuilderImpl VTribCBS(ExactDecimal value) { _VTribCBS = value; return this; }
            public TributacaoCompraGovernamentalDomain Build() { return new TributacaoCompraGovernamentalDomain { PAliqIBSUF = _PAliqIBSUF, VTribIBSUF = _VTribIBSUF, PAliqIBSMun = _PAliqIBSMun, VTribIBSMun = _VTribIBSMun, PAliqCBS = _PAliqCBS, VTribCBS = _VTribCBS }; }
        }
    }
}
