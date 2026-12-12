// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class AliquotaAdRemNaoEncontradaException : EntidadeNaoEncontradaException
    {
        public AliquotaAdRemNaoEncontradaException(string ncm, long? idTributo, DateTime? data) : base(FormatacaoMensagem.Formatar("Alíquota ad rem não encontrada para NCM %s e data %s (idTributo: %s)", ncm, data, idTributo)) { }
    }
}
