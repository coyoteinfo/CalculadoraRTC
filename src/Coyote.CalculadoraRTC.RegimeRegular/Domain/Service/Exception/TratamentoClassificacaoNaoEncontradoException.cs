// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class TratamentoClassificacaoNaoEncontradoException : EntidadeNaoEncontradaException
    {
        public TratamentoClassificacaoNaoEncontradoException(long? id, DateTime? data) : base(FormatacaoMensagem.Formatar("Tratamento tributário não encontrado para classificação tributária com id %s e data %s", id, data)) { }
    }
}
