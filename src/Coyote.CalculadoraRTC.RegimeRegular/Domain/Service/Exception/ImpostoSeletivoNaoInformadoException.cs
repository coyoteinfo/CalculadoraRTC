// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class ImpostoSeletivoNaoInformadoException : ValidacaoException
    {
        public ImpostoSeletivoNaoInformadoException(string tipoNomenclatura, string codigoNomenclatura, DateTime? data) : base(FormatacaoMensagem.Formatar("Dados do Imposto Seletivo devem ser informados para %s %s e data %s", tipoNomenclatura, codigoNomenclatura, data)) { }
    }
}
