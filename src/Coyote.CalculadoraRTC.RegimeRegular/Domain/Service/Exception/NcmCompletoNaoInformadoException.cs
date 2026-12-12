// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class NcmCompletoNaoInformadoException : ValidacaoException
    {
        public NcmCompletoNaoInformadoException() : base("NCM completo não informado") { }
    }
}
