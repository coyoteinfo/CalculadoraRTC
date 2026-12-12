using System.Collections.Generic;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class ImpostoSeletivoTotalDomain
    {
        [DataMember(Name = "vIS", EmitDefaultValue = false)] public ExactDecimal VIS { get; set; } = ExactDecimal.Zero;
        public static ImpostoSeletivoTotalDomain Create(IList<ObjetoDomain> detalhes)
        {
            if (detalhes == null || detalhes.Count == 0) return null;
            var valor = ExactDecimal.Zero; bool tem = false;
            foreach (var item in detalhes) if (item.PossuiImpostoSeletivo()) { tem = true; valor = valor.Add(item.GetValorImpostoSeletivo()); }
            return tem ? new ImpostoSeletivoTotalDomain { VIS = valor } : null;
        }
    }
}
