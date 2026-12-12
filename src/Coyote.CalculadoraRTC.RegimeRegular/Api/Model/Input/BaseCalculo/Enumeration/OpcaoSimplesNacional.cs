// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.BaseCalculo.Enumeration
{
    public sealed class OpcaoSimplesNacional
    {
        public static readonly OpcaoSimplesNacional NAO_OPTANTE = new OpcaoSimplesNacional(1, "Não Optante");
        public static readonly OpcaoSimplesNacional MEI = new OpcaoSimplesNacional(2, "MEI");
        public static readonly OpcaoSimplesNacional OPTANTE_ME_EPP = new OpcaoSimplesNacional(3, "Optante ME/EPP");
        public static readonly OpcaoSimplesNacional OPTANTE_PENDENTE = new OpcaoSimplesNacional(4, "Optante Pendente");
        private static readonly OpcaoSimplesNacional[] TodosValores = { NAO_OPTANTE, MEI, OPTANTE_ME_EPP, OPTANTE_PENDENTE };
        private OpcaoSimplesNacional(int codigo, string descricao) { Codigo = codigo; Descricao = descricao; }
        public int Codigo { get; private set; }
        public string Descricao { get; private set; }
        public override string ToString()
        {
            if (this == NAO_OPTANTE) return "NAO_OPTANTE";
            if (this == MEI) return "MEI";
            if (this == OPTANTE_ME_EPP) return "OPTANTE_ME_EPP";
            if (this == OPTANTE_PENDENTE) return "OPTANTE_PENDENTE";
            return base.ToString();
        }
        public static OpcaoSimplesNacional[] Values() { return (OpcaoSimplesNacional[])TodosValores.Clone(); }
        public static OpcaoSimplesNacional FromCodigo(int codigo)
        {
            foreach (var item in TodosValores) if (item.Codigo == codigo) return item;
            throw new ArgumentException("Código inválido para OpcaoSimplesNacional: " + codigo);
        }
        public bool IsOptante() { return this == OPTANTE_ME_EPP || this == OPTANTE_PENDENTE; }
        public bool IsMei() { return this == MEI; }
        public bool ExigeRegimeApuracao() { return IsOptante(); }
        public bool ProibeRegimeApuracao() { return this == NAO_OPTANTE; }
        public bool IsPendente() { return this == OPTANTE_PENDENTE; }
        public bool VedaLocacao() { return this == MEI || this == OPTANTE_ME_EPP; }
        public bool BaseSNInaplicavel() { return this == NAO_OPTANTE || this == MEI; }
        public static OpcaoSimplesNacional ValueOf(string nome)
        {
            if (nome == null) throw new System.ArgumentNullException("nome");
            if (nome == "NAO_OPTANTE") return NAO_OPTANTE;
            if (nome == "MEI") return MEI;
            if (nome == "OPTANTE_ME_EPP") return OPTANTE_ME_EPP;
            if (nome == "OPTANTE_PENDENTE") return OPTANTE_PENDENTE;
            throw new System.ArgumentException("Enum desconhecido: " + nome);
        }
    }
}
