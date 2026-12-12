// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class ClassificacaoTributariaNaoEncontradaException : EntidadeNaoEncontradaException
    {
        public ClassificacaoTributariaNaoEncontradaException(string codigo, string tributo, DateTime? data) : base(FormatacaoMensagem.Formatar("Classificação tributária não encontrada para código %s e data %s (%s)", codigo, data, tributo)) { }
        public ClassificacaoTributariaNaoEncontradaException(long? id) : base(FormatacaoMensagem.Formatar("Classificação tributária não encontrada para id %s", id)) { }
    }
}
