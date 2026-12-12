// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class ErroAvaliadorExpressaoAritmeticaException : ValidacaoException
    {
        public ErroAvaliadorExpressaoAritmeticaException(string erro) : base(FormatacaoMensagem.Formatar("Erro na avaliação de expressão aritmética (%s)", erro)) { }
    }
}
