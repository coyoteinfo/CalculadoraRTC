using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Data;
using Coyote.CalculadoraRTC.RegimeRegular.Enums;
using Coyote.CalculadoraRTC.RegimeRegular.Models.Input;
using Coyote.CalculadoraRTC.RegimeRegular.Models.Output;
using Coyote.CalculadoraRTC.RegimeRegular.Services;

namespace Coyote.CalculadoraRTC.RegimeRegular.Tests
{
    public sealed class CalculoCbsIbsServiceTests
    {
        private readonly CalculoCbsIbsService service = new CalculoCbsIbsService();

        [Theory]
        [InlineData(Tributo.Cbs, "0.90", "1.80")]
        [InlineData(Tributo.IbsEstadual, "0.10", "0.20")]
        [InlineData(Tributo.IbsMunicipal, "0", "0")]
        public void CalculaOsTresTributos(Tributo tributo, string aliquota, string esperado)
        {
            ResultadoTributo resultado = Calcular(tributo, CriarItem(200m), CriarTratamento(), aliquota);

            Assert.Equal(DecimalInvariante(esperado), resultado.Valor);
            Assert.Equal(200m, resultado.BaseCalculo);
            Assert.Equal(decimal.Parse(aliquota, System.Globalization.CultureInfo.InvariantCulture), resultado.Aliquota);
            Assert.Null(resultado.PercentualReducao);
            Assert.Null(resultado.AliquotaEfetiva);
            Assert.Null(resultado.ValorDiferimento);
        }

        [Fact]
        public void ConsideraImpostoSeletivoCalculadoNaBase()
        {
            ResultadoTributo resultado = Calcular(
                Tributo.Cbs,
                CriarItem(200m),
                CriarTratamento(),
                "8.40",
                impostoSeletivo: "47.30");

            Assert.Equal(247.30m, resultado.BaseCalculo);
            Assert.Equal(20.77m, resultado.Valor);
        }

        [Theory]
        [InlineData("60", "3.36", "6.72")]
        [InlineData("100", "0", "0")]
        public void AplicaReducaoParcialOuIntegral(string percentual, string efetiva, string valor)
        {
            TratamentoTributario tratamento = CriarTratamento();
            tratamento.PossuiReducao = true;
            tratamento.ExpressaoAliquotaEfetiva = "aliquota*(1-percentualReducao)";
            var classificacao = new ClassificacaoTributaria { Reducao = true };

            ResultadoTributo resultado = Calcular(
                Tributo.Cbs,
                CriarItem(200m),
                tratamento,
                "8.4",
                classificacao: classificacao,
                reducao: percentual);

            Assert.Equal(decimal.Parse(percentual), resultado.PercentualReducao);
            Assert.Equal(DecimalInvariante(efetiva), resultado.AliquotaEfetiva);
            Assert.Equal(DecimalInvariante(valor), resultado.Valor);
        }

        [Theory]
        [InlineData("0.5", "50", "0.90", "0.90")]
        [InlineData("1", "100", "1.80", "0")]
        public void AplicaDiferimentoParcialOuIntegral(
            string percentual,
            string percentualEsperado,
            string diferimento,
            string devido)
        {
            TratamentoTributario tratamento = CriarTratamento();
            tratamento.ExpressaoPercentualDiferimento = percentual;
            tratamento.ExpressaoValorDiferimento = "tributoCalculado*percentualDiferimento";

            ResultadoTributo resultado = Calcular(Tributo.Cbs, CriarItem(200m), tratamento, "0.9");

            Assert.Equal(DecimalInvariante(percentualEsperado), resultado.PercentualDiferimento);
            Assert.Equal(DecimalInvariante(diferimento), resultado.ValorDiferimento);
            Assert.Equal(DecimalInvariante(devido), resultado.Valor);
        }

        [Fact]
        public void DiferimentoUsaTributoExatoEArredondaUmaVez()
        {
            TratamentoTributario tratamento = CriarTratamento();
            tratamento.ExpressaoPercentualDiferimento = "0.5";
            tratamento.ExpressaoValorDiferimento = "tributoCalculado*percentualDiferimento";

            ResultadoTributo resultado = Calcular(Tributo.Cbs, CriarItem(1m), tratamento, "101.4");

            // 1.014 * 50% = 0.507 => 0.51; 1.01 * 50% seria 0.50.
            Assert.Equal(0.51m, resultado.ValorDiferimento);
            Assert.Equal(0.50m, resultado.Valor);
        }

        [Fact]
        public void AliquotaNominalPrevaleceSobreExpressaoFixa()
        {
            ItemOperacao item = CriarItem(200m);
            item.AliquotasNominais = new AliquotasNominais { Cbs = 0.9m };
            TratamentoTributario tratamento = CriarTratamento();
            tratamento.ExpressaoAliquota = "2.08/100";

            ResultadoTributo resultado = Calcular(Tributo.Cbs, item, tratamento, "5");

            Assert.Equal(0.9m, resultado.Aliquota);
            Assert.Equal(1.8m, resultado.Valor);
            tratamento.ExpressaoAliquota = "aliquota*0.5";
            resultado = Calcular(Tributo.Cbs, item, tratamento, "5");
            Assert.Equal(0.45m, resultado.Aliquota);
            Assert.Equal(0.90m, resultado.Valor);
        }

        [Fact]
        public void PublicaAliquotasEBaseComHalfEven()
        {
            ResultadoTributo resultado = Calcular(Tributo.Cbs, CriarItem(1.005m), CriarTratamento(), "1.00505");

            Assert.Equal(1.00m, resultado.BaseCalculo);
            Assert.Equal(1.0050m, resultado.Aliquota);
            Assert.Equal(0.01m, resultado.Valor);
        }

        [Fact]
        public void LimitaBaseNegativaEAplicaImpostoInformado()
        {
            ItemOperacao item = CriarItem(10m);
            item.ImpostoSeletivo = new ImpostoSeletivoInput { ImpostoInformado = 20m };

            ResultadoTributo resultado = Calcular(Tributo.Cbs, item, CriarTratamento(), "8.4");

            Assert.Equal(0m, resultado.BaseCalculo);
            Assert.Equal(0m, resultado.Valor);
        }

        [Fact]
        public void PreservaAusenciaDosGrupos()
        {
            var situacao = new SituacaoTributaria { IbsCbs = false };
            Assert.Null(Calcular(Tributo.Cbs, CriarItem(200m), CriarTratamento(), "1", situacao: situacao));

            TratamentoTributario tratamento = CriarTratamento();
            tratamento.PossuiReducao = true;
            tratamento.ExpressaoAliquotaEfetiva = "aliquota*(1-percentualReducao)";
            var classificacao = new ClassificacaoTributaria { Reducao = false };
            ResultadoTributo resultado = Calcular(
                Tributo.Cbs,
                CriarItem(200m),
                tratamento,
                "1",
                classificacao: classificacao,
                reducao: "50");

            Assert.Null(resultado.PercentualReducao);
            Assert.Null(resultado.AliquotaEfetiva);
            Assert.Equal(1m, resultado.Valor);
        }

        [Fact]
        public void AplicaRedutorGovernamentalNaExpressaoDaAliquotaEfetiva()
        {
            TratamentoTributario tratamento = CriarTratamento();
            tratamento.ExpressaoAliquotaEfetiva = "aliquota*(1-pRedutorCompraGov/100)";

            ResultadoTributo resultado = Calcular(
                Tributo.Cbs,
                CriarItem(200m),
                tratamento,
                "10",
                redutor: "25");

            Assert.Equal(15m, resultado.Valor);
        }

        [Fact]
        public void RejeitaTratamentosNaoSuportadosEFormulasInvalidas()
        {
            TratamentoTributario tratamento = CriarTratamento();
            tratamento.PossuiMonofasia = true;
            Assert.Throws<NotSupportedException>(
                () => Calcular(Tributo.Cbs, CriarItem(1m), tratamento, "1"));
            tratamento.PossuiMonofasia = false;
            tratamento.PossuiAjuste = true;
            Assert.Throws<NotSupportedException>(
                () => Calcular(Tributo.Cbs, CriarItem(1m), tratamento, "1"));
            tratamento.PossuiAjuste = false;
            tratamento.ExigeDesoneracao = true;
            Assert.Throws<NotSupportedException>(
                () => Calcular(Tributo.Cbs, CriarItem(1m), tratamento, "1"));
            tratamento.ExigeDesoneracao = false;
            tratamento.ExpressaoTributoCalculado = "1+";
            Assert.Throws<FormatException>(
                () => Calcular(Tributo.Cbs, CriarItem(1m), tratamento, "1"));
            tratamento.ExpressaoTributoCalculado = null!;
            Assert.Throws<ArgumentException>(
                () => Calcular(Tributo.Cbs, CriarItem(1m), tratamento, "1"));
        }

        private ResultadoTributo Calcular(
            Tributo tributo,
            ItemOperacao item,
            TratamentoTributario tratamento,
            string aliquota,
            ClassificacaoTributaria? classificacao = null,
            SituacaoTributaria? situacao = null,
            string? reducao = null,
            string? redutor = null,
            string? impostoSeletivo = null)
        {
            return service.Calcular(
                tributo,
                item,
                tratamento,
                classificacao ?? new ClassificacaoTributaria(),
                situacao ?? new SituacaoTributaria { IbsCbs = true },
                ExactDecimal.Parse(aliquota),
                reducao == null ? null! : ExactDecimal.Parse(reducao),
                redutor == null ? null! : ExactDecimal.Parse(redutor),
                impostoSeletivo == null ? null! : ExactDecimal.Parse(impostoSeletivo));
        }

        private static decimal DecimalInvariante(string valor)
        {
            return decimal.Parse(valor, System.Globalization.CultureInfo.InvariantCulture);
        }

        private static ItemOperacao CriarItem(decimal baseCalculo)
        {
            return new ItemOperacao { BaseCalculo = baseCalculo };
        }

        private static TratamentoTributario CriarTratamento()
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
    }
}
