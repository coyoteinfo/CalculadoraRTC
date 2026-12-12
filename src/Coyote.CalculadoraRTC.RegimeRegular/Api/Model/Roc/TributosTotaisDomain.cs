using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class TributosTotaisDomain
    {
        [DataMember(Name = "ISTot", EmitDefaultValue = false)] public ImpostoSeletivoTotalDomain ISTot { get; set; }
        [DataMember(Name = "IBSCBSTot", EmitDefaultValue = false)] public IBSCBSTotalDomain IBSCBSTot { get; set; }
        public static TributosTotaisDomain Create(IList<ObjetoDomain> detalhes) { return new TributosTotaisDomain { ISTot = ImpostoSeletivoTotalDomain.Create(detalhes), IBSCBSTot = IBSCBSTotalDomain.Create(detalhes) }; }
    }
}
