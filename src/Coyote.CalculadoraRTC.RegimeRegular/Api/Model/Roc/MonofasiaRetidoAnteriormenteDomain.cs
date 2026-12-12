// Adaptado da Receita Federal do Brasil, MIT (2026).
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Output;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class MonofasiaRetidoAnteriormenteDomain
    {
        [DataMember(Name = "qBCMonoRet", EmitDefaultValue = false)]
        public ExactDecimal QBCMonoRet { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "adRemIBSRet", EmitDefaultValue = false)]
        public ExactDecimal AdRemIBSRet { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "vIBSMonoRet", EmitDefaultValue = false)]
        public ExactDecimal VIBSMonoRet { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "adRemCBSRet", EmitDefaultValue = false)]
        public ExactDecimal AdRemCBSRet { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "vCBSMonoRet", EmitDefaultValue = false)]
        public ExactDecimal VCBSMonoRet { get; set; } = ExactDecimal.Zero;
        public static MonofasiaRetidoAnteriormenteDomain Create(CbsIbsOutput cbs, CbsIbsOutput ibsEstadual, CbsIbsOutput ibsMunicipal)
        {
            var uf = ibsEstadual == null || ibsEstadual.GrupoMonofasia == null ? null : ibsEstadual.GrupoMonofasia.TributoRetido;
            if (uf == null) return null;
            var federal = cbs == null || cbs.GrupoMonofasia == null ? null : cbs.GrupoMonofasia.TributoRetido;
            var resultado = new MonofasiaRetidoAnteriormenteDomain();
            if (federal != null) { resultado.QBCMonoRet = federal.Quantidade; resultado.AdRemCBSRet = federal.AliquotaAdRem; resultado.VCBSMonoRet = federal.Valor; }
            resultado.QBCMonoRet = uf.Quantidade; resultado.AdRemIBSRet = uf.AliquotaAdRem; resultado.VIBSMonoRet = uf.Valor;
            return resultado;
        }
        public static BuilderImpl Builder() { return new BuilderImpl(); }
        public sealed class BuilderImpl
        {
            private ExactDecimal _qBCMonoRet = ExactDecimal.Zero;
            private ExactDecimal _adRemIBSRet = ExactDecimal.Zero;
            private ExactDecimal _vIBSMonoRet = ExactDecimal.Zero;
            private ExactDecimal _adRemCBSRet = ExactDecimal.Zero;
            private ExactDecimal _vCBSMonoRet = ExactDecimal.Zero;
            public BuilderImpl QBCMonoRet(ExactDecimal value) { _qBCMonoRet = value; return this; }
            public BuilderImpl AdRemIBSRet(ExactDecimal value) { _adRemIBSRet = value; return this; }
            public BuilderImpl VIBSMonoRet(ExactDecimal value) { _vIBSMonoRet = value; return this; }
            public BuilderImpl AdRemCBSRet(ExactDecimal value) { _adRemCBSRet = value; return this; }
            public BuilderImpl VCBSMonoRet(ExactDecimal value) { _vCBSMonoRet = value; return this; }
            public MonofasiaRetidoAnteriormenteDomain Build() { return new MonofasiaRetidoAnteriormenteDomain { QBCMonoRet = _qBCMonoRet, AdRemIBSRet = _adRemIBSRet, VIBSMonoRet = _vIBSMonoRet, AdRemCBSRet = _adRemCBSRet, VCBSMonoRet = _vCBSMonoRet }; }
        }
    }
}
