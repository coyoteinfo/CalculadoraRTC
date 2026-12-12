// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class AliquotasNominaisInformadasIndevidamenteException : ValidacaoException
    {
        public AliquotasNominaisInformadasIndevidamenteException() : base("As alíquotas nominais não podem ser informadas para operações com fato gerador anterior a 01/01/2027, pois a calculadora resolve as alíquotas vigentes") { }
    }
}
