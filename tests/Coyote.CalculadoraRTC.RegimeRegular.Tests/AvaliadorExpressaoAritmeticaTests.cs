using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Services;

namespace Coyote.CalculadoraRTC.RegimeRegular.Tests
{
    public sealed class AvaliadorExpressaoAritmeticaTests
    {
        private readonly AvaliadorExpressaoAritmetica avaliador = new AvaliadorExpressaoAritmetica();
        private readonly IDictionary<string, ExactDecimal> variaveis = new Dictionary<string, ExactDecimal>
        {
            { "baseCalculo", ExactDecimal.Parse("100") },
            { "aliquotaEfetiva", ExactDecimal.Parse("0.125") },
            { "baseCalculoInformada", ExactDecimal.Parse("200") },
            { "impostoSeletivoInformado", ExactDecimal.Parse("10") },
            { "impostoSeletivoCalculado", ExactDecimal.Parse("12.5") },
            { "aliquota", ExactDecimal.Parse("0.2") },
            { "percentualReducao", ExactDecimal.Parse("0.5") },
            { "pRedutorCompraGov", ExactDecimal.Parse("25") },
            { "aliquotaAdValorem", ExactDecimal.Parse("0.1") },
            { "quantidade", ExactDecimal.Parse("8") },
            { "aliquotaAdRem", ExactDecimal.Parse("1.5") },
            { "pBio", ExactDecimal.Parse("0.2") },
            { "aliquotaAdRemSecundaria", ExactDecimal.Parse("2") }
        };

        [Theory]
        [InlineData("baseCalculo*aliquotaEfetiva", "12.5")]
        [InlineData("baseCalculoInformada-impostoSeletivoInformado+impostoSeletivoCalculado", "202.5")]
        [InlineData("baseCalculoInformada*0.5", "100")]
        [InlineData("aliquota*(1-percentualReducao)*(1-pRedutorCompraGov/100)", "0.075")]
        [InlineData("baseCalculo*aliquotaAdValorem+quantidade*aliquotaAdRem", "22")]
        [InlineData("(pBio/(1-pBio))*quantidade*aliquotaAdRemSecundaria", "4")]
        [InlineData("5/100", "0.05")]
        [InlineData("1/2", "0.5")]
        [InlineData("100*3/4", "75")]
        [InlineData("1/3", "0.3333333333333333333333333333333333")]
        [InlineData("0.12345678901*0.10987654321", "0.0135650052122251181221")]
        [InlineData(" 2 + 3 * 4 ", "14")]
        [InlineData("(2 + 3) * 4", "20")]
        [InlineData("20 / 5 / 2", "2")]
        [InlineData("20 - 5 - 2", "13")]
        [InlineData("-(-2) + +3 * --2", "8")]
        [InlineData(".5 + 1.", "1.5")]
        public void AvaliaExpressoesSemArredondamentoFinal(string expressao, string esperado)
        {
            ExactDecimal resultado = avaliador.Avaliar(expressao, variaveis);

            Assert.Equal(0, resultado.CompareTo(ExactDecimal.Parse(esperado)));
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("1+")]
        [InlineData("(1+2")]
        [InlineData("1+2)")]
        [InlineData("2(3)")]
        [InlineData("1 2")]
        [InlineData("1..2")]
        [InlineData(".")]
        [InlineData("1,2")]
        [InlineData("1e3")]
        [InlineData("2^3")]
        [InlineData("2%3")]
        [InlineData("1/**2")]
        public void RejeitaSintaxeInvalida(string expressao)
        {
            Assert.Throws<FormatException>(() => avaliador.Avaliar(expressao, variaveis));
        }

        [Fact]
        public void RejeitaVariaveisAusentesNulasEComCaixaDiferente()
        {
            var semDistincaoDeCaixa = new Dictionary<string, ExactDecimal>(StringComparer.OrdinalIgnoreCase)
            {
                { "aliquota", ExactDecimal.One },
                { "nulo", null! }
            };

            Assert.Throws<ArgumentException>(() => avaliador.Avaliar("desconhecida", variaveis));
            Assert.Throws<ArgumentException>(() => avaliador.Avaliar("funcao(2)", variaveis));
            Assert.Throws<ArgumentException>(() => avaliador.Avaliar("Aliquota", semDistincaoDeCaixa));
            Assert.Throws<ArgumentException>(() => avaliador.Avaliar("nulo", semDistincaoDeCaixa));
            Assert.Throws<ArgumentNullException>(() => avaliador.Avaliar(null!, variaveis));
            Assert.Throws<ArgumentNullException>(() => avaliador.Avaliar("1", null!));
            Assert.Throws<DivideByZeroException>(() => avaliador.Avaliar("1/(2-2)", variaveis));
        }

        [Fact]
        public void LimitaComprimentoEProfundidade()
        {
            string profundidadePermitida = new string('(', AvaliadorExpressaoAritmetica.ProfundidadeMaxima)
                + "1" + new string(')', AvaliadorExpressaoAritmetica.ProfundidadeMaxima);
            string profundidadeExcessiva = "(" + profundidadePermitida + ")";
            string tamanhoExcessivo = new string(' ', AvaliadorExpressaoAritmetica.TamanhoMaximo) + "1";

            Assert.Equal(0, avaliador.Avaliar(profundidadePermitida, variaveis).CompareTo(ExactDecimal.One));
            Assert.Throws<FormatException>(() => avaliador.Avaliar(profundidadeExcessiva, variaveis));
            Assert.Throws<FormatException>(() => avaliador.Avaliar(tamanhoExcessivo, variaveis));
        }
    }
}
