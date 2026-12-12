namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class ErroFaltaImplementacaoException : ValidacaoException
    {
        public ErroFaltaImplementacaoException(string erro)
            : base(FormatacaoMensagem.Formatar("A classificação tributária %s ainda não possui tratamento tributário implementado na Calculadora. Essa funcionalidade está prevista no roadmap e será disponibilizada em versão futura.", erro)) { }
        public ErroFaltaImplementacaoException(string mensagemFormatada, params object[] args)
            : base(FormatacaoMensagem.Formatar(mensagemFormatada, args)) { }
    }
}
