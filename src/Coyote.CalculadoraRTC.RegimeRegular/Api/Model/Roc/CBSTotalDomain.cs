using System.Collections.Generic;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc.Reduce;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class CBSTotalDomain
    {
        [DataMember(Name = "vDif", EmitDefaultValue = false)]
        public ExactDecimal VDif { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "vDevTrib", EmitDefaultValue = false)]
        public ExactDecimal VDevTrib { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "vCBS", EmitDefaultValue = false)]
        public ExactDecimal VCBS { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "vCredPres", EmitDefaultValue = false)]
        public ExactDecimal VCredPres { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "vCredPresCondSus", EmitDefaultValue = false)]
        public ExactDecimal VCredPresCondSus { get; set; } = ExactDecimal.Zero;
        public static CBSTotalDomain Create(IList<ObjetoDomain> detalhes)
        {
            if (detalhes == null || detalhes.Count == 0) return null;
            var total = new CBSTotalAccumulator(); bool tem = false;
            foreach (var item in detalhes) if (item.PossuiCbs() || item.PossuiCredPresCbs()) { tem = true; total = total.Add(CBSTotalAccumulator.From(item.GetGCBS(), item.GetCredPresCbs())); }
            return tem ? total.ToCBSTotal() : null;
        }
    }
}
