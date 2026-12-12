// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class NcmNbsSimultaneasException : ValidacaoException
    {
        public NcmNbsSimultaneasException() : base("Não é permitido informar NCM e NBS simultaneamente para um item") { }
    }
}
