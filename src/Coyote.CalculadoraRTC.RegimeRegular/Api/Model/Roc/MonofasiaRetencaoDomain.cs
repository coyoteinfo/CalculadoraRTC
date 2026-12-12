// Adaptado da Receita Federal do Brasil, MIT (2026).
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Output;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class MonofasiaRetencaoDomain
    {
        [DataMember(Name = "qBCMonoReten", EmitDefaultValue = false)]
        public ExactDecimal QBCMonoReten { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "adRemIBSReten", EmitDefaultValue = false)]
        public ExactDecimal AdRemIBSReten { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "vIBSMonoReten", EmitDefaultValue = false)]
        public ExactDecimal VIBSMonoReten { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "adRemCBSReten", EmitDefaultValue = false)]
        public ExactDecimal AdRemCBSReten { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "vCBSMonoReten", EmitDefaultValue = false)]
        public ExactDecimal VCBSMonoReten { get; set; } = ExactDecimal.Zero;
        public static MonofasiaRetencaoDomain Create(CbsIbsOutput cbs, CbsIbsOutput ibsEstadual, CbsIbsOutput ibsMunicipal)
        {
            var uf = ibsEstadual == null || ibsEstadual.GrupoMonofasia == null ? null : ibsEstadual.GrupoMonofasia.TributoSujeitoRetencao;
            if (uf == null) return null;
            var federal = cbs == null || cbs.GrupoMonofasia == null ? null : cbs.GrupoMonofasia.TributoSujeitoRetencao;
            var resultado = new MonofasiaRetencaoDomain();
            if (federal != null) { resultado.QBCMonoReten = federal.Quantidade; resultado.AdRemCBSReten = federal.AliquotaAdRem; resultado.VCBSMonoReten = federal.Valor; }
            resultado.QBCMonoReten = uf.Quantidade; resultado.AdRemIBSReten = uf.AliquotaAdRem; resultado.VIBSMonoReten = uf.Valor;
            return resultado;
        }
        public static BuilderImpl Builder() { return new BuilderImpl(); }
        public sealed class BuilderImpl
        {
            private ExactDecimal _qBCMonoReten = ExactDecimal.Zero;
            private ExactDecimal _adRemIBSReten = ExactDecimal.Zero;
            private ExactDecimal _vIBSMonoReten = ExactDecimal.Zero;
            private ExactDecimal _adRemCBSReten = ExactDecimal.Zero;
            private ExactDecimal _vCBSMonoReten = ExactDecimal.Zero;
            public BuilderImpl QBCMonoReten(ExactDecimal value) { _qBCMonoReten = value; return this; }
            public BuilderImpl AdRemIBSReten(ExactDecimal value) { _adRemIBSReten = value; return this; }
            public BuilderImpl VIBSMonoReten(ExactDecimal value) { _vIBSMonoReten = value; return this; }
            public BuilderImpl AdRemCBSReten(ExactDecimal value) { _adRemCBSReten = value; return this; }
            public BuilderImpl VCBSMonoReten(ExactDecimal value) { _vCBSMonoReten = value; return this; }
            public MonofasiaRetencaoDomain Build() { return new MonofasiaRetencaoDomain { QBCMonoReten = _qBCMonoReten, AdRemIBSReten = _adRemIBSReten, VIBSMonoReten = _vIBSMonoReten, AdRemCBSReten = _adRemCBSReten, VCBSMonoReten = _vCBSMonoReten }; }
        }
    }
}
