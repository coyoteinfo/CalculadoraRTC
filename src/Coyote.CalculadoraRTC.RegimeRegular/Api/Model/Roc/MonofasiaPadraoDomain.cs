// Adaptado da Receita Federal do Brasil, MIT (2026).
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Output;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class MonofasiaPadraoDomain
    {
        [DataMember(Name = "qBCMono", EmitDefaultValue = false)]
        public ExactDecimal QBCMono { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "adRemIBS", EmitDefaultValue = false)]
        public ExactDecimal AdRemIBS { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "adRemCBS", EmitDefaultValue = false)]
        public ExactDecimal AdRemCBS { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "vIBSMono", EmitDefaultValue = false)]
        public ExactDecimal VIBSMono { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "vCBSMono", EmitDefaultValue = false)]
        public ExactDecimal VCBSMono { get; set; } = ExactDecimal.Zero;
        public static MonofasiaPadraoDomain Create(CbsIbsOutput cbs, CbsIbsOutput ibsEstadual, CbsIbsOutput ibsMunicipal)
        {
            var uf = ibsEstadual == null || ibsEstadual.GrupoMonofasia == null ? null : ibsEstadual.GrupoMonofasia.TributoMonofasico;
            if (uf == null) return null;
            var federal = cbs == null || cbs.GrupoMonofasia == null ? null : cbs.GrupoMonofasia.TributoMonofasico;
            var resultado = new MonofasiaPadraoDomain();
            if (federal != null) { resultado.QBCMono = federal.Quantidade; resultado.AdRemCBS = federal.AliquotaAdRem; resultado.VCBSMono = federal.Valor; }
            resultado.QBCMono = uf.Quantidade; resultado.AdRemIBS = uf.AliquotaAdRem; resultado.VIBSMono = uf.Valor;
            return resultado;
        }
        public static BuilderImpl Builder() { return new BuilderImpl(); }
        public sealed class BuilderImpl
        {
            private ExactDecimal _qBCMono = ExactDecimal.Zero;
            private ExactDecimal _adRemIBS = ExactDecimal.Zero;
            private ExactDecimal _adRemCBS = ExactDecimal.Zero;
            private ExactDecimal _vIBSMono = ExactDecimal.Zero;
            private ExactDecimal _vCBSMono = ExactDecimal.Zero;
            public BuilderImpl QBCMono(ExactDecimal value) { _qBCMono = value; return this; }
            public BuilderImpl AdRemIBS(ExactDecimal value) { _adRemIBS = value; return this; }
            public BuilderImpl AdRemCBS(ExactDecimal value) { _adRemCBS = value; return this; }
            public BuilderImpl VIBSMono(ExactDecimal value) { _vIBSMono = value; return this; }
            public BuilderImpl VCBSMono(ExactDecimal value) { _vCBSMono = value; return this; }
            public MonofasiaPadraoDomain Build() { return new MonofasiaPadraoDomain { QBCMono = _qBCMono, AdRemIBS = _adRemIBS, AdRemCBS = _adRemCBS, VIBSMono = _vIBSMono, VCBSMono = _vCBSMono }; }
        }
    }
}
