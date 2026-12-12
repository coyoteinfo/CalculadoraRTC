using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Services
{
    // Valores de homologacao fixados em CalculoCbsIbsService.java da Receita; nao sao aliquotas legais vigentes.
    internal static class ParametrosMonofasiaReferencia
    {
        internal static readonly ExactDecimal Gasolina = ExactDecimal.Parse("0.7925");
        internal static readonly ExactDecimal Etanol = ExactDecimal.Parse("0.1922");
        internal static readonly ExactDecimal PercentualBio = ExactDecimal.Parse("30");
        internal static readonly ExactDecimal PercentualDiferimento = ExactDecimal.Parse("100");
        internal static readonly ExactDecimal VariacaoEtanol = ExactDecimal.Parse("5");
    }
}
