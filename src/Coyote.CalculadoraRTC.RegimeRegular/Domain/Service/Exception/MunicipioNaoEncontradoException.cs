// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class MunicipioNaoEncontradoException : EntidadeNaoEncontradaException
    {
        public MunicipioNaoEncontradoException(long? id) : base(FormatacaoMensagem.Formatar("Município de código %d não encontrado", id)) { }
    }
}
