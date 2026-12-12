// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class AliquotaImpostoSeletivoNaoInformadaException : ValidacaoException
    {
        public AliquotaImpostoSeletivoNaoInformadaException(string tipoNomenclatura, string codigoNomenclatura, DateTime? data) : base(FormatacaoMensagem.Formatar("A alíquota do Imposto Seletivo deve ser informada em aliquotasNominais.impostoSeletivo para %s %s e data %s, pois ainda não foi definida em lei", tipoNomenclatura, codigoNomenclatura, data)) { }
    }
}
