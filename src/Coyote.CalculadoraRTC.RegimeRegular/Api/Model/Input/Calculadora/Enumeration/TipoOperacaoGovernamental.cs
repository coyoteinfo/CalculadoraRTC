// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.Calculadora.Enumeration
{
    public sealed class TipoOperacaoGovernamental
    {
        public static readonly TipoOperacaoGovernamental FORNECIMENTO_PAGAMENTO_POSTERIOR = new TipoOperacaoGovernamental(1, "Fornecimento com pagamento posterior");
        public static readonly TipoOperacaoGovernamental RECEBIMENTO_PAGAMENTO_FORNECIMENTO_REALIZADO = new TipoOperacaoGovernamental(2, "Recebimento do pagamento com fornecimento já realizado");
        public static readonly TipoOperacaoGovernamental FORNECIMENTO_PAGAMENTO_REALIZADO = new TipoOperacaoGovernamental(3, "Fornecimento com pagamento já realizado");
        public static readonly TipoOperacaoGovernamental RECEBIMENTO_PAGAMENTO_FORNECIMENTO_POSTERIOR = new TipoOperacaoGovernamental(4, "Recebimento do pagamento com fornecimento posterior");
        public static readonly TipoOperacaoGovernamental FORNECIMENTO_RECEBIMENTO_CONCOMITANTES = new TipoOperacaoGovernamental(5, "Fornecimento e recebimento do pagamento concomitantes");
        private static readonly TipoOperacaoGovernamental[] TodosValores = { FORNECIMENTO_PAGAMENTO_POSTERIOR, RECEBIMENTO_PAGAMENTO_FORNECIMENTO_REALIZADO, FORNECIMENTO_PAGAMENTO_REALIZADO, RECEBIMENTO_PAGAMENTO_FORNECIMENTO_POSTERIOR, FORNECIMENTO_RECEBIMENTO_CONCOMITANTES };
        private TipoOperacaoGovernamental(int codigo, string descricao) { Codigo = codigo; Descricao = descricao; }
        public int Codigo { get; private set; }
        public string Descricao { get; private set; }
        public override string ToString()
        {
            if (this == FORNECIMENTO_PAGAMENTO_POSTERIOR) return "FORNECIMENTO_PAGAMENTO_POSTERIOR";
            if (this == RECEBIMENTO_PAGAMENTO_FORNECIMENTO_REALIZADO) return "RECEBIMENTO_PAGAMENTO_FORNECIMENTO_REALIZADO";
            if (this == FORNECIMENTO_PAGAMENTO_REALIZADO) return "FORNECIMENTO_PAGAMENTO_REALIZADO";
            if (this == RECEBIMENTO_PAGAMENTO_FORNECIMENTO_POSTERIOR) return "RECEBIMENTO_PAGAMENTO_FORNECIMENTO_POSTERIOR";
            if (this == FORNECIMENTO_RECEBIMENTO_CONCOMITANTES) return "FORNECIMENTO_RECEBIMENTO_CONCOMITANTES";
            return base.ToString();
        }
        public static TipoOperacaoGovernamental[] Values() { return (TipoOperacaoGovernamental[])TodosValores.Clone(); }
        public static TipoOperacaoGovernamental FromCodigo(int? codigo)
        {
            foreach (var item in TodosValores) if (item.Codigo == codigo) return item;
            throw new InvalidOperationException("Tipo de operação com ente governamental não mapeado");
        }
        public static TipoOperacaoGovernamental ValueOf(string nome)
        {
            if (nome == null) throw new System.ArgumentNullException("nome");
            if (nome == "FORNECIMENTO_PAGAMENTO_POSTERIOR") return FORNECIMENTO_PAGAMENTO_POSTERIOR;
            if (nome == "RECEBIMENTO_PAGAMENTO_FORNECIMENTO_REALIZADO") return RECEBIMENTO_PAGAMENTO_FORNECIMENTO_REALIZADO;
            if (nome == "FORNECIMENTO_PAGAMENTO_REALIZADO") return FORNECIMENTO_PAGAMENTO_REALIZADO;
            if (nome == "RECEBIMENTO_PAGAMENTO_FORNECIMENTO_POSTERIOR") return RECEBIMENTO_PAGAMENTO_FORNECIMENTO_POSTERIOR;
            if (nome == "FORNECIMENTO_RECEBIMENTO_CONCOMITANTES") return FORNECIMENTO_RECEBIMENTO_CONCOMITANTES;
            throw new System.ArgumentException("Enum desconhecido: " + nome);
        }
    }
}
