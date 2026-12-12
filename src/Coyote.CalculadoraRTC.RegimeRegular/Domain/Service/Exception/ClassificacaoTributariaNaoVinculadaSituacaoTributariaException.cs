// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class ClassificacaoTributariaNaoVinculadaSituacaoTributariaException : ValidacaoException
    {
        public ClassificacaoTributariaNaoVinculadaSituacaoTributariaException(string cClassTrib, string cst, string tributo) : base(FormatacaoMensagem.Formatar("Classificação tributária (cClassTrib) de código %s não está vinculada à situação tributária (CST) de código %s (%s)", cClassTrib, cst, tributo)) { }
    }
}
