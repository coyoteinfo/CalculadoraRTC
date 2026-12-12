// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class ClassificacaoTributariaNaoVinculadaTipoDfeException : ValidacaoException
    {
        public ClassificacaoTributariaNaoVinculadaTipoDfeException(string cClassTrib, int? tpDoc, string tributos) : base(FormatacaoMensagem.Formatar("Classificação Tributária de código %s não vinculada ao tipo de documento fiscal (tpDoc) %d (%s)", cClassTrib, tpDoc, tributos)) { }
    }
}
