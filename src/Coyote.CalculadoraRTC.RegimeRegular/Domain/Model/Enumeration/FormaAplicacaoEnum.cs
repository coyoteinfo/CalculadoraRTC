// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Enumeration
{
    public sealed class FormaAplicacaoEnum
    {
        public static readonly FormaAplicacaoEnum SUBSTITUICAO = new FormaAplicacaoEnum("SUBSTITUICAO", "Substitui a alíquota de referência pelo percentual informado");
        public static readonly FormaAplicacaoEnum ACRESCIMO = new FormaAplicacaoEnum("ACRESCIMO", "Acrescenta os pontos percentuais informados à alíquota de referência");
        public static readonly FormaAplicacaoEnum DECRESCIMO = new FormaAplicacaoEnum("DECRESCIMO", "Diminui os pontos percentuais informados à alíquota de referência");
        private static readonly FormaAplicacaoEnum[] TodosValores = { SUBSTITUICAO, ACRESCIMO, DECRESCIMO };
        private readonly string nomeConstante;
        private FormaAplicacaoEnum(string nome, string valor) { nomeConstante = nome; Descricao = valor; }
        public string Descricao { get; private set; }
        public static FormaAplicacaoEnum[] Values() { return (FormaAplicacaoEnum[])TodosValores.Clone(); }
        public override string ToString() { return nomeConstante; }
        public static FormaAplicacaoEnum ValueOf(string nome)
        {
            if (nome == null) throw new System.ArgumentNullException("nome");
            if (nome == "SUBSTITUICAO") return SUBSTITUICAO;
            if (nome == "ACRESCIMO") return ACRESCIMO;
            if (nome == "DECRESCIMO") return DECRESCIMO;
            throw new System.ArgumentException("Enum desconhecido: " + nome);
        }
    }
}
