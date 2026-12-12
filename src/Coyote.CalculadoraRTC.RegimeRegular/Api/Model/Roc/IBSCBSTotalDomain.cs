using System.Collections.Generic;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class IBSCBSTotalDomain
    {
        [DataMember(Name = "vBCIBSCBS", EmitDefaultValue = false)] public ExactDecimal VBCIBSCBS { get; set; }
        [DataMember(Name = "gIBS", EmitDefaultValue = false)] public IBSTotalDomain GIBS { get; set; }
        [DataMember(Name = "gCBS", EmitDefaultValue = false)] public CBSTotalDomain GCBS { get; set; }
        [DataMember(Name = "gMono", EmitDefaultValue = false)] public MonofasiaTotalDomain GMono { get; set; }
        [DataMember(Name = "gEstornoCred", EmitDefaultValue = false)] public EstornoCreditoDomain GEstornoCred { get; set; }
        public static IBSCBSTotalDomain Create(IList<ObjetoDomain> detalhes)
        {
            if (detalhes == null || detalhes.Count == 0) return null;
            var total = ExactDecimal.Zero;
            foreach (var item in detalhes) if (item.PossuiBaseCalculoIBSCBS()) total = total.Add(item.GetValorBaseCalculoIBSCBS());
            return new IBSCBSTotalDomain { VBCIBSCBS = total, GIBS = IBSTotalDomain.Create(detalhes), GCBS = CBSTotalDomain.Create(detalhes) ?? new CBSTotalDomain(), GMono = MonofasiaTotalDomain.Create(detalhes) ?? new MonofasiaTotalDomain(), GEstornoCred = EstornoCreditoDomain.Create(detalhes) };
        }
    }
}
