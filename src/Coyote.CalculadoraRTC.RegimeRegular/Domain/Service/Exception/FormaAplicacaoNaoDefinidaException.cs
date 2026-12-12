// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class FormaAplicacaoNaoDefinidaException : ErroInternoSistemaException
    {
        public FormaAplicacaoNaoDefinidaException() : base("Forma de aplicação da alíquota própria não definida") { }
    }
}
