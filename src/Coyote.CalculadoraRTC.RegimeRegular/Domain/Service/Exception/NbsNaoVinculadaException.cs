// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class NbsNaoVinculadaException : ValidacaoException
    {
        public NbsNaoVinculadaException(string nbs, string cClassTrib, string tributo) : base(FormatacaoMensagem.Formatar("NBS de código %s não vinculada à Classificação Tributária de código %s (%s)", nbs, cClassTrib, tributo)) { }
    }
}
