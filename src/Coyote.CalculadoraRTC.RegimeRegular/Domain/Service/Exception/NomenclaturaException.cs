namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class NomenclaturaException : ValidacaoException
    {
        public NomenclaturaException(string mensagem) : base(FormatacaoMensagem.Formatar(mensagem)) { }
    }
}
