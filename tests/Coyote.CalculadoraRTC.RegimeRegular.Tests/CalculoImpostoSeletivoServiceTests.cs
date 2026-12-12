using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Data;
using Coyote.CalculadoraRTC.RegimeRegular.Models.Input;
using Coyote.CalculadoraRTC.RegimeRegular.Models.Output;
using Coyote.CalculadoraRTC.RegimeRegular.Services;

namespace Coyote.CalculadoraRTC.RegimeRegular.Tests
{
    public sealed class CalculoImpostoSeletivoServiceTests
    {
        private readonly CalculoImpostoSeletivoService service = new CalculoImpostoSeletivoService();

        [Fact]
        public void CalculaAdValoremComoNoTesteOficial()
        {
            ResultadoImpostoSeletivo resultado = service.Calcular(
                CriarImposto(200m, null),
                CriarTratamento(),
                ExactDecimal.Parse("5.27"),
                null!);

            Assert.Equal(200m, resultado.BaseCalculo);
            Assert.Equal(5.27m, resultado.AliquotaAdValorem);
            Assert.Null(resultado.AliquotaAdRem);
            Assert.Equal(10.54m, resultado.Valor);
            Assert.Equal("000", resultado.Cst);
            Assert.Equal("000001", resultado.ClassificacaoTributaria);
        }

        [Fact]
        public void CalculaAdRemComQuantidadeEUnidade()
        {
            ResultadoImpostoSeletivo resultado = service.Calcular(
                CriarImposto(null, 3m),
                CriarTratamento(),
                null!,
                ExactDecimal.Parse("2.125"));

            Assert.Equal(0m, resultado.BaseCalculo);
            Assert.Null(resultado.AliquotaAdValorem);
            Assert.Equal(2.125m, resultado.AliquotaAdRem);
            Assert.Equal(3m, resultado.Quantidade);
            Assert.Equal("kg", resultado.Unidade);
            Assert.Equal(6.38m, resultado.Valor);
        }

        [Fact]
        public void CalculaAliquotasCombinadasComoNoTesteOficial()
        {
            ResultadoImpostoSeletivo resultado = service.Calcular(
                CriarImposto(200m, 1m),
                CriarTratamento(),
                ExactDecimal.Parse("13"),
                ExactDecimal.Parse("21.30"));

            Assert.Equal(13m, resultado.AliquotaAdValorem);
            Assert.Equal(21.30m, resultado.AliquotaAdRem);
            Assert.Equal(47.30m, resultado.Valor);
        }

        [Fact]
        public void AplicaExpressaoOficialSemIncidencia()
        {
            TratamentoTributario tratamento = CriarTratamento();
            tratamento.ExpressaoTributoCalculado = "0";

            ResultadoImpostoSeletivo resultado = service.Calcular(
                CriarImposto(200m, 1m),
                tratamento,
                ExactDecimal.Parse("13"),
                ExactDecimal.Parse("21.30"));

            Assert.Equal(0m, resultado.Valor);
        }

        [Fact]
        public void ArredondaEtapasComHalfEvenEUsaTributoCalculadoArredondado()
        {
            TratamentoTributario tratamento = CriarTratamento();
            tratamento.ExpressaoTributoCalculado = "baseCalculo*aliquotaAdValorem+0.005";
            tratamento.ExpressaoTributoDevido = "tributoCalculado*2";

            ResultadoImpostoSeletivo resultado = service.Calcular(
                CriarImposto(1.005m, null),
                tratamento,
                ExactDecimal.Parse("50.00005"),
                ExactDecimal.Parse("1.23445"));

            Assert.Equal(1.00m, resultado.BaseCalculo);
            Assert.Equal(50m, resultado.AliquotaAdValorem);
            Assert.Equal(1.2344m, resultado.AliquotaAdRem);
            Assert.Equal(1.00m, resultado.Valor);
        }

        [Fact]
        public void DistingueAliquotasAusentesDeZeroEPermiteTributoDevidoAusente()
        {
            TratamentoTributario tratamento = CriarTratamento();
            tratamento.ExpressaoTributoDevido = "  ";

            ResultadoImpostoSeletivo resultado = service.Calcular(
                CriarImposto(null, null),
                tratamento,
                null!,
                ExactDecimal.Zero);

            Assert.Null(resultado.AliquotaAdValorem);
            Assert.Equal(0m, resultado.AliquotaAdRem);
            Assert.Null(resultado.Valor);
        }

        [Fact]
        public void RejeitaFormulasObrigatoriasAusentesEExpressoesInvalidas()
        {
            TratamentoTributario tratamento = CriarTratamento();
            tratamento.ExpressaoBaseCalculo = null!;
            Assert.Throws<ArgumentException>(
                () => service.Calcular(CriarImposto(1m, 1m), tratamento, null!, null!));

            tratamento.ExpressaoBaseCalculo = "baseCalculoInformada";
            tratamento.ExpressaoTributoCalculado = " ";
            Assert.Throws<ArgumentException>(
                () => service.Calcular(CriarImposto(1m, 1m), tratamento, null!, null!));

            tratamento.ExpressaoTributoCalculado = "1+";
            Assert.Throws<FormatException>(
                () => service.Calcular(CriarImposto(1m, 1m), tratamento, null!, null!));

            tratamento.ExpressaoTributoCalculado = "1";
            tratamento.ExpressaoTributoDevido = "desconhecida";
            Assert.Throws<ArgumentException>(
                () => service.Calcular(CriarImposto(1m, 1m), tratamento, null!, null!));
        }

        [Fact]
        public void MantemVariaveisNaoInformadasComoZeroNasFormulas()
        {
            TratamentoTributario tratamento = CriarTratamento();
            tratamento.ExpressaoBaseCalculo =
                "baseCalculoInformada-impostoSeletivoInformado+impostoSeletivoCalculado";
            tratamento.ExpressaoTributoCalculado =
                "aliquota+aliquotaEfetiva+percentualReducao+aliquotaPadraoOuReferencia"
                + "+aliquotaReferencia+ajuste+redutor";

            ResultadoImpostoSeletivo resultado = service.Calcular(
                CriarImposto(25m, null),
                tratamento,
                null!,
                null!);

            Assert.Equal(25m, resultado.BaseCalculo);
            Assert.Equal(0m, resultado.Valor);
        }

        private static ImpostoSeletivoInput CriarImposto(decimal? baseCalculo, decimal? quantidade)
        {
            return new ImpostoSeletivoInput
            {
                Cst = "000",
                ClassificacaoTributaria = "000001",
                BaseCalculo = baseCalculo,
                Quantidade = quantidade,
                Unidade = "kg"
            };
        }

        private static TratamentoTributario CriarTratamento()
        {
            return new TratamentoTributario
            {
                ExpressaoBaseCalculo = "baseCalculoInformada",
                ExpressaoTributoCalculado = "baseCalculo*aliquotaAdValorem+quantidade*aliquotaAdRem",
                ExpressaoTributoDevido = "tributoCalculado"
            };
        }
    }
}
