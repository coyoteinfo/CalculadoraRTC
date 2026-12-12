// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class ImpostoSeletivoNaoAdmitidoTipoDfeException : ValidacaoException
    {
        public ImpostoSeletivoNaoAdmitidoTipoDfeException(int? tpDoc, string nomenclatura, string codigo) : base(FormatacaoMensagem.Formatar("O tipo de documento fiscal (tpDoc) %d não admite Imposto Seletivo, exigido para %s de código %s", tpDoc, nomenclatura, codigo)) { }
    }
}
