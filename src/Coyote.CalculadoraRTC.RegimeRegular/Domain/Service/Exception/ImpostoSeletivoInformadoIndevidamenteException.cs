// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class ImpostoSeletivoInformadoIndevidamenteException : ValidacaoException
    {
        public ImpostoSeletivoInformadoIndevidamenteException(string ncm, DateTime? data) : base(FormatacaoMensagem.Formatar("Dados do Imposto Seletivo informados indevidamente para NCM %s e data %s", ncm, data)) { }
    }
}
