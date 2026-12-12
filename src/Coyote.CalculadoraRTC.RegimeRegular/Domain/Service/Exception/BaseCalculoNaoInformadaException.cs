// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class BaseCalculoNaoInformadaException : ValidacaoException
    {
        public BaseCalculoNaoInformadaException() : base("A base de cálculo de CBS e IBS deve ser informada quando o grupo do Imposto Seletivo não é informado") { }
    }
}
