using System.Collections.Generic;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc.Reduce;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class MonofasiaTotalDomain
    {
        [DataMember(Name = "vIBSMono", EmitDefaultValue = false)]
        public ExactDecimal VIBSMono { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "vCBSMono", EmitDefaultValue = false)]
        public ExactDecimal VCBSMono { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "vIBSMonoReten", EmitDefaultValue = false)]
        public ExactDecimal VIBSMonoReten { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "vCBSMonoReten", EmitDefaultValue = false)]
        public ExactDecimal VCBSMonoReten { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "vIBSMonoRet", EmitDefaultValue = false)]
        public ExactDecimal VIBSMonoRet { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "vCBSMonoRet", EmitDefaultValue = false)]
        public ExactDecimal VCBSMonoRet { get; set; } = ExactDecimal.Zero;
        public static MonofasiaTotalDomain Create(IList<ObjetoDomain> detalhes)
        {
            if (detalhes == null || detalhes.Count == 0) return null;
            var total = new MonofasiaTotalAccumulator(); bool tem = false;
            foreach (var item in detalhes) if (item.PossuiMonofasia()) { tem = true; total = total.Add(MonofasiaTotalAccumulator.From(item.GetGIBSCBSMono())); }
            return tem ? total.ToMonofasiaTotal() : null;
        }
    }
}
