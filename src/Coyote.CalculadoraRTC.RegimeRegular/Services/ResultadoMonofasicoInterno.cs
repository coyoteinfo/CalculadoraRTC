using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Services
{
    internal sealed class ResultadoMonofasicoInterno
    {
        internal EtapaMonofasicaInterna Padrao { get; set; }
        internal EtapaMonofasicaInterna Retencao { get; set; }
        internal EtapaMonofasicaInterna RetidoAnteriormente { get; set; }
        internal ExactDecimal PercentualDiferimento { get; set; }
        internal ExactDecimal ValorDiferimento { get; set; }
    }
}
