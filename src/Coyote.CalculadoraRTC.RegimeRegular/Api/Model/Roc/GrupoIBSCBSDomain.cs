// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class GrupoIBSCBSDomain
    {
        [DataMember(Name = "vBC", EmitDefaultValue = false)]
        public ExactDecimal VBC { get; set; }
        [DataMember(Name = "gIBSUF", EmitDefaultValue = false)]
        public IBSUFDomain GIBSUF { get; set; }
        [DataMember(Name = "gIBSMun", EmitDefaultValue = false)]
        public IBSMunDomain GIBSMun { get; set; }
        [DataMember(Name = "vIBS", EmitDefaultValue = false)]
        public ExactDecimal VIBS { get; set; }
        [DataMember(Name = "gCBS", EmitDefaultValue = false)]
        public CBSDomain GCBS { get; set; }
        [DataMember(Name = "gTribRegular", EmitDefaultValue = false)]
        public TributacaoRegularDomain GTribRegular { get; set; }
        [DataMember(Name = "gTribCompraGov", EmitDefaultValue = false)]
        public TributacaoCompraGovernamentalDomain GTribCompraGov { get; set; }
        public bool PossuiBaseCalculoIBSCBS() { return VBC != null; }
        public ExactDecimal GetValorBaseCalculoIBSCBS() { return PossuiBaseCalculoIBSCBS() ? VBC : ExactDecimal.Zero; }
        public bool PossuiCbs() { return GCBS != null; }
        public bool PossuiIBSUF() { return GIBSUF != null; }
        public bool PossuiIBSMun() { return GIBSMun != null; }
        public bool PossuiTributacaoRegular() { return GTribRegular != null; }
        public TributacaoRegularDomain GetTributacaoRegular() { return GTribRegular; }
        public static BuilderImpl Builder() { return new BuilderImpl(); }
        public sealed class BuilderImpl
        {
            private ExactDecimal _vBC;
            private IBSUFDomain _gIBSUF;
            private IBSMunDomain _gIBSMun;
            private ExactDecimal _vIBS;
            private CBSDomain _gCBS;
            private TributacaoRegularDomain _gTribRegular;
            private TributacaoCompraGovernamentalDomain _gTribCompraGov;
            public BuilderImpl VBC(ExactDecimal value) { _vBC = value; return this; }
            public BuilderImpl GIBSUF(IBSUFDomain value) { _gIBSUF = value; return this; }
            public BuilderImpl GIBSMun(IBSMunDomain value) { _gIBSMun = value; return this; }
            public BuilderImpl VIBS(ExactDecimal value) { _vIBS = value; return this; }
            public BuilderImpl GCBS(CBSDomain value) { _gCBS = value; return this; }
            public BuilderImpl GTribRegular(TributacaoRegularDomain value) { _gTribRegular = value; return this; }
            public BuilderImpl GTribCompraGov(TributacaoCompraGovernamentalDomain value) { _gTribCompraGov = value; return this; }
            public GrupoIBSCBSDomain Build() { return new GrupoIBSCBSDomain { VBC = _vBC, GIBSUF = _gIBSUF, GIBSMun = _gIBSMun, VIBS = _vIBS, GCBS = _gCBS, GTribRegular = _gTribRegular, GTribCompraGov = _gTribCompraGov }; }
        }
    }
}
