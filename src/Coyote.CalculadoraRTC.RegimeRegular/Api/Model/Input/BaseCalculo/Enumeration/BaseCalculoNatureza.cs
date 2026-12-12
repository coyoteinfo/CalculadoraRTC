using System;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.BaseCalculo.Enumeration
{
    public sealed class BaseCalculoNatureza
    {
        public static readonly BaseCalculoNatureza BEM = new BaseCalculoNatureza("BEM");
        public static readonly BaseCalculoNatureza SERVICO = new BaseCalculoNatureza("SERVICO");
        private readonly string nome;
        private BaseCalculoNatureza(string nome) { this.nome = nome; }
        public bool IsBem() { return this == BEM; }
        public bool IsServico() { return this == SERVICO; }
        public string ToValue() { return nome; }
        public override string ToString() { return nome; }
        public static BaseCalculoNatureza[] Values() { return new[] { BEM, SERVICO }; }
        public static BaseCalculoNatureza FromString(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor)) return null;
            string s = valor.ToUpperInvariant().Replace('Á', 'A').Replace('À', 'A').Replace('Ã', 'A').Replace('Ç', 'C').Replace('É', 'E').Replace('Ê', 'E').Replace('Í', 'I').Replace('Ó', 'O').Replace('Ô', 'O').Replace('Õ', 'O').Replace('Ú', 'U').Replace(' ', '_');
            return s == "BEM" ? BEM : s == "SERVICO" ? SERVICO : null;
        }
        public static BaseCalculoNatureza ValueOf(string nome)
        {
            if (nome == null) throw new System.ArgumentNullException("nome");
            if (nome == "BEM") return BEM;
            if (nome == "SERVICO") return SERVICO;
            throw new System.ArgumentException("Enum desconhecido: " + nome);
        }
    }
}
