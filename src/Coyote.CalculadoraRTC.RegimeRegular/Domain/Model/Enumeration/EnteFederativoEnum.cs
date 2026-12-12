// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Enumeration
{
    public sealed class EnteFederativoEnum
    {
        public static readonly EnteFederativoEnum UNIAO = new EnteFederativoEnum("UNIAO", "UNIÃO");
        public static readonly EnteFederativoEnum ESTADO = new EnteFederativoEnum("ESTADO", "ESTADO");
        public static readonly EnteFederativoEnum MUNICIPIO = new EnteFederativoEnum("MUNICIPIO", "MUNICÍPIO");
        private static readonly EnteFederativoEnum[] TodosValores = { UNIAO, ESTADO, MUNICIPIO };
        private readonly string nomeConstante;
        private EnteFederativoEnum(string nome, string valor) { nomeConstante = nome; Nome = valor; }
        public string Nome { get; private set; }
        public static EnteFederativoEnum[] Values() { return (EnteFederativoEnum[])TodosValores.Clone(); }
        public override string ToString() { return nomeConstante; }
        public static EnteFederativoEnum Get(string nome)
        {
            foreach (var item in TodosValores) if (item.Nome == nome) return item;
            throw new InvalidOperationException("Entidade federativa não mapeada");
        }
        public static EnteFederativoEnum ValueOf(string nome)
        {
            if (nome == null) throw new System.ArgumentNullException("nome");
            if (nome == "UNIAO") return UNIAO;
            if (nome == "ESTADO") return ESTADO;
            if (nome == "MUNICIPIO") return MUNICIPIO;
            throw new System.ArgumentException("Enum desconhecido: " + nome);
        }
    }
}
