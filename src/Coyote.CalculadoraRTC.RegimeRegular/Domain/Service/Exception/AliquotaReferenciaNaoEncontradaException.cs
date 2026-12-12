// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class AliquotaReferenciaNaoEncontradaException : EntidadeNaoEncontradaException
    {
        public AliquotaReferenciaNaoEncontradaException() : base("Alíquota de referência não encontrada") { }
        public AliquotaReferenciaNaoEncontradaException(long? idTributo, DateTime? data) : base(FormatacaoMensagem.Formatar("Alíquota de referência não encontrada para o tributo com id %s e data %s", idTributo, data)) { }
    }
}
