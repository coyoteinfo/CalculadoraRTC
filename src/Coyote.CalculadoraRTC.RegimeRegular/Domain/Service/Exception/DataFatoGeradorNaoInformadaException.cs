// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class DataFatoGeradorNaoInformadaException : CampoInvalidoException
    {
        public DataFatoGeradorNaoInformadaException() : base("A data do fato gerador não foi informada.") { }
    }
}
