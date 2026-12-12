using System;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class TributoSituacaoTributariaNaoEncontradoException : EntidadeNaoEncontradaException
    {
        public TributoSituacaoTributariaNaoEncontradoException(long? idTributo, long? idSituacaoTributaria, DateTime? data)
            : base(FormatacaoMensagem.Formatar("Tributo com id s% não encontrado para situação tributária com id %s e data %s", idTributo, idSituacaoTributaria, data)) { }
    }
}
