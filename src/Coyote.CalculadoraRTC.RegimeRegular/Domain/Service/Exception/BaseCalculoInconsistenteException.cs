// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class BaseCalculoInconsistenteException : ValidacaoException
    {
        public BaseCalculoInconsistenteException(ExactDecimal baseCalculo, ExactDecimal baseCalculoImpostoSeletivo, ExactDecimal impostoSeletivoInformado) : base(FormatacaoMensagem.Formatar("A base de cálculo de CBS e IBS informada %s difere da soma da base de cálculo do Imposto Seletivo %s com o Imposto Seletivo informado %s", baseCalculo, baseCalculoImpostoSeletivo, impostoSeletivoInformado)) { }
    }
}
