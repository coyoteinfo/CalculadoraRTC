namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.BaseCalculo.Enumeration
{
    public sealed class SituacaoOperacaoNfse
    {
        public static readonly SituacaoOperacaoNfse COMUM = new SituacaoOperacaoNfse("COMUM", "comum");
        public static readonly SituacaoOperacaoNfse SALAO_PARCEIRO = new SituacaoOperacaoNfse("SALAO_PARCEIRO", "salaoParceiro");
        public static readonly SituacaoOperacaoNfse LOCACAO_9903 = new SituacaoOperacaoNfse("LOCACAO_9903", "locacao9903");
        private readonly string nome;
        private SituacaoOperacaoNfse(string nome, string valor) { this.nome = nome; Valor = valor; }
        public string Valor { get; private set; }
        public bool IsLocacao() { return this == LOCACAO_9903; }
        public bool IsSalaoParceiro() { return this == SALAO_PARCEIRO; }
        public bool IgnoraDocumentos() { return IsLocacao(); }
        public override string ToString() { return nome; }
        public static SituacaoOperacaoNfse[] Values() { return new[] { COMUM, SALAO_PARCEIRO, LOCACAO_9903 }; }
        public static SituacaoOperacaoNfse ValueOf(string nome)
        {
            if (nome == null) throw new System.ArgumentNullException("nome");
            if (nome == "COMUM") return COMUM;
            if (nome == "SALAO_PARCEIRO") return SALAO_PARCEIRO;
            if (nome == "LOCACAO_9903") return LOCACAO_9903;
            throw new System.ArgumentException("Enum desconhecido: " + nome);
        }
    }
}
