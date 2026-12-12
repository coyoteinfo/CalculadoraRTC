// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class FundamentacaoClassificacaoNaoEncontradaException : EntidadeNaoEncontradaException
    {
        public FundamentacaoClassificacaoNaoEncontradaException(long? id, DateTime? data) : base(FormatacaoMensagem.Formatar("Fundamentação legal não encontrada para classificação tributária de id %s e data %s", id, data)) { }
    }
}
