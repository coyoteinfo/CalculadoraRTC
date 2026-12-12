// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class NomenclaturaObrigatoriaNaoInformadaException : ValidacaoException
    {
        public NomenclaturaObrigatoriaNaoInformadaException(string cClassTrib, string siglaDfe) : base(FormatacaoMensagem.Formatar("A Classificação Tributária de código %s exige NCM ou NBS completo para o tipo de documento %s", cClassTrib, siglaDfe)) { }
    }
}
