// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class AliquotaPadraoNaoEncontradaException : EntidadeNaoEncontradaException
    {
        public AliquotaPadraoNaoEncontradaException() : base("Alíquota padrão não encontrada") { }
    }
}
