// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Enumeration
{
    public sealed class PapelAtorEnum
    {
        public static readonly PapelAtorEnum FORNECEDOR = new PapelAtorEnum("FORNECEDOR", "Fornecedor");
        public static readonly PapelAtorEnum ADQUIRENTE = new PapelAtorEnum("ADQUIRENTE", "Adquirente");
        private static readonly PapelAtorEnum[] TodosValores = { FORNECEDOR, ADQUIRENTE };
        private readonly string nomeConstante;
        private PapelAtorEnum(string nome, string valor) { nomeConstante = nome; ValorBanco = valor; }
        public string ValorBanco { get; private set; }
        public static PapelAtorEnum[] Values() { return (PapelAtorEnum[])TodosValores.Clone(); }
        public override string ToString() { return nomeConstante; }
        public string ToValue() { return nomeConstante; }
        public static PapelAtorEnum FromString(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor)) return null;
            foreach (var item in TodosValores) if (item.nomeConstante == valor.ToUpperInvariant()) return item;
            return null;
        }
        public static PapelAtorEnum ValueOf(string nome)
        {
            if (nome == null) throw new System.ArgumentNullException("nome");
            if (nome == "FORNECEDOR") return FORNECEDOR;
            if (nome == "ADQUIRENTE") return ADQUIRENTE;
            throw new System.ArgumentException("Enum desconhecido: " + nome);
        }
    }
}
