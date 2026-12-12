namespace Coyote.CalculadoraRTC.RegimeRegular.Models.Input
{
    public class ImpostoSeletivoInput
    {
        public string Cst { get; set; }
        public string ClassificacaoTributaria { get; set; }
        public decimal? BaseCalculo { get; set; }
        public decimal? Quantidade { get; set; }
        public string Unidade { get; set; }
        public decimal? ImpostoInformado { get; set; }
    }
}
