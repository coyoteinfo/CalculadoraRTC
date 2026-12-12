// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.BaseCalculo.Enumeration
{
    public sealed class RegimeApuracaoIbsCbsSN
    {
        public static readonly RegimeApuracaoIbsCbsSN IBS_CBS_PELO_SN = new RegimeApuracaoIbsCbsSN(1, "IBS+CBS pelo SN");
        public static readonly RegimeApuracaoIbsCbsSN CBS_PELO_SN_IBS_REGULAR = new RegimeApuracaoIbsCbsSN(2, "CBS pelo SN + IBS regular");
        public static readonly RegimeApuracaoIbsCbsSN AMBOS_REGULARES = new RegimeApuracaoIbsCbsSN(3, "Ambos regulares");
        private static readonly RegimeApuracaoIbsCbsSN[] TodosValores = { IBS_CBS_PELO_SN, CBS_PELO_SN_IBS_REGULAR, AMBOS_REGULARES };
        private RegimeApuracaoIbsCbsSN(int codigo, string descricao) { Codigo = codigo; Descricao = descricao; }
        public int Codigo { get; private set; }
        public string Descricao { get; private set; }
        public override string ToString()
        {
            if (this == IBS_CBS_PELO_SN) return "IBS_CBS_PELO_SN";
            if (this == CBS_PELO_SN_IBS_REGULAR) return "CBS_PELO_SN_IBS_REGULAR";
            if (this == AMBOS_REGULARES) return "AMBOS_REGULARES";
            return base.ToString();
        }
        public static RegimeApuracaoIbsCbsSN[] Values() { return (RegimeApuracaoIbsCbsSN[])TodosValores.Clone(); }
        public static RegimeApuracaoIbsCbsSN FromCodigo(int codigo)
        {
            foreach (var item in TodosValores) if (item.Codigo == codigo) return item;
            throw new ArgumentException("Código inválido para RegimeApuracaoIbsCbsSN: " + codigo);
        }
        public bool IsCalculaBaseSN() { return this != AMBOS_REGULARES; }
        public static RegimeApuracaoIbsCbsSN ValueOf(string nome)
        {
            if (nome == null) throw new System.ArgumentNullException("nome");
            if (nome == "IBS_CBS_PELO_SN") return IBS_CBS_PELO_SN;
            if (nome == "CBS_PELO_SN_IBS_REGULAR") return CBS_PELO_SN_IBS_REGULAR;
            if (nome == "AMBOS_REGULARES") return AMBOS_REGULARES;
            throw new System.ArgumentException("Enum desconhecido: " + nome);
        }
    }
}
