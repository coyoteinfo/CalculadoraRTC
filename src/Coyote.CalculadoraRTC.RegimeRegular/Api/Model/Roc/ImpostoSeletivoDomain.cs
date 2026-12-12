// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class ImpostoSeletivoDomain
    {
        [DataMember(Name = "CSTIS", EmitDefaultValue = false)]
        public string CSTIS { get; set; }
        [DataMember(Name = "cClassTribIS", EmitDefaultValue = false)]
        public string CClassTribIS { get; set; }
        [DataMember(Name = "vBCIS", EmitDefaultValue = false)]
        public ExactDecimal VBCIS { get; set; }
        [DataMember(Name = "pIS", EmitDefaultValue = false)]
        public ExactDecimal PIS { get; set; }
        [DataMember(Name = "pISEspec", EmitDefaultValue = false)]
        public ExactDecimal PISEspec { get; set; }
        [DataMember(Name = "adRemIS", EmitDefaultValue = false)]
        public ExactDecimal AdRemIS { get; set; }
        [DataMember(Name = "uTrib", EmitDefaultValue = false)]
        public string UTrib { get; set; }
        [DataMember(Name = "qTrib", EmitDefaultValue = false)]
        public ExactDecimal QTrib { get; set; }
        [DataMember(Name = "vIS", EmitDefaultValue = false)]
        public ExactDecimal VIS { get; set; }
        [DataMember(Name = "memoriaCalculo", EmitDefaultValue = false)]
        public string MemoriaCalculo { get; set; }
        public ExactDecimal GetValorImpostoSeletivo() { return VIS != null ? VIS : ExactDecimal.Zero; }
        public static BuilderImpl Builder() { return new BuilderImpl(); }
        public sealed class BuilderImpl
        {
            private string _CSTIS;
            private string _cClassTribIS;
            private ExactDecimal _vBCIS;
            private ExactDecimal _pIS;
            private ExactDecimal _pISEspec;
            private ExactDecimal _adRemIS;
            private string _uTrib;
            private ExactDecimal _qTrib;
            private ExactDecimal _vIS;
            private string _memoriaCalculo;
            public BuilderImpl CSTIS(string value) { _CSTIS = value; return this; }
            public BuilderImpl CClassTribIS(string value) { _cClassTribIS = value; return this; }
            public BuilderImpl VBCIS(ExactDecimal value) { _vBCIS = value; return this; }
            public BuilderImpl PIS(ExactDecimal value) { _pIS = value; return this; }
            public BuilderImpl PISEspec(ExactDecimal value) { _pISEspec = value; return this; }
            public BuilderImpl AdRemIS(ExactDecimal value) { _adRemIS = value; return this; }
            public BuilderImpl UTrib(string value) { _uTrib = value; return this; }
            public BuilderImpl QTrib(ExactDecimal value) { _qTrib = value; return this; }
            public BuilderImpl VIS(ExactDecimal value) { _vIS = value; return this; }
            public BuilderImpl MemoriaCalculo(string value) { _memoriaCalculo = value; return this; }
            public ImpostoSeletivoDomain Build() { return new ImpostoSeletivoDomain { CSTIS = _CSTIS, CClassTribIS = _cClassTribIS, VBCIS = _vBCIS, PIS = _pIS, PISEspec = _pISEspec, AdRemIS = _adRemIS, UTrib = _uTrib, QTrib = _qTrib, VIS = _vIS, MemoriaCalculo = _memoriaCalculo }; }
        }
    }
}
