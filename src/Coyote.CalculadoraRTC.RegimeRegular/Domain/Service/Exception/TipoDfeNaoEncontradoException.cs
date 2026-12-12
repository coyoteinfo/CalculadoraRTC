// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class TipoDfeNaoEncontradoException : ValidacaoException
    {
        public TipoDfeNaoEncontradoException(int? tpDoc, DateTime? data) : base(FormatacaoMensagem.Formatar("Tipo de documento fiscal (tpDoc) de código %d não encontrado ou fora de vigência na data %s", tpDoc, data)) { }
    }
}
