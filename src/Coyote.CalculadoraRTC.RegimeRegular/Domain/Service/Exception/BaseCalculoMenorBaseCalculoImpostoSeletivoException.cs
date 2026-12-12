// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class BaseCalculoMenorBaseCalculoImpostoSeletivoException : ValidacaoException
    {
        public BaseCalculoMenorBaseCalculoImpostoSeletivoException(ExactDecimal baseCalculo, ExactDecimal baseCalculoImpostoSeletivo) : base(FormatacaoMensagem.Formatar("A base de cálculo de CBS e IBS informada %s é menor que a base de cálculo do Imposto Seletivo %s", baseCalculo, baseCalculoImpostoSeletivo)) { }
    }
}
