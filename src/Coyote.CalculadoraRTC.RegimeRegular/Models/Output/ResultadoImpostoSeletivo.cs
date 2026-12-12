namespace Coyote.CalculadoraRTC.RegimeRegular.Models.Output
{
    public class ResultadoImpostoSeletivo
    {
        public string Cst { get; set; }
        public string ClassificacaoTributaria { get; set; }
        public decimal? BaseCalculo { get; set; }
        public decimal? AliquotaAdValorem { get; set; }
        public decimal? AliquotaAdRem { get; set; }
        public decimal? Quantidade { get; set; }
        public string Unidade { get; set; }
        public decimal? Valor { get; set; }
    }
}
