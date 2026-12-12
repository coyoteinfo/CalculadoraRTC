// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class ErroXmlException : ValidacaoException
    {
        public ErroXmlException(string erro) : base(FormatacaoMensagem.Formatar("Erro na validação do XML: %s", erro)) { }
    }
}
