// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public abstract class NegocioException : System.Exception
    {
        protected NegocioException(string mensagem) : base(mensagem) { }
    }
}
