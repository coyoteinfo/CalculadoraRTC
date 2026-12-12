// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class TipoAliquotaDesconhecidoException : ValidacaoException
    {
        public TipoAliquotaDesconhecidoException(string tipoAliquota, string cClassTrib, string cst) : base(FormatacaoMensagem.Formatar("Tipo de alíquota (%s) desconhecido para cClassTrib %s e CST %s", tipoAliquota, cClassTrib, cst)) { }
    }
}
