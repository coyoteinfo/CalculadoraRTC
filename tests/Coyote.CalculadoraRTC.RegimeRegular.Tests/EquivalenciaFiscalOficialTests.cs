using System.Globalization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Data;
using Coyote.CalculadoraRTC.RegimeRegular.Enums;
using Coyote.CalculadoraRTC.RegimeRegular.Models.Input;
using Coyote.CalculadoraRTC.RegimeRegular.Models.Output;
using Coyote.CalculadoraRTC.RegimeRegular.Services;

namespace Coyote.CalculadoraRTC.RegimeRegular.Tests
{
    // Expectativas copiadas dos testes Java do commit 0d4b073; nenhuma é gerada pelo motor C#.
    public sealed class EquivalenciaFiscalOficialTests
    {
        [Theory]
        [InlineData("000001_1 CBS", "200", "0.90", "0", "1.80", "0.90")]
        [InlineData("000001_1 IBS UF", "200", "0.10", "0", "0.20", "0.10")]
        [InlineData("000001_1 IBS municipal", "200", "0", "0", "0", "0")]
        [InlineData("200032_1 CBS", "200", "0.90", "60", "0.72", "0.36")]
        [InlineData("200032_1 IBS UF", "200", "0.10", "60", "0.08", "0.04")]
        [InlineData("200032_2 CBS", "247.30", "8.40", "60", "8.31", "3.36")]
        [InlineData("200032_2 IBS", "247.30", "0.05", "60", "0.05", "0.02")]
        [InlineData("200002_1 CBS", "200", "0.90", "100", "0", "0")]
        public void IntegralEReducao(string cenario, string baseCalculo, string aliquota, string reducao, string valor, string efetiva)
        {
            Assert.False(string.IsNullOrEmpty(cenario));
            var tratamento = TratamentoPadrao();
            tratamento.PossuiReducao = true;
            tratamento.ExpressaoAliquotaEfetiva = "aliquota*(1-percentualReducao)";
            var resultado = new CalculoCbsIbsService().Calcular(
                Tributo.Cbs,
                new ItemOperacao { BaseCalculo = Numero(baseCalculo) },
                tratamento,
                new ClassificacaoTributaria { Reducao = true },
                new SituacaoTributaria { IbsCbs = true },
                Exato(aliquota),
                Exato(reducao),
                null!,
                null!);

            Assert.Equal(Numero(valor), resultado.Valor);
            Assert.Equal(Numero(efetiva), resultado.AliquotaEfetiva);
            Assert.Equal(Numero(reducao), resultado.PercentualReducao);
        }

        [Theory]
        [InlineData("1000.00", "1", "0.50", "5.00", "5.00")]
        [InlineData("1234.57", "8.8123", "1.00", "108.79", "0.00")]
        [InlineData("2.90", "1", "0.50", "0.01", "0.02")]
        public void DiferimentoComValoresDoTesteJava(
            string baseCalculo, string aliquota, string fracao, string diferido, string devido)
        {
            var tratamento = TratamentoPadrao();
            tratamento.ExpressaoPercentualDiferimento = fracao;
            tratamento.ExpressaoValorDiferimento = "tributoCalculado*" + fracao;
            var resultado = new CalculoCbsIbsService().Calcular(
                Tributo.Cbs,
                new ItemOperacao { BaseCalculo = Numero(baseCalculo) },
                tratamento,
                new ClassificacaoTributaria(),
                new SituacaoTributaria { IbsCbs = true },
                Exato(aliquota),
                null!,
                null!,
                null!);

            Assert.Equal(Numero(diferido), resultado.ValorDiferimento);
            Assert.Equal(Numero(devido), resultado.Valor);
        }

        [Theory]
        [InlineData("5.27", null, null, "10.54")]
        [InlineData("13", "21.30", "1", "47.30")]
        [InlineData("14", "21.30", "1", "49.30")]
        public void ImpostoSeletivoComExpectativasJava(string adValorem, string? adRem, string? quantidade, string valor)
        {
            var tratamento = new TratamentoTributario
            {
                ExpressaoBaseCalculo = "baseCalculoInformada",
                ExpressaoTributoCalculado = "baseCalculo*aliquotaAdValorem+quantidade*aliquotaAdRem",
                ExpressaoTributoDevido = "tributoCalculado"
            };
            var resultado = new CalculoImpostoSeletivoService().Calcular(
                new ImpostoSeletivoInput { BaseCalculo = 200m, Quantidade = quantidade == null ? null : Numero(quantidade) },
                tratamento,
                Exato(adValorem),
                adRem == null ? null! : Exato(adRem));

            Assert.Equal(Numero(valor), resultado.Valor);
            Assert.Equal(200m, resultado.BaseCalculo);
            Assert.Equal(adRem == null ? null : Numero(adRem), resultado.AliquotaAdRem);
        }

        [Theory]
        [InlineData("20", "10", "5", "10", TipoEnteGovernamental.Estado, "18", "17", "0", "180", "170", "0")]
        [InlineData("20", "10", "5", "10", TipoEnteGovernamental.Municipio, "18", "0", "17", "180", "0", "170")]
        [InlineData("1.2345", "0", "0", "10", TipoEnteGovernamental.Estado, "1.1110", "0.1235", "0", "11.11", "1.24", "0")]
        public void CompraGovernamentalComExpectativasJava(
            string cbs, string estadual, string municipal, string transferencia, TipoEnteGovernamental ente,
            string aliquotaCbs, string aliquotaEstadual, string aliquotaMunicipal,
            string valorCbs, string valorEstadual, string valorMunicipal)
        {
            var service = new CalculoCbsIbsService();
            ResultadoTributo cbsCalculada = CalcularCompra(service, Tributo.Cbs, cbs, ente);
            ResultadoTributo ufCalculado = CalcularCompra(service, Tributo.IbsEstadual, estadual, ente);
            ResultadoTributo munCalculado = CalcularCompra(service, Tributo.IbsMunicipal, municipal, ente);
            service.AplicarCompraGovernamental(
                cbsCalculada, ufCalculado, munCalculado, ente, new DateTime(2029, 1, 1), Exato(transferencia));

            Assert.Equal(Numero(aliquotaCbs), cbsCalculada.AliquotaEfetiva);
            Assert.Equal(Numero(aliquotaEstadual), ufCalculado.AliquotaEfetiva);
            Assert.Equal(Numero(aliquotaMunicipal), munCalculado.AliquotaEfetiva);
            Assert.Equal(Numero(valorCbs), cbsCalculada.Valor);
            Assert.Equal(Numero(valorEstadual), ufCalculado.Valor);
            Assert.Equal(Numero(valorMunicipal), munCalculado.Valor);
        }

        [Theory]
        [InlineData(55, "850")]
        [InlineData(65, "830")]
        public void BasesDosTestesJava(int documento, string valor)
        {
            var componentes = new ComponentesBaseCalculo
            {
                VProd = 1000m,
                VFrete = 50m,
                VSeg = documento == 55 ? 20m : null,
                VDesc = 40m,
                VICMS = 180m,
                VII = documento == 65 ? 150m : null,
                VICMSUFDest = documento == 65 ? 20m : null
            };
            var item = new ItemOperacao { Ncm = "24021000", ComponentesBaseCalculo = componentes };
            new BaseCalculoService().Calcular(item, documento, 2026, new List<string>());

            Assert.Equal(Numero(valor), item.BaseCalculo);
        }

        [Theory]
        [InlineData("0.90", "1.80")]
        [InlineData("0.10", "0.20")]
        [InlineData("0.00", "0.00")]
        public void SuspensaoPreservaValoresDoTesteOficial(string aliquota, string valorRegular)
        {
            var item = new ItemOperacao
            {
                BaseCalculo = 200m,
                TributacaoRegular = new TributacaoRegularInput { Cst = "000", ClassificacaoTributaria = "000001" }
            };
            var resultado = new CalculoCbsIbsService().Calcular(
                Tributo.Cbs,
                item,
                TratamentoPadrao(),
                new ClassificacaoTributaria(),
                new SituacaoTributaria { IbsCbs = true },
                Exato(aliquota),
                null!,
                null!,
                null!);

            Assert.Equal(0m, resultado.Aliquota);
            Assert.Equal(0m, resultado.Valor);
            Assert.Equal(Numero(aliquota), resultado.TributacaoRegular.AliquotaEfetiva);
            Assert.Equal(Numero(valorRegular), resultado.TributacaoRegular.Valor);
        }

        [Fact]
        public void BaseComIsEComponentesRegistraDivergenciaDoFluxoJava()
        {
            var item = new ItemOperacao
            {
                ComponentesBaseCalculo = new ComponentesBaseCalculo { VProd = 200m, VIS = 15m },
                ImpostoSeletivo = new ImpostoSeletivoInput { ImpostoInformado = 10m }
            };
            var avisos = new List<string>();
            new BaseCalculoService().Calcular(item, 55, 2027, avisos);

            // O Java preenche apenas base IS e retorna; a integração C# preenche também a base usada para CBS/IBS.
            Assert.Equal(200m, item.ImpostoSeletivo.BaseCalculo);
            Assert.Equal(210m, item.BaseCalculo);
            Assert.Contains(avisos, aviso => aviso.Contains("Java"));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("0")]
        public void AliquotaAdRemAusenteNaoEhConfundidaComZero(string? adRem)
        {
            var tratamento = new TratamentoTributario
            {
                ExpressaoBaseCalculo = "baseCalculoInformada",
                ExpressaoTributoCalculado = "baseCalculo*aliquotaAdValorem+quantidade*aliquotaAdRem",
                ExpressaoTributoDevido = "tributoCalculado"
            };
            var resultado = new CalculoImpostoSeletivoService().Calcular(
                new ImpostoSeletivoInput { BaseCalculo = 200m },
                tratamento,
                Exato("5.27"),
                adRem == null ? null! : Exato(adRem));

            Assert.Equal(10.54m, resultado.Valor);
            Assert.Equal(adRem == null ? null : 0m, resultado.AliquotaAdRem);
        }

        [Fact]
        public void MonofasiaEsperadaEmTesteJavaDesabilitadoDivergeDosParametrosAtuais()
        {
            var tratamento = new TratamentoTributario
            {
                PossuiMonofasia = true,
                ExpressaoAliquota = "aliquotaAdRemPrincipal",
                ExpressaoBaseCalculo = "quantidade",
                ExpressaoTributoCalculado = "quantidade*aliquotaAdRemPrincipal"
            };
            var classificacao = new ClassificacaoTributaria
            {
                TipoAliquota = "Uniforme setorial",
                MonofasiaPadrao = true
            };
            var situacao = new SituacaoTributaria { Monofasia = true };
            var service = new CalculoMonofasiaService();
            var item = new ItemOperacao { Quantidade = 10m };
            var cbs = service.Calcular(Tributo.Cbs, item, tratamento, classificacao, situacao);
            var ibs = service.Calcular(Tributo.IbsEstadual, item, tratamento, classificacao, situacao);
            var resultado = service.Consolidar(cbs, ibs, null!);

            Assert.Equal(0.7925m, resultado.Padrao.AliquotaCbs);
            Assert.Equal(7.92m, resultado.TotalCbs);
            Assert.NotEqual(14.70m, resultado.TotalCbs);
        }

        private static ResultadoTributo CalcularCompra(
            CalculoCbsIbsService service, Tributo tributo, string aliquota, TipoEnteGovernamental ente)
        {
            return service.Calcular(
                tributo,
                new ItemOperacao { BaseCalculo = 1000m },
                TratamentoPadrao(),
                new ClassificacaoTributaria(),
                new SituacaoTributaria { IbsCbs = true },
                Exato(aliquota),
                null!,
                null!,
                null!,
                ente);
        }

        private static TratamentoTributario TratamentoPadrao()
        {
            return new TratamentoTributario
            {
                ExpressaoAliquota = "aliquota",
                ExpressaoAliquotaEfetiva = "aliquota",
                ExpressaoBaseCalculo = "baseCalculoInformada-impostoSeletivoInformado+impostoSeletivoCalculado",
                ExpressaoTributoCalculado = "baseCalculo*aliquotaEfetiva",
                ExpressaoTributoDevido = "tributoCalculado"
            };
        }

        private static decimal Numero(string valor)
        {
            return decimal.Parse(valor, CultureInfo.InvariantCulture);
        }

        private static ExactDecimal Exato(string valor)
        {
            return ExactDecimal.Parse(valor);
        }
    }
}
