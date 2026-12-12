// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public sealed class ObjetoDomain : IEquatable<ObjetoDomain>, IComparable<ObjetoDomain>
    {
        [DataMember(Name = "nObj", EmitDefaultValue = false)]
        public int? NObj { get; set; }
        [DataMember(Name = "tribCalc", EmitDefaultValue = false)]
        public TributosDomain TribCalc { get; set; }
        [DataMember(Name = "calculoSimulado")]
        public bool CalculoSimulado { get; set; }
        public bool PossuiImpostoSeletivo() { return TribCalc != null && TribCalc.PossuiImpostoSeletivo(); }
        public ImpostoSeletivoDomain GetImpostoSeletivo() { return TribCalc != null ? TribCalc.IS : null; }
        public ExactDecimal GetValorImpostoSeletivo() { return PossuiImpostoSeletivo() ? TribCalc.GetValorImpostoSeletivo() : ExactDecimal.Zero; }
        public bool PossuiBaseCalculoIBSCBS() { return TribCalc != null && TribCalc.PossuiBaseCalculoIBSCBS(); }
        public ExactDecimal GetValorBaseCalculoIBSCBS() { return PossuiBaseCalculoIBSCBS() ? TribCalc.GetValorBaseCalculoIBSCBS() : ExactDecimal.Zero; }
        public bool PossuiCbs() { return TribCalc != null && TribCalc.PossuiCbs(); }
        public CBSDomain GetGCBS() { return TribCalc != null ? TribCalc.GetGCBS() : null; }
        public bool PossuiCredPresCbs() { return TribCalc != null && TribCalc.PossuiCredPresCbs(); }
        public IBSCBSCreditoPresumidoDomain GetCredPresCbs() { return PossuiCredPresCbs() ? TribCalc.GetCredPresCbs() : null; }
        public bool PossuiCredPresIbs() { return TribCalc != null && TribCalc.PossuiCredPresIbs(); }
        public bool PossuiCredPresCondSusIbs() { return TribCalc != null && TribCalc.PossuiCredPresCondSusIbs(); }
        public ExactDecimal GetVCredPresIbs() { return PossuiCredPresIbs() ? TribCalc.GetVCredPresIbs() : ExactDecimal.Zero; }
        public ExactDecimal GetVCredPresCondSusIbs() { return PossuiCredPresCondSusIbs() ? TribCalc.GetVCredPresCondSusIbs() : ExactDecimal.Zero; }
        public GrupoIBSCBSDomain GetGrupoIBSCBS() { return TribCalc != null ? TribCalc.GetGrupoIBSCBS() : null; }
        public bool PossuiIBSUF() { return TribCalc != null && TribCalc.PossuiIBSUF(); }
        public IBSUFDomain GetGIBSUF() { return TribCalc != null ? TribCalc.GetGIBSUF() : null; }
        public bool PossuiIBSMun() { return TribCalc != null && TribCalc.PossuiIBSMun(); }
        public IBSMunDomain GetGIBSMun() { return TribCalc != null ? TribCalc.GetGIBSMun() : null; }
        public bool PossuiMonofasia() { return TribCalc != null && TribCalc.PossuiMonofasia(); }
        public MonofasiaDomain GetGIBSCBSMono() { return PossuiMonofasia() ? TribCalc.GetGIBSCBSMono() : null; }
        public bool PossuiTributacaoRegular() { return TribCalc != null && TribCalc.PossuiTributacaoRegular(); }
        public TributacaoRegularDomain GetTributacaoRegular() { return TribCalc != null ? TribCalc.GetTributacaoRegular() : null; }
        public bool PossuiEstornoCredito() { return TribCalc != null && TribCalc.PossuiEstornoCredito(); }
        public EstornoCreditoDomain GetGEstornoCred() { return TribCalc != null ? TribCalc.GetGEstornoCred() : null; }
        public bool Equals(ObjetoDomain other) { return other != null && NObj == other.NObj; }
        public override bool Equals(object obj) { return Equals(obj as ObjetoDomain); }
        public override int GetHashCode() { return NObj.HasValue ? NObj.Value.GetHashCode() : 0; }
        public int CompareTo(ObjetoDomain other) { if (other == null) throw new ArgumentNullException("other"); return Nullable.Compare(NObj, other.NObj); }
        public static BuilderImpl Builder() { return new BuilderImpl(); }
        public sealed class BuilderImpl
        {
            private int? _nObj;
            private TributosDomain _tribCalc;
            private bool _calculoSimulado;
            public BuilderImpl NObj(int? value) { _nObj = value; return this; }
            public BuilderImpl TribCalc(TributosDomain value) { _tribCalc = value; return this; }
            public BuilderImpl CalculoSimulado(bool value) { _calculoSimulado = value; return this; }
            public ObjetoDomain Build() { return new ObjetoDomain { NObj = _nObj, TribCalc = _tribCalc, CalculoSimulado = _calculoSimulado }; }
        }
    }
}
