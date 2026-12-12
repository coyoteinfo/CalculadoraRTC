// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Enumeration
{
    public sealed class TributoEnum
    {
        public static readonly TributoEnum IS = new TributoEnum(1, "Imposto Seletivo");
        public static readonly TributoEnum CBS = new TributoEnum(2, "CBS");
        public static readonly TributoEnum IBS_ESTADUAL = new TributoEnum(3, "IBS Estadual");
        public static readonly TributoEnum IBS_MUNICIPAL = new TributoEnum(4, "IBS Municipal");
        private static readonly TributoEnum[] TodosValores = { IS, CBS, IBS_ESTADUAL, IBS_MUNICIPAL };
        private TributoEnum(long codigo, string descricao) { Codigo = codigo; Nome = descricao; }
        public long Codigo { get; private set; }
        public string Nome { get; private set; }
        public override string ToString()
        {
            if (this == IS) return "IS";
            if (this == CBS) return "CBS";
            if (this == IBS_ESTADUAL) return "IBS_ESTADUAL";
            if (this == IBS_MUNICIPAL) return "IBS_MUNICIPAL";
            return base.ToString();
        }
        public static TributoEnum[] Values() { return (TributoEnum[])TodosValores.Clone(); }
        public static TributoEnum Get(long codigo)
        {
            foreach (var item in TodosValores) if (item.Codigo == codigo) return item;
            throw new InvalidOperationException("Tributo não mapeado");
        }
        public static TributoEnum ValueOf(string nome)
        {
            if (nome == null) throw new System.ArgumentNullException("nome");
            if (nome == "IS") return IS;
            if (nome == "CBS") return CBS;
            if (nome == "IBS_ESTADUAL") return IBS_ESTADUAL;
            if (nome == "IBS_MUNICIPAL") return IBS_MUNICIPAL;
            throw new System.ArgumentException("Enum desconhecido: " + nome);
        }
    }
}
