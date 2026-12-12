namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.BaseCalculo.Enumeration
{
    public sealed class TipoAjusteNfse
    {
        public static readonly TipoAjusteNfse SUBCONTRATACAO = new TipoAjusteNfse("SUBCONTRATACAO", "101", true, false, false);
        public static readonly TipoAjusteNfse CONSORCIO = new TipoAjusteNfse("CONSORCIO", "102", true, false, false);
        public static readonly TipoAjusteNfse INTERMEDIACAO = new TipoAjusteNfse("INTERMEDIACAO", "103", true, false, false);
        public static readonly TipoAjusteNfse CESSAO_MAO_OBRA = new TipoAjusteNfse("CESSAO_MAO_OBRA", "104", true, false, false);
        public static readonly TipoAjusteNfse RESSARCIMENTO = new TipoAjusteNfse("RESSARCIMENTO", "105", true, false, false);
        public static readonly TipoAjusteNfse OUTROS = new TipoAjusteNfse("OUTROS", "199", true, false, true);
        public static readonly TipoAjusteNfse PROFISSIONAL_PARCEIRO = new TipoAjusteNfse("PROFISSIONAL_PARCEIRO", "9", false, true, false);
        private static readonly TipoAjusteNfse[] todos = { SUBCONTRATACAO, CONSORCIO, INTERMEDIACAO, CESSAO_MAO_OBRA, RESSARCIMENTO, OUTROS, PROFISSIONAL_PARCEIRO };
        private readonly string nome;
        private readonly bool ibsCbs, sn, descricao;
        private TipoAjusteNfse(string nome, string codigo, bool ibsCbs, bool sn, bool descricao) { this.nome = nome; Codigo = codigo; this.ibsCbs = ibsCbs; this.sn = sn; this.descricao = descricao; }
        public string Codigo { get; private set; }
        public bool RepercuteIbsCbs() { return ibsCbs; }
        public bool RepercuteSN() { return sn; }
        public bool RequerDescricao() { return descricao; }
        public override string ToString() { return nome; }
        public static TipoAjusteNfse[] Values() { return (TipoAjusteNfse[])todos.Clone(); }
        public static TipoAjusteNfse PorCodigo(string codigo) { foreach (var item in todos) if (item.Codigo == codigo) return item; return null; }
        public static bool IsConhecido(string codigo) { return PorCodigo(codigo) != null; }
        public static bool RepercuteIbsCbs(string codigo) { var item = PorCodigo(codigo); return item != null && item.RepercuteIbsCbs(); }
        public static bool RepercuteSN(string codigo) { var item = PorCodigo(codigo); return item != null && item.RepercuteSN(); }
        public static bool RequerDescricao(string codigo) { var item = PorCodigo(codigo); return item != null && item.RequerDescricao(); }
        public static TipoAjusteNfse ValueOf(string nome)
        {
            if (nome == null) throw new System.ArgumentNullException("nome");
            if (nome == "SUBCONTRATACAO") return SUBCONTRATACAO;
            if (nome == "CONSORCIO") return CONSORCIO;
            if (nome == "INTERMEDIACAO") return INTERMEDIACAO;
            if (nome == "CESSAO_MAO_OBRA") return CESSAO_MAO_OBRA;
            if (nome == "RESSARCIMENTO") return RESSARCIMENTO;
            if (nome == "OUTROS") return OUTROS;
            if (nome == "PROFISSIONAL_PARCEIRO") return PROFISSIONAL_PARCEIRO;
            throw new System.ArgumentException("Enum desconhecido: " + nome);
        }
    }
}
