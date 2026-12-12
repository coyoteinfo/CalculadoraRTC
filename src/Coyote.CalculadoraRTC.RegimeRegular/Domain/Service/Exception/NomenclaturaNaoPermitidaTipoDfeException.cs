// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class NomenclaturaNaoPermitidaTipoDfeException : ValidacaoException
    {
        public NomenclaturaNaoPermitidaTipoDfeException(string cClassTrib, string siglaDfe) : base(FormatacaoMensagem.Formatar("NCM/NBS não permitido para a Classificação Tributária de código %s no tipo de documento %s", cClassTrib, siglaDfe)) { }
    }
}
