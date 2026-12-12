// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class UfNaoEncontradaException : EntidadeNaoEncontradaException
    {
        public UfNaoEncontradaException(string siglaUf) : base(FormatacaoMensagem.Formatar("UF de sigla %s não encontrada", siglaUf)) { }
    }
}
