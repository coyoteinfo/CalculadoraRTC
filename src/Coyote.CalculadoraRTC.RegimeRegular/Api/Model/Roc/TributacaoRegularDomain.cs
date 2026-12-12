// Adaptado da Receita Federal do Brasil, MIT (2026).
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.Calculadora.Enumeration;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class TributacaoRegularDomain
    {
        [DataMember(Name = "CSTReg", EmitDefaultValue = false)]
        public string CSTReg { get; set; }
        [DataMember(Name = "cClassTribReg", EmitDefaultValue = false)]
        public string CClassTribReg { get; set; }
        [DataMember(Name = "pAliqEfetRegIBSUF", EmitDefaultValue = false)]
        public ExactDecimal PAliqEfetRegIBSUF { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "vTribRegIBSUF", EmitDefaultValue = false)]
        public ExactDecimal VTribRegIBSUF { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "pAliqEfetRegIBSMun", EmitDefaultValue = false)]
        public ExactDecimal PAliqEfetRegIBSMun { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "vTribRegIBSMun", EmitDefaultValue = false)]
        public ExactDecimal VTribRegIBSMun { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "pAliqEfetRegCBS", EmitDefaultValue = false)]
        public ExactDecimal PAliqEfetRegCBS { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "vTribRegCBS", EmitDefaultValue = false)]
        public ExactDecimal VTribRegCBS { get; set; } = ExactDecimal.Zero;
        public static BuilderImpl Builder() { return new BuilderImpl(); }
        public sealed class BuilderImpl
        {
            private string _CSTReg;
            private string _cClassTribReg;
            private ExactDecimal _pAliqEfetRegIBSUF = ExactDecimal.Zero;
            private ExactDecimal _vTribRegIBSUF = ExactDecimal.Zero;
            private ExactDecimal _pAliqEfetRegIBSMun = ExactDecimal.Zero;
            private ExactDecimal _vTribRegIBSMun = ExactDecimal.Zero;
            private ExactDecimal _pAliqEfetRegCBS = ExactDecimal.Zero;
            private ExactDecimal _vTribRegCBS = ExactDecimal.Zero;
            public BuilderImpl CSTReg(string value) { _CSTReg = value; return this; }
            public BuilderImpl CClassTribReg(string value) { _cClassTribReg = value; return this; }
            public BuilderImpl PAliqEfetRegIBSUF(ExactDecimal value) { _pAliqEfetRegIBSUF = value; return this; }
            public BuilderImpl VTribRegIBSUF(ExactDecimal value) { _vTribRegIBSUF = value; return this; }
            public BuilderImpl PAliqEfetRegIBSMun(ExactDecimal value) { _pAliqEfetRegIBSMun = value; return this; }
            public BuilderImpl VTribRegIBSMun(ExactDecimal value) { _vTribRegIBSMun = value; return this; }
            public BuilderImpl PAliqEfetRegCBS(ExactDecimal value) { _pAliqEfetRegCBS = value; return this; }
            public BuilderImpl VTribRegCBS(ExactDecimal value) { _vTribRegCBS = value; return this; }
            public TributacaoRegularDomain Build() { return new TributacaoRegularDomain { CSTReg = _CSTReg, CClassTribReg = _cClassTribReg, PAliqEfetRegIBSUF = _pAliqEfetRegIBSUF, VTribRegIBSUF = _vTribRegIBSUF, PAliqEfetRegIBSMun = _pAliqEfetRegIBSMun, VTribRegIBSMun = _vTribRegIBSMun, PAliqEfetRegCBS = _pAliqEfetRegCBS, VTribRegCBS = _vTribRegCBS }; }
        }
    }
}
