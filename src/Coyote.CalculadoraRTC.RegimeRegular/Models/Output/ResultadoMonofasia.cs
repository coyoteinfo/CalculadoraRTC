namespace Coyote.CalculadoraRTC.RegimeRegular.Models.Output
{
    public class ResultadoMonofasia
    {
        public ResultadoEtapaMonofasica Padrao { get; set; }
        public ResultadoEtapaMonofasica Retencao { get; set; }
        public ResultadoEtapaMonofasica RetidoAnteriormente { get; set; }
        public ResultadoDiferimentoMonofasico Diferimento { get; set; }
        public decimal TotalCbs { get; set; }
        public decimal TotalIbs { get; set; }
    }
}
