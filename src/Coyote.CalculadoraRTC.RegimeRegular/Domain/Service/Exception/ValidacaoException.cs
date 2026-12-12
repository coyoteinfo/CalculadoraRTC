// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public abstract class ValidacaoException : System.Exception
    {
        protected ValidacaoException(string mensagem) : base(mensagem) { }
    }
}
