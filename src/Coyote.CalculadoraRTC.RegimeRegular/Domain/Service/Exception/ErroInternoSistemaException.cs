// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class ErroInternoSistemaException : System.Exception
    {
        public ErroInternoSistemaException(string mensagem) : base(mensagem) { }
        public ErroInternoSistemaException(string mensagem, System.Exception cause) : base(mensagem, cause) { }
    }
}
