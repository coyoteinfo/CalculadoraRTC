// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Enumeration
{
    public sealed class TipoAliquotaEnum
    {
        public static readonly TipoAliquotaEnum PROPRIA = new TipoAliquotaEnum("PROPRIA", "Própria");
        public static readonly TipoAliquotaEnum REFERENCIA = new TipoAliquotaEnum("REFERENCIA", "Referência");
        public static readonly TipoAliquotaEnum SETOR_FIXA = new TipoAliquotaEnum("SETOR_FIXA", "Por setor e fixa");
        public static readonly TipoAliquotaEnum SEM_DESTAQUE_TRIBUTO = new TipoAliquotaEnum("SEM_DESTAQUE_TRIBUTO", "Sem destaque de tributo");
        private static readonly TipoAliquotaEnum[] TodosValores = { PROPRIA, REFERENCIA, SETOR_FIXA, SEM_DESTAQUE_TRIBUTO };
        private readonly string nomeConstante;
        private TipoAliquotaEnum(string nome, string valor) { nomeConstante = nome; Nome = valor; }
        public string Nome { get; private set; }
        public static TipoAliquotaEnum[] Values() { return (TipoAliquotaEnum[])TodosValores.Clone(); }
        public override string ToString() { return nomeConstante; }
        public static TipoAliquotaEnum Get(string nome)
        {
            foreach (var item in TodosValores) if (item.Nome == nome) return item;
            throw new InvalidOperationException("Tipo de aliquota não mapeado");
        }
        public static TipoAliquotaEnum ValueOf(string nome)
        {
            if (nome == null) throw new System.ArgumentNullException("nome");
            if (nome == "PROPRIA") return PROPRIA;
            if (nome == "REFERENCIA") return REFERENCIA;
            if (nome == "SETOR_FIXA") return SETOR_FIXA;
            if (nome == "SEM_DESTAQUE_TRIBUTO") return SEM_DESTAQUE_TRIBUTO;
            throw new System.ArgumentException("Enum desconhecido: " + nome);
        }
    }
}
