// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class NcmNaoEncontradaException : EntidadeNaoEncontradaException
    {
        public NcmNaoEncontradaException(string ncm, DateTime? data) : base(FormatacaoMensagem.Formatar("NCM de código %s não encontrada para a data %s", ncm, data)) { }
    }
}
