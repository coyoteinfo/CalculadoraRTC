using System.Collections.Generic;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc.Reduce;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class EstornoCreditoDomain
    {
        [DataMember(Name = "vIBSEstCred", EmitDefaultValue = false)] public ExactDecimal VIBSEstCred { get; set; }
        [DataMember(Name = "vCBSEstCred", EmitDefaultValue = false)] public ExactDecimal VCBSEstCred { get; set; }
        public static EstornoCreditoDomain Create(IList<ObjetoDomain> detalhes)
        {
            if (detalhes == null || detalhes.Count == 0) return null;
            var total = new EstornoCreditoAccumulator(); bool tem = false;
            foreach (var item in detalhes) if (item.PossuiEstornoCredito()) { tem = true; total = total.Add(EstornoCreditoAccumulator.From(item.GetGEstornoCred())); }
            return tem ? total.ToEstornoCreditoDomainTotal() : null;
        }
    }
}
