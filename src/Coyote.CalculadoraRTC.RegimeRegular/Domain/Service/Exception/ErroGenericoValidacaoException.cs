// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class ErroGenericoValidacaoException : ValidacaoException
    {
        public ErroGenericoValidacaoException(string mensagem) : base(mensagem) { }
    }
}
