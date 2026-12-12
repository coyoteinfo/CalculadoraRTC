// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class NcmNaoVinculadaException : ValidacaoException
    {
        public NcmNaoVinculadaException(string ncm, string cClassTrib, string tributo) : base(FormatacaoMensagem.Formatar("NCM de código %s não vinculada à Classificação Tributária de código %s (%s)", ncm, cClassTrib, tributo)) { }
    }
}
