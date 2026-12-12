using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class MonofasiaDomain
    {
        [DataMember(Name = "vTotIBSMonoItem", EmitDefaultValue = false)] private ExactDecimal totalIbs = ExactDecimal.Zero;
        [DataMember(Name = "vTotCBSMonoItem", EmitDefaultValue = false)] private ExactDecimal totalCbs = ExactDecimal.Zero;
        [DataMember(Name = "gMonoPadrao", EmitDefaultValue = false)] public MonofasiaPadraoDomain GMonoPadrao { get; set; }
        [DataMember(Name = "gMonoReten", EmitDefaultValue = false)] public MonofasiaRetencaoDomain GMonoReten { get; set; }
        [DataMember(Name = "gMonoRet", EmitDefaultValue = false)] public MonofasiaRetidoAnteriormenteDomain GMonoRet { get; set; }
        [DataMember(Name = "gMonoDif", EmitDefaultValue = false)] public MonofasiaDiferimentoDomain GMonoDif { get; set; }
        public ExactDecimal VTotIBSMonoItem { get { return totalIbs ?? ExactDecimal.Zero; } set { totalIbs = value; } }
        public ExactDecimal VTotCBSMonoItem { get { return totalCbs ?? ExactDecimal.Zero; } set { totalCbs = value; } }
        public ExactDecimal GetVIBSMono() { return GMonoPadrao != null ? GMonoPadrao.VIBSMono : ExactDecimal.Zero; }
        public ExactDecimal GetVCBSMono() { return GMonoPadrao != null ? GMonoPadrao.VCBSMono : ExactDecimal.Zero; }
        public ExactDecimal GetVIBSMonoReten() { return GMonoReten != null ? GMonoReten.VIBSMonoReten : ExactDecimal.Zero; }
        public ExactDecimal GetVCBSMonoReten() { return GMonoReten != null ? GMonoReten.VCBSMonoReten : ExactDecimal.Zero; }
        public ExactDecimal GetVIBSMonoRet() { return GMonoRet != null ? GMonoRet.VIBSMonoRet : ExactDecimal.Zero; }
        public ExactDecimal GetVCBSMonoRet() { return GMonoRet != null ? GMonoRet.VCBSMonoRet : ExactDecimal.Zero; }
        public ExactDecimal GetVIBSMonoDif() { return GMonoDif != null ? GMonoDif.VIBSMonoDif : ExactDecimal.Zero; }
        public ExactDecimal GetVCBSMonoDif() { return GMonoDif != null ? GMonoDif.VCBSMonoDif : ExactDecimal.Zero; }
        public static BuilderImpl Builder() { return new BuilderImpl(); }
        public sealed class BuilderImpl
        {
            private MonofasiaPadraoDomain padrao;
            private MonofasiaRetencaoDomain retencao;
            private MonofasiaRetidoAnteriormenteDomain retido;
            private MonofasiaDiferimentoDomain diferido;
            private ExactDecimal ibs = ExactDecimal.Zero, cbs = ExactDecimal.Zero;
            public BuilderImpl GMonoPadrao(MonofasiaPadraoDomain value) { padrao = value; return this; }
            public BuilderImpl GMonoReten(MonofasiaRetencaoDomain value) { retencao = value; return this; }
            public BuilderImpl GMonoRet(MonofasiaRetidoAnteriormenteDomain value) { retido = value; return this; }
            public BuilderImpl GMonoDif(MonofasiaDiferimentoDomain value) { diferido = value; return this; }
            public BuilderImpl VTotIBSMonoItem(ExactDecimal value) { ibs = value; return this; }
            public BuilderImpl VTotCBSMonoItem(ExactDecimal value) { cbs = value; return this; }
            public MonofasiaDomain Build() { return new MonofasiaDomain { GMonoPadrao = padrao, GMonoReten = retencao, GMonoRet = retido, GMonoDif = diferido, VTotIBSMonoItem = ibs, VTotCBSMonoItem = cbs }; }
        }
    }
}
