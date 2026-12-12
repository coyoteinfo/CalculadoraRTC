using Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Entity;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class TipoDfeNaoTratadoException : ValidacaoException
    {
        public TipoDfeNaoTratadoException(TipoDfe tipo)
            : base(FormatacaoMensagem.Formatar("Tipo de documento fiscal (tpDoc) de código %d (%s) não possui tratamento implementado na calculadora", tipo.Tipo, tipo.Sigla)) { }
    }
}
