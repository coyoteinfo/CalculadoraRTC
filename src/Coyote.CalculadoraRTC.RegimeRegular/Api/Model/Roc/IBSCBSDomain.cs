// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class IBSCBSDomain
    {
        [DataMember(Name = "CST", EmitDefaultValue = false)]
        public string CST { get; set; }
        [DataMember(Name = "cClassTrib", EmitDefaultValue = false)]
        public string CClassTrib { get; set; }
        [DataMember(Name = "indDoacao", EmitDefaultValue = false)]
        public int? IndDoacao { get; set; }
        [DataMember(Name = "gIBSCBS", EmitDefaultValue = false)]
        public GrupoIBSCBSDomain GIBSCBS { get; set; }
        [DataMember(Name = "gIBSCBSMono", EmitDefaultValue = false)]
        public MonofasiaDomain GIBSCBSMono { get; set; }
        [DataMember(Name = "gTransfCred", EmitDefaultValue = false)]
        public TransferenciaCreditoDomain GTransfCred { get; set; }
        [DataMember(Name = "gAjusteCompet", EmitDefaultValue = false)]
        public AjusteCompetenciaDomain GAjusteCompet { get; set; }
        [DataMember(Name = "gEstornoCred", EmitDefaultValue = false)]
        public EstornoCreditoDomain GEstornoCred { get; set; }
        [DataMember(Name = "gCredPresOper", EmitDefaultValue = false)]
        public CreditoPresumidoOperacaoDomain GCredPresOper { get; set; }
        [DataMember(Name = "gCredPresIBSZFM", EmitDefaultValue = false)]
        public CreditoPresumidoIBSZFMDomain GCredPresIBSZFM { get; set; }
        [DataMember(Name = "memoriaCalculo", EmitDefaultValue = false)]
        public MemoriaCalculoDomain MemoriaCalculo { get; set; }
        public bool PossuiBaseCalculoIBSCBS() { return GIBSCBS != null && GIBSCBS.PossuiBaseCalculoIBSCBS(); }
        public ExactDecimal GetValorBaseCalculoIBSCBS() { return PossuiBaseCalculoIBSCBS() ? GIBSCBS.GetValorBaseCalculoIBSCBS() : ExactDecimal.Zero; }
        public bool PossuiCbs() { return GIBSCBS != null && GIBSCBS.PossuiCbs(); }
        public CBSDomain GetGCBS() { return GIBSCBS != null ? GIBSCBS.GCBS : null; }
        public bool PossuiCredPresCbs() { return GCredPresOper != null && GCredPresOper.PossuiCredPresCbs(); }
        public IBSCBSCreditoPresumidoDomain GetCredPresCbs() { return PossuiCredPresCbs() ? GCredPresOper.GCBSCredPres : null; }
        public bool PossuiCredPresIbs() { return GCredPresOper != null && GCredPresOper.PossuiCredPresIbs(); }
        public ExactDecimal GetVCredPresIbs() { return PossuiCredPresIbs() ? GCredPresOper.GetVCredPresIbs() : ExactDecimal.Zero; }
        public bool PossuiCredPresCondSusIbs() { return GCredPresOper != null && GCredPresOper.PossuiCredPresCondSusIbs(); }
        public ExactDecimal GetVCredPresCondSusIbs() { return PossuiCredPresCondSusIbs() ? GCredPresOper.GetVCredPresCondSusIbs() : ExactDecimal.Zero; }
        public GrupoIBSCBSDomain GetGrupoIBSCBS() { return GIBSCBS; }
        public bool PossuiIBSUF() { return GIBSCBS != null && GIBSCBS.PossuiIBSUF(); }
        public bool PossuiIBSMun() { return GIBSCBS != null && GIBSCBS.PossuiIBSMun(); }
        public IBSUFDomain GetGIBSUF() { return GIBSCBS != null ? GIBSCBS.GIBSUF : null; }
        public IBSMunDomain GetGIBSMun() { return GIBSCBS != null ? GIBSCBS.GIBSMun : null; }
        public bool PossuiMonofasia() { return GIBSCBSMono != null; }
        public bool PossuiTributacaoRegular() { return GIBSCBS != null && GIBSCBS.PossuiTributacaoRegular(); }
        public TributacaoRegularDomain GetTributacaoRegular() { return GIBSCBS != null ? GIBSCBS.GetTributacaoRegular() : null; }
        public bool PossuiEstornoCredito() { return GEstornoCred != null; }
        public static BuilderImpl Builder() { return new BuilderImpl(); }
        public sealed class BuilderImpl
        {
            private string _CST;
            private string _cClassTrib;
            private int? _indDoacao;
            private GrupoIBSCBSDomain _gIBSCBS;
            private MonofasiaDomain _gIBSCBSMono;
            private TransferenciaCreditoDomain _gTransfCred;
            private AjusteCompetenciaDomain _gAjusteCompet;
            private EstornoCreditoDomain _gEstornoCred;
            private CreditoPresumidoOperacaoDomain _gCredPresOper;
            private CreditoPresumidoIBSZFMDomain _gCredPresIBSZFM;
            private MemoriaCalculoDomain _memoriaCalculo;
            public BuilderImpl CST(string value) { _CST = value; return this; }
            public BuilderImpl CClassTrib(string value) { _cClassTrib = value; return this; }
            public BuilderImpl IndDoacao(int? value) { _indDoacao = value; return this; }
            public BuilderImpl GIBSCBS(GrupoIBSCBSDomain value) { _gIBSCBS = value; return this; }
            public BuilderImpl GIBSCBSMono(MonofasiaDomain value) { _gIBSCBSMono = value; return this; }
            public BuilderImpl GTransfCred(TransferenciaCreditoDomain value) { _gTransfCred = value; return this; }
            public BuilderImpl GAjusteCompet(AjusteCompetenciaDomain value) { _gAjusteCompet = value; return this; }
            public BuilderImpl GEstornoCred(EstornoCreditoDomain value) { _gEstornoCred = value; return this; }
            public BuilderImpl GCredPresOper(CreditoPresumidoOperacaoDomain value) { _gCredPresOper = value; return this; }
            public BuilderImpl GCredPresIBSZFM(CreditoPresumidoIBSZFMDomain value) { _gCredPresIBSZFM = value; return this; }
            public BuilderImpl MemoriaCalculo(MemoriaCalculoDomain value) { _memoriaCalculo = value; return this; }
            public IBSCBSDomain Build() { return new IBSCBSDomain { CST = _CST, CClassTrib = _cClassTrib, IndDoacao = _indDoacao, GIBSCBS = _gIBSCBS, GIBSCBSMono = _gIBSCBSMono, GTransfCred = _gTransfCred, GAjusteCompet = _gAjusteCompet, GEstornoCred = _gEstornoCred, GCredPresOper = _gCredPresOper, GCredPresIBSZFM = _gCredPresIBSZFM, MemoriaCalculo = _memoriaCalculo }; }
        }
    }
}
