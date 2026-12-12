// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class TributacaoRegularNaoInformadaException : ValidacaoException
    {
        public TributacaoRegularNaoInformadaException(string cClassTrib, string cst) : base(FormatacaoMensagem.Formatar("Dados da tributação regular devem ser informados para cClassTrib %s e CST %s", cClassTrib, cst)) { }
    }
}
