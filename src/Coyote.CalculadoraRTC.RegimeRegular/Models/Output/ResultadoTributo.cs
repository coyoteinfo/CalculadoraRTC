using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Models.Output
{
    public class ResultadoTributo
    {
        public decimal? BaseCalculo { get; set; }
        public decimal? Aliquota { get; set; }
        public decimal? PercentualReducao { get; set; }
        public decimal? AliquotaEfetiva { get; set; }
        public decimal? PercentualDiferimento { get; set; }
        public decimal? ValorDiferimento { get; set; }
        public decimal? Valor { get; set; }
        public ResultadoTributacaoRegular TributacaoRegular { get; set; }
        public ResultadoCompraGovernamental CompraGovernamental { get; set; }

        internal ExactDecimal AliquotaEfetivaInterna { get; set; }
    }
}
