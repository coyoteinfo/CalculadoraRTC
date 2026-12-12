using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Output;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class MonofasiaDiferimentoDomain
    {
        [DataMember(Name = "pDifIBS", EmitDefaultValue = false)] public ExactDecimal PDifIBS { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "vIBSMonoDif", EmitDefaultValue = false)] public ExactDecimal VIBSMonoDif { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "pDifCBS", EmitDefaultValue = false)] public ExactDecimal PDifCBS { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "vCBSMonoDif", EmitDefaultValue = false)] public ExactDecimal VCBSMonoDif { get; set; } = ExactDecimal.Zero;
        public static MonofasiaDiferimentoDomain Create(CbsIbsOutput cbs, CbsIbsOutput ibsEstadual, CbsIbsOutput ibsMunicipal)
        {
            var uf = ibsEstadual == null || ibsEstadual.GrupoMonofasia == null ? null : ibsEstadual.GrupoMonofasia.TributoDiferido;
            if (uf == null) return null;
            var federal = cbs == null || cbs.GrupoMonofasia == null ? null : cbs.GrupoMonofasia.TributoDiferido;
            var resultado = new MonofasiaDiferimentoDomain();
            if (federal != null) { resultado.PDifCBS = federal.PercentualDiferimento; resultado.VCBSMonoDif = federal.ValorDiferimento; }
            resultado.PDifIBS = uf.PercentualDiferimento; resultado.VIBSMonoDif = uf.ValorDiferimento;
            return resultado;
        }
        public static BuilderImpl Builder() { return new BuilderImpl(); }
        public sealed class BuilderImpl
        {
            private ExactDecimal pIbs = ExactDecimal.Zero, vIbs = ExactDecimal.Zero, pCbs = ExactDecimal.Zero, vCbs = ExactDecimal.Zero;
            public BuilderImpl PDifIBS(ExactDecimal value) { pIbs = value; return this; }
            public BuilderImpl VIBSMonoDif(ExactDecimal value) { vIbs = value; return this; }
            public BuilderImpl PDifCBS(ExactDecimal value) { pCbs = value; return this; }
            public BuilderImpl VCBSMonoDif(ExactDecimal value) { vCbs = value; return this; }
            public MonofasiaDiferimentoDomain Build() { return new MonofasiaDiferimentoDomain { PDifIBS = pIbs, VIBSMonoDif = vIbs, PDifCBS = pCbs, VCBSMonoDif = vCbs }; }
        }
    }
}
