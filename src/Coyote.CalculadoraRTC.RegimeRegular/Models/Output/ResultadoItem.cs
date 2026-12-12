using System.Collections.Generic;
using Coyote.CalculadoraRTC.RegimeRegular.Enums;

namespace Coyote.CalculadoraRTC.RegimeRegular.Models.Output
{
    public class ResultadoItem
    {
        public int Numero { get; set; }
        public EstadoItem Estado { get; set; }
        public ResultadoTributo Cbs { get; set; }
        public ResultadoTributo IbsEstadual { get; set; }
        public ResultadoTributo IbsMunicipal { get; set; }
        public ResultadoImpostoSeletivo ImpostoSeletivo { get; set; }
        public ResultadoMonofasia Monofasia { get; set; }
        public List<ErroCalculo> Erros { get; set; } = new List<ErroCalculo>();
    }
}
