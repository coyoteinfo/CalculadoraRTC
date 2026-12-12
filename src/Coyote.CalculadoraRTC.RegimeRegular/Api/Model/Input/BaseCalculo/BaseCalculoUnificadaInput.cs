using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.BaseCalculo.Enumeration;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.BaseCalculo
{
    [DataContract]
    public sealed class BaseCalculoUnificadaInput
    {
        [DataMember(Name = "anoFatoGerador")]
        public int? AnoFatoGerador { get; set; }
        [DataMember(Name = "tipoDocumento")]
        public int? TipoDocumento { get; set; }
        [DataMember(Name = "natureza")]
        public BaseCalculoNatureza Natureza { get; set; }
        // O Java aplica @JsonUnwrapped; a representação JSON plana fica pendente.
        public ComponentesBaseCalculoInput Componentes { get; set; } = new ComponentesBaseCalculoInput();
    }
}
