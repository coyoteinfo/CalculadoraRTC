// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class NomenclaturaIncompativelTipoDfeException : ValidacaoException
    {
        public NomenclaturaIncompativelTipoDfeException(string nomenclatura, string cClassTrib, string siglaDfe) : base(FormatacaoMensagem.Formatar("%s não permitida para a Classificação Tributária de código %s no tipo de documento %s", nomenclatura, cClassTrib, siglaDfe)) { }
    }
}
