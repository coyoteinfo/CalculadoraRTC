using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class ValoresTotaisDomain
    {
        [DataMember(Name = "tribCalc", EmitDefaultValue = false)] public TributosTotaisDomain TribCalc { get; set; }
        public static ValoresTotaisDomain Create(IList<ObjetoDomain> detalhes) { return new ValoresTotaisDomain { TribCalc = TributosTotaisDomain.Create(detalhes) }; }
    }
}
