using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Data;
using Coyote.CalculadoraRTC.RegimeRegular.Enums;
using Coyote.CalculadoraRTC.RegimeRegular.Models.Input;
using Coyote.CalculadoraRTC.RegimeRegular.Models.Output;
using Coyote.CalculadoraRTC.RegimeRegular.Services;

namespace Coyote.CalculadoraRTC.RegimeRegular.Tests
{
    public sealed class SuspensaoECompraGovernamentalTests
    {
        private readonly CalculoCbsIbsService service = new CalculoCbsIbsService();

        [Fact]
        public void SuspensaoPreservaTributacaoRegularComReducao()
        {
            var item = CriarItem(true);
            var tratamento = CriarTratamento();
            tratamento.PossuiReducao = true;
            tratamento.ExpressaoAliquotaEfetiva = "aliquota*(1-percentualReducao)";

            ResultadoTributo resultado = service.Calcular(
                Tributo.Cbs,
                item,
                tratamento,
                new ClassificacaoTributaria { Reducao = true },
                new SituacaoTributaria { IbsCbs = true },
                ExactDecimal.Parse("8.4"),
                ExactDecimal.Parse("50"),
                null!,
                null!);

            Assert.Equal(0m, resultado.Aliquota);
            Assert.Equal(0m, resultado.Valor);
            Assert.Null(resultado.AliquotaEfetiva);
            Assert.Null(resultado.PercentualReducao);
            Assert.Equal("000", resultado.TributacaoRegular.Cst);
            Assert.Equal(200m, resultado.TributacaoRegular.BaseCalculo);
            Assert.Equal(4.2m, resultado.TributacaoRegular.AliquotaEfetiva);
            Assert.Equal(8.4m, resultado.TributacaoRegular.Valor);
        }

        [Theory]
        [InlineData(TipoEnteGovernamental.Uniao, "6.525", "0", "0")]
        [InlineData(TipoEnteGovernamental.Estado, "3.78", "2.745", "0")]
        [InlineData(TipoEnteGovernamental.DistritoFederal, "3.78", "2.745", "0")]
        [InlineData(TipoEnteGovernamental.Municipio, "3.78", "0", "2.745")]
        [InlineData(TipoEnteGovernamental.ConsorcioPublico, "3.78", "0", "2.745")]
        [InlineData(TipoEnteGovernamental.ComiteGestorIbs, "3.78", "0", "2.745")]
        public void RedistribuiApos2027ComEquivalenciaDosEntes(
            TipoEnteGovernamental ente,
            string cbsEsperada,
            string estadualEsperada,
            string municipalEsperada)
        {
            ResultadoTributo[] resultados = CriarTributos(ente, false, false);
            service.AplicarCompraGovernamental(
                resultados[0], resultados[1], resultados[2], ente, new DateTime(2027, 1, 1), ExactDecimal.Parse("40"));

            Assert.Equal(Numero(cbsEsperada), resultados[0].AliquotaEfetiva);
            Assert.Equal(Numero(estadualEsperada), resultados[1].AliquotaEfetiva);
            Assert.Equal(Numero(municipalEsperada), resultados[2].AliquotaEfetiva);
            Assert.Equal(6.525m, resultados[0].AliquotaEfetiva + resultados[1].AliquotaEfetiva + resultados[2].AliquotaEfetiva);
            Assert.Equal(Math.Round(200m * Numero(cbsEsperada) / 100m, 2, MidpointRounding.ToEven), resultados[0].Valor);
            Assert.Equal(6.3m, resultados[0].CompraGovernamental.Aliquota);
            Assert.Equal(0.075m, resultados[1].CompraGovernamental.Aliquota);
            Assert.Equal(0.15m, resultados[2].CompraGovernamental.Aliquota);
        }

        [Fact]
        public void AntesDe2027PreservaValoresDeCadaTributo()
        {
            ResultadoTributo[] resultados = CriarTributos(TipoEnteGovernamental.Estado, false, false);
            service.AplicarCompraGovernamental(
                resultados[0], resultados[1], resultados[2], TipoEnteGovernamental.Estado,
                new DateTime(2026, 12, 31), ExactDecimal.Parse("40"));

            Assert.Equal(6.3m, resultados[0].AliquotaEfetiva);
            Assert.Equal(0.075m, resultados[1].AliquotaEfetiva);
            Assert.Equal(0.15m, resultados[2].AliquotaEfetiva);
            Assert.Equal(12.6m, resultados[0].Valor);
            Assert.Equal(0.15m, resultados[1].Valor);
            Assert.Equal(0.3m, resultados[2].Valor);
        }

        [Fact]
        public void ArredondaCedenteEFechaRecebedorPelaDiferenca()
        {
            ResultadoTributo[] resultados = CriarTributos(TipoEnteGovernamental.Estado, false, false);
            service.AplicarCompraGovernamental(
                resultados[0], resultados[1], resultados[2], TipoEnteGovernamental.Estado,
                new DateTime(2027, 1, 1), ExactDecimal.Parse("33.3333"));

            Assert.Equal(4.2000m, resultados[0].AliquotaEfetiva);
            Assert.Equal(2.325m, resultados[1].AliquotaEfetiva);
            Assert.Equal(6.525m, resultados[0].AliquotaEfetiva + resultados[1].AliquotaEfetiva);
        }

        [Fact]
        public void RecalculaDiferimentoUsandoValorExatoRedistribuido()
        {
            var tratamento = CriarTratamento();
            tratamento.ExpressaoPercentualDiferimento = "0.5";
            tratamento.ExpressaoValorDiferimento = "tributoCalculado*percentualDiferimento";
            ResultadoTributo[] resultados =
            {
                Calcular(Tributo.Cbs, CriarItem(false, 1m), tratamento, "101.4", TipoEnteGovernamental.Uniao, "0"),
                Calcular(Tributo.IbsEstadual, CriarItem(false, 1m), tratamento, "0", TipoEnteGovernamental.Uniao, "0"),
                Calcular(Tributo.IbsMunicipal, CriarItem(false, 1m), tratamento, "0", TipoEnteGovernamental.Uniao, "0")
            };

            service.AplicarCompraGovernamental(
                resultados[0], resultados[1], resultados[2], TipoEnteGovernamental.Uniao,
                new DateTime(2027, 1, 1), ExactDecimal.Parse("40"));

            Assert.Equal(0.51m, resultados[0].ValorDiferimento);
            Assert.Equal(0.50m, resultados[0].Valor);
        }

        [Fact]
        public void SuspensaoComCompraZeraPrincipalEDetalheERedistribuiRegular()
        {
            ResultadoTributo[] resultados = CriarTributos(TipoEnteGovernamental.Estado, true, false);
            service.AplicarCompraGovernamental(
                resultados[0], resultados[1], resultados[2], TipoEnteGovernamental.Estado,
                new DateTime(2027, 1, 1), ExactDecimal.Parse("40"));

            foreach (ResultadoTributo resultado in resultados)
            {
                Assert.Equal(0m, resultado.Aliquota);
                Assert.Equal(0m, resultado.AliquotaEfetiva);
                Assert.Equal(0m, resultado.Valor);
                Assert.Equal(0m, resultado.CompraGovernamental.Aliquota);
                Assert.Equal(0m, resultado.CompraGovernamental.Valor);
            }

            Assert.Equal(3.78m, resultados[0].TributacaoRegular.AliquotaEfetiva);
            Assert.Equal(7.56m, resultados[0].TributacaoRegular.Valor);
            Assert.Equal(2.745m, resultados[1].TributacaoRegular.AliquotaEfetiva);
            Assert.Equal(5.49m, resultados[1].TributacaoRegular.Valor);
            Assert.Equal(0m, resultados[2].TributacaoRegular.Valor);
        }

        private ResultadoTributo[] CriarTributos(TipoEnteGovernamental ente, bool suspenso, bool diferido)
        {
            TratamentoTributario tratamento = CriarTratamento();

            if (diferido)
            {
                tratamento.ExpressaoPercentualDiferimento = "0.5";
                tratamento.ExpressaoValorDiferimento = "tributoCalculado*percentualDiferimento";
            }

            return new[]
            {
                Calcular(Tributo.Cbs, CriarItem(suspenso), tratamento, "8.4", ente, "25"),
                Calcular(Tributo.IbsEstadual, CriarItem(suspenso), tratamento, "0.1", ente, "25"),
                Calcular(Tributo.IbsMunicipal, CriarItem(suspenso), tratamento, "0.2", ente, "25")
            };
        }

        private ResultadoTributo Calcular(
            Tributo tributo,
            ItemOperacao item,
            TratamentoTributario tratamento,
            string aliquota,
            TipoEnteGovernamental ente,
            string redutor)
        {
            return service.Calcular(
                tributo,
                item,
                tratamento,
                new ClassificacaoTributaria(),
                new SituacaoTributaria { IbsCbs = true },
                ExactDecimal.Parse(aliquota),
                null!,
                ExactDecimal.Parse(redutor),
                null!,
                ente);
        }

        private static TratamentoTributario CriarTratamento()
        {
            return new TratamentoTributario
            {
                ExpressaoAliquota = "aliquota",
                ExpressaoAliquotaEfetiva = "aliquota*(1-pRedutorCompraGov/100)",
                ExpressaoBaseCalculo = "baseCalculoInformada",
                ExpressaoTributoCalculado = "baseCalculo*aliquotaEfetiva",
                ExpressaoTributoDevido = "tributoCalculado"
            };
        }

        private static ItemOperacao CriarItem(bool suspenso, decimal baseCalculo = 200m)
        {
            return new ItemOperacao
            {
                BaseCalculo = baseCalculo,
                TributacaoRegular = suspenso
                    ? new TributacaoRegularInput { Cst = "000", ClassificacaoTributaria = "000001" }
                    : null!
            };
        }

        private static decimal Numero(string valor)
        {
            return decimal.Parse(valor, System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
