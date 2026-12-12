// Adaptado da Receita Federal do Brasil, MIT (2026).

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.ExceptionHandler.Enumeration
{
    public sealed class CodigoValidacao
    {
        public static readonly CodigoValidacao NOT_NULL = new CodigoValidacao("NOT_NULL", "NotNull", "VAL-001", "Campo obrigatório não informado", "O campo marcado como obrigatório não foi preenchido na requisição.");
        public static readonly CodigoValidacao NOT_BLANK = new CodigoValidacao("NOT_BLANK", "NotBlank", "VAL-002", "Campo obrigatório em branco", "O campo não pode estar em branco ou conter apenas espaços.");
        public static readonly CodigoValidacao NOT_EMPTY = new CodigoValidacao("NOT_EMPTY", "NotEmpty", "VAL-003", "Lista ou campo não pode estar vazio", "O campo ou lista informado não pode estar vazio.");
        public static readonly CodigoValidacao SIZE = new CodigoValidacao("SIZE", "Size", "VAL-004", "Tamanho fora do intervalo permitido", "O valor informado não atende aos limites de tamanho mínimo e/ou máximo definidos.");
        public static readonly CodigoValidacao MIN = new CodigoValidacao("MIN", "Min", "VAL-005", "Valor abaixo do mínimo permitido", "O valor informado é inferior ao mínimo aceito para o campo.");
        public static readonly CodigoValidacao MAX = new CodigoValidacao("MAX", "Max", "VAL-006", "Valor acima do máximo permitido", "O valor informado é superior ao máximo aceito para o campo.");
        public static readonly CodigoValidacao DECIMAL_MIN = new CodigoValidacao("DECIMAL_MIN", "DecimalMin", "VAL-007", "Valor decimal abaixo do mínimo permitido", "O valor decimal informado é inferior ao mínimo aceito para o campo.");
        public static readonly CodigoValidacao DECIMAL_MAX = new CodigoValidacao("DECIMAL_MAX", "DecimalMax", "VAL-008", "Valor decimal acima do máximo permitido", "O valor decimal informado é superior ao máximo aceito para o campo.");
        public static readonly CodigoValidacao PATTERN = new CodigoValidacao("PATTERN", "Pattern", "VAL-009", "Formato inválido", "O valor informado não atende ao padrão (formato) exigido para o campo.");
        public static readonly CodigoValidacao DIGITS = new CodigoValidacao("DIGITS", "Digits", "VAL-010", "Quantidade de dígitos inválida", "O valor informado não possui a quantidade de dígitos inteiros e/ou decimais esperada.");
        public static readonly CodigoValidacao EMAIL = new CodigoValidacao("EMAIL", "Email", "VAL-011", "E-mail inválido", "O endereço de e-mail informado não é válido.");
        public static readonly CodigoValidacao POSITIVE = new CodigoValidacao("POSITIVE", "Positive", "VAL-012", "Valor deve ser positivo", "O valor informado deve ser um número positivo (maior que zero).");
        public static readonly CodigoValidacao POSITIVE_OR_ZERO = new CodigoValidacao("POSITIVE_OR_ZERO", "PositiveOrZero", "VAL-013", "Valor deve ser positivo ou zero", "O valor informado deve ser um número positivo ou zero.");
        public static readonly CodigoValidacao ASSERT_TRUE = new CodigoValidacao("ASSERT_TRUE", "AssertTrue", "VAL-014", "Condição não atendida", "A condição de validação (assert true) não foi atendida pelo valor informado.");
        public static readonly CodigoValidacao ASSERT_FALSE = new CodigoValidacao("ASSERT_FALSE", "AssertFalse", "VAL-015", "Condição atendida indevidamente", "A condição de validação (assert false) foi atendida quando não deveria.");
        public static readonly CodigoValidacao DESCONHECIDO = new CodigoValidacao("DESCONHECIDO", "_Desconhecido", "VAL-000", "Erro de validação não categorizado", "O tipo de validação aplicado não possui uma categoria específica.");
        private static readonly CodigoValidacao[] items = { NOT_NULL, NOT_BLANK, NOT_EMPTY, SIZE, MIN, MAX, DECIMAL_MIN, DECIMAL_MAX, PATTERN, DIGITS, EMAIL, POSITIVE, POSITIVE_OR_ZERO, ASSERT_TRUE, ASSERT_FALSE, DESCONHECIDO };
        private readonly string nome;
        private CodigoValidacao(string nome, string annotationCode, string code, string titulo, string descricao) { this.nome = nome; AnnotationCode = annotationCode; Code = code; Titulo = titulo; Descricao = descricao; }
        public string AnnotationCode { get; private set; }
        public string Code { get; private set; }
        public string Titulo { get; private set; }
        public string Descricao { get; private set; }
        public override string ToString() { return nome; }
        public static CodigoValidacao[] Values() { return (CodigoValidacao[])items.Clone(); }
        public static string CodeFrom(string annotationCode) { if (annotationCode == null) throw new System.ArgumentNullException("annotationCode"); foreach (var item in items) if (item.AnnotationCode == annotationCode) return item.Code; return "VAL-000"; }
        public static CodigoValidacao FromCodigo(string codigo) { foreach (var item in items) if (item.Code == codigo) return item; return null; }
    }
}
