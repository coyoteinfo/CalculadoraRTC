using System.Collections.Generic;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc.Reduce;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class IBSUFTotalDomain
    {
        [DataMember(Name = "vDif", EmitDefaultValue = false)]
        public ExactDecimal VDif { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "vDevTrib", EmitDefaultValue = false)]
        public ExactDecimal VDevTrib { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "vIBSUF", EmitDefaultValue = false)]
        public ExactDecimal VIBSUF { get; set; } = ExactDecimal.Zero;
        public static IBSUFTotalDomain Create(IList<ObjetoDomain> detalhes)
        {
            if (detalhes == null || detalhes.Count == 0) return null;
            var total = new IBSUFTotalAccumulator(); bool tem = false;
            foreach (var item in detalhes) if (item.PossuiIBSUF()) { tem = true; total = total.Add(IBSUFTotalAccumulator.From(item.GetGIBSUF())); }
            return tem ? total.ToIBSUFTotal() : null;
        }
    }
}
