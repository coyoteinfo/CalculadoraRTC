// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class TratamentoTributarioNaoEncontradoException : EntidadeNaoEncontradaException
    {
        public TratamentoTributarioNaoEncontradoException(long? id) : base(FormatacaoMensagem.Formatar("Tratamento tributário com id %s não encontrado", id)) { }
    }
}
