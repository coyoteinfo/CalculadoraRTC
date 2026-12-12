using Coyote.CalculadoraRTC.RegimeRegular.Enums;

namespace Coyote.CalculadoraRTC.RegimeRegular.Models.Input
{
    public class CompraGovernamental
    {
        public TipoEnteGovernamental TipoEnte { get; set; }
        public TipoOperacaoGovernamental? TipoOperacao { get; set; }
    }
}
