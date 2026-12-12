// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class NbsNaoEncontradaException : EntidadeNaoEncontradaException
    {
        public NbsNaoEncontradaException(string nbs, DateTime? data) : base(FormatacaoMensagem.Formatar("NBS de código %s não encontrada para a data %s", nbs, data)) { }
    }
}
