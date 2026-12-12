// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class TributosDomain
    {
        [DataMember(Name = "IS", EmitDefaultValue = false)]
        public ImpostoSeletivoDomain IS { get; set; }
        [DataMember(Name = "IBSCBS", EmitDefaultValue = false)]
        public IBSCBSDomain IBSCBS { get; set; }
        public bool PossuiImpostoSeletivo() { return IS != null; }
        public ExactDecimal GetValorImpostoSeletivo() { return PossuiImpostoSeletivo() ? IS.GetValorImpostoSeletivo() : ExactDecimal.Zero; }
        public bool PossuiBaseCalculoIBSCBS() { return IBSCBS != null && IBSCBS.PossuiBaseCalculoIBSCBS(); }
        public ExactDecimal GetValorBaseCalculoIBSCBS() { return PossuiBaseCalculoIBSCBS() ? IBSCBS.GetValorBaseCalculoIBSCBS() : ExactDecimal.Zero; }
        public bool PossuiCbs() { return IBSCBS != null && IBSCBS.PossuiCbs(); }
        public CBSDomain GetGCBS() { return IBSCBS != null ? IBSCBS.GetGCBS() : null; }
        public bool PossuiCredPresCbs() { return IBSCBS != null && IBSCBS.PossuiCredPresCbs(); }
        public IBSCBSCreditoPresumidoDomain GetCredPresCbs() { return PossuiCredPresCbs() ? IBSCBS.GetCredPresCbs() : null; }
        public bool PossuiCredPresIbs() { return IBSCBS != null && IBSCBS.PossuiCredPresIbs(); }
        public ExactDecimal GetVCredPresIbs() { return PossuiCredPresIbs() ? IBSCBS.GetVCredPresIbs() : ExactDecimal.Zero; }
        public bool PossuiCredPresCondSusIbs() { return IBSCBS != null && IBSCBS.PossuiCredPresCondSusIbs(); }
        public ExactDecimal GetVCredPresCondSusIbs() { return PossuiCredPresCondSusIbs() ? IBSCBS.GetVCredPresCondSusIbs() : ExactDecimal.Zero; }
        public GrupoIBSCBSDomain GetGrupoIBSCBS() { return IBSCBS != null ? IBSCBS.GetGrupoIBSCBS() : null; }
        public bool PossuiIBSUF() { return IBSCBS != null && IBSCBS.PossuiIBSUF(); }
        public bool PossuiIBSMun() { return IBSCBS != null && IBSCBS.PossuiIBSMun(); }
        public IBSUFDomain GetGIBSUF() { return IBSCBS != null ? IBSCBS.GetGIBSUF() : null; }
        public IBSMunDomain GetGIBSMun() { return IBSCBS != null ? IBSCBS.GetGIBSMun() : null; }
        public bool PossuiMonofasia() { return IBSCBS != null && IBSCBS.PossuiMonofasia(); }
        public MonofasiaDomain GetGIBSCBSMono() { return PossuiMonofasia() ? IBSCBS.GIBSCBSMono : null; }
        public bool PossuiTributacaoRegular() { return IBSCBS != null && IBSCBS.PossuiTributacaoRegular(); }
        public TributacaoRegularDomain GetTributacaoRegular() { return IBSCBS != null ? IBSCBS.GetTributacaoRegular() : null; }
        public bool PossuiEstornoCredito() { return IBSCBS != null && IBSCBS.PossuiEstornoCredito(); }
        public EstornoCreditoDomain GetGEstornoCred() { return IBSCBS != null ? IBSCBS.GEstornoCred : null; }
        public static BuilderImpl Builder() { return new BuilderImpl(); }
        public sealed class BuilderImpl
        {
            private ImpostoSeletivoDomain _IS;
            private IBSCBSDomain _IBSCBS;
            public BuilderImpl IS(ImpostoSeletivoDomain value) { _IS = value; return this; }
            public BuilderImpl IBSCBS(IBSCBSDomain value) { _IBSCBS = value; return this; }
            public TributosDomain Build() { return new TributosDomain { IS = _IS, IBSCBS = _IBSCBS }; }
        }
    }
}
