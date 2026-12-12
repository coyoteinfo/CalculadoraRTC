// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class AliquotaNaoEncontradaException : EntidadeNaoEncontradaException
    {
        public AliquotaNaoEncontradaException(long idTributo, long? codigoUf, long? municipio, DateTime? data) : base(FormatacaoMensagem.Formatar("Alíquota de referencia ou padrão não encontrada para o tributo com id %s, UF %s, município %s e data %s", idTributo, codigoUf, municipio, data)) { }
    }
}
