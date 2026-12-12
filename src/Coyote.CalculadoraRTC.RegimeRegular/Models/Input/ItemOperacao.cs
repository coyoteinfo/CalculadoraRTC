namespace Coyote.CalculadoraRTC.RegimeRegular.Models.Input
{
    public class ItemOperacao
    {
        public int Numero { get; set; }
        public string Ncm { get; set; }
        public string Nbs { get; set; }
        public string Cst { get; set; }
        public string ClassificacaoTributaria { get; set; }
        public decimal? BaseCalculo { get; set; }
        public decimal? Quantidade { get; set; }
        public string Unidade { get; set; }
        public ImpostoSeletivoInput ImpostoSeletivo { get; set; }
        public TributacaoRegularInput TributacaoRegular { get; set; }
        public AliquotasNominais AliquotasNominais { get; set; }
        public ComponentesBaseCalculo ComponentesBaseCalculo { get; set; }
    }
}
