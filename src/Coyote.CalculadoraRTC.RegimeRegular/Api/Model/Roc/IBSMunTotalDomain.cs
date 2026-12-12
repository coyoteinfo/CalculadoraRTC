using System.Collections.Generic;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc.Reduce;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class IBSMunTotalDomain
    {
        [DataMember(Name = "vDif", EmitDefaultValue = false)]
        public ExactDecimal VDif { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "vDevTrib", EmitDefaultValue = false)]
        public ExactDecimal VDevTrib { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "vIBSMun", EmitDefaultValue = false)]
        public ExactDecimal VIBSMun { get; set; } = ExactDecimal.Zero;
        public static IBSMunTotalDomain Create(IList<ObjetoDomain> detalhes)
        {
            if (detalhes == null || detalhes.Count == 0) return null;
            var total = new IBSMunTotalAccumulator(); bool tem = false;
            foreach (var item in detalhes) if (item.PossuiIBSMun()) { tem = true; total = total.Add(IBSMunTotalAccumulator.From(item.GetGIBSMun())); }
            return tem ? total.ToIBSMunTotal() : null;
        }
    }
}
