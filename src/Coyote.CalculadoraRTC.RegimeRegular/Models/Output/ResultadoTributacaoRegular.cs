namespace Coyote.CalculadoraRTC.RegimeRegular.Models.Output
{
    public class ResultadoTributacaoRegular
    {
        public string Cst { get; set; }
        public string ClassificacaoTributaria { get; set; }
        public decimal? BaseCalculo { get; set; }
        public decimal? AliquotaEfetiva { get; set; }
        public decimal? Valor { get; set; }
    }
}
