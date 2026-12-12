// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class IndicadorOperacaoNaoEncontradoException : EntidadeNaoEncontradaException
    {
        public IndicadorOperacaoNaoEncontradoException(string cIndOp, DateTime? data) : base(FormatacaoMensagem.Formatar("Indicador de operação '%s' não encontrado para a data %s", cIndOp, data)) { }
    }
}
