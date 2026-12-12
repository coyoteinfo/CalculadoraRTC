// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class SituacaoTributariaNaoEncontradaException : EntidadeNaoEncontradaException
    {
        public SituacaoTributariaNaoEncontradaException(string codigo, string tributo, DateTime? data) : base(FormatacaoMensagem.Formatar("Situação tributária (CST) não encontrada para código %s e data %s (%s)", codigo, data, tributo)) { }
    }
}
