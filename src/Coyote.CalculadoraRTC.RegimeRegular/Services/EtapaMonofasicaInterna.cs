using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Services
{
    internal sealed class EtapaMonofasicaInterna
    {
        internal ExactDecimal Quantidade { get; set; }
        internal ExactDecimal Aliquota { get; set; }
        internal ExactDecimal Valor { get; set; }
    }
}
