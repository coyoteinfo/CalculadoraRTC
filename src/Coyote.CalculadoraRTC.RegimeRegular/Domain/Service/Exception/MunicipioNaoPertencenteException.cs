// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class MunicipioNaoPertencenteException : ValidacaoException
    {
        public MunicipioNaoPertencenteException(long? idMunicipio, string siglaUF) : base(FormatacaoMensagem.Formatar("Município de código %d não pertence à UF de sigla %s", idMunicipio, siglaUF)) { }
    }
}
