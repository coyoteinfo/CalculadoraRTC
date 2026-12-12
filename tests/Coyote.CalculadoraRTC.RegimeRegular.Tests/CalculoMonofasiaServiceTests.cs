using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Data;
using Coyote.CalculadoraRTC.RegimeRegular.Enums;
using Coyote.CalculadoraRTC.RegimeRegular.Models.Input;
using Coyote.CalculadoraRTC.RegimeRegular.Services;

namespace Coyote.CalculadoraRTC.RegimeRegular.Tests
{
    public sealed class CalculoMonofasiaServiceTests
    {
        private readonly CalculoMonofasiaService service = new CalculoMonofasiaService();

        [Fact]
        public void CalculaCst620001ComExpressoesOficiaisEQuantidadeSemArredondamento()
        {
            var tratamento = Tratamento();
            tratamento.ExpressaoAliquotaEfetiva = "";
            tratamento.ExpressaoTributoDevido = "";
            var classificacao = Classificacao();
            classificacao.MonofasiaPadrao = true;
            var cbs = Calcular(Tributo.Cbs, tratamento, classificacao, 10.12345m);
            var ibs = Calcular(Tributo.IbsEstadual, tratamento, classificacao, 10.12345m);
            var municipal = Calcular(Tributo.IbsMunicipal, tratamento, classificacao, 1000m);

            var resultado = service.Consolidar(cbs, ibs, municipal);

            Assert.Equal(10.12345m, resultado.Padrao.Quantidade);
            Assert.Equal(0.7925m, resultado.Padrao.AliquotaCbs);
            Assert.Equal(0.7925m, resultado.Padrao.AliquotaIbs);
            Assert.Equal(8.02m, resultado.TotalCbs);
            Assert.Equal(8.02m, resultado.TotalIbs);
            Assert.Null(resultado.Retencao);
            Assert.Null(resultado.RetidoAnteriormente);
            Assert.Null(resultado.Diferimento);
        }

        [Fact]
        public void CalculaPadraoERetencaoComExpressoes620002()
        {
            var tratamento = Tratamento();
            tratamento.ExpressaoTributoDevido = "(pBio/(1-pBio))*quantidade*aliquotaAdRemSecundaria";
            var classificacao = Classificacao();
            classificacao.MonofasiaPadrao = true;
            classificacao.MonofasiaRetencao = true;
            var cbs = Calcular(Tributo.Cbs, tratamento, classificacao, 10m);
            var ibs = Calcular(Tributo.IbsEstadual, tratamento, classificacao, 10m);

            var resultado = service.Consolidar(cbs, ibs, null!);

            Assert.Equal(7.92m, resultado.Padrao.ValorCbs);
            Assert.Equal(0.82m, resultado.Retencao.ValorCbs);
            Assert.Equal(0.1922m, resultado.Retencao.AliquotaCbs);
            Assert.Equal(4.2857142857142857142857142857m, resultado.Retencao.Quantidade);
            Assert.Equal(8.74m, resultado.TotalCbs);
            Assert.Equal(8.74m, resultado.TotalIbs);
        }

        [Fact]
        public void CalculaRetencaoIsolada()
        {
            var tratamento = Tratamento();
            tratamento.ExpressaoTributoDevido = "(pBio/(1-pBio))*quantidade*aliquotaAdRemSecundaria";
            var classificacao = Classificacao();
            classificacao.MonofasiaRetencao = true;
            var cbs = Calcular(Tributo.Cbs, tratamento, classificacao, 10m);
            var ibs = Calcular(Tributo.IbsEstadual, tratamento, classificacao, 10m);

            var resultado = service.Consolidar(cbs, ibs, null!);

            Assert.Null(resultado.Padrao);
            Assert.Equal(0.82m, resultado.Retencao.ValorCbs);
            Assert.Equal(0.82m, resultado.TotalCbs);
            Assert.Equal(0.82m, resultado.TotalIbs);
        }

        [Fact]
        public void CalculaRetidoAnteriormenteSemIncluiLoNosTotais()
        {
            var tratamento = Tratamento();
            tratamento.ExpressaoAliquota = "(1-pBio)*aliquotaAdRemPrincipal+pBio*aliquotaAdRemSecundaria";
            tratamento.ExpressaoTributoCalculado =
                "(variacaoPontoPercentual/100)*quantidade*(pBio/(1-pBio))*aliquotaAdRemSecundaria";
            tratamento.ExpressaoTributoDevido = "quantidade*aliquota";
            var classificacao = Classificacao();
            classificacao.MonofasiaRetida = true;
            var cbs = Calcular(Tributo.Cbs, tratamento, classificacao, 10m);
            var ibs = Calcular(Tributo.IbsEstadual, tratamento, classificacao, 10m);

            var resultado = service.Consolidar(cbs, ibs, null!);

            Assert.Equal(10m, resultado.RetidoAnteriormente.Quantidade);
            Assert.Equal(0.6124m, resultado.RetidoAnteriormente.AliquotaCbs);
            Assert.Equal(6.12m, resultado.RetidoAnteriormente.ValorCbs);
            Assert.Equal(0m, resultado.TotalCbs);
            Assert.Equal(0m, resultado.TotalIbs);
        }

        [Fact]
        public void CalculaDiferimentoComExpressao620003()
        {
            var tratamento = Tratamento();
            tratamento.ExpressaoTributoDevido = "quantidade*aliquotaAdRemPrincipal*(1-percentualDiferimento)";
            var classificacao = Classificacao();
            classificacao.MonofasiaDiferimento = true;
            var cbs = Calcular(Tributo.Cbs, tratamento, classificacao, 10m);
            var ibs = Calcular(Tributo.IbsEstadual, tratamento, classificacao, 10m);

            var resultado = service.Consolidar(cbs, ibs, null!);

            Assert.Equal(100m, resultado.Diferimento.PercentualCbs);
            Assert.Equal(7.92m, resultado.Diferimento.ValorCbs);
            Assert.Equal(-7.92m, resultado.TotalCbs);
            Assert.Equal(-7.92m, resultado.TotalIbs);
        }

        [Fact]
        public void CombinaPadraoRetidoEDiferimentoSemContarRetido()
        {
            var tratamento = Tratamento();
            tratamento.ExpressaoTributoDevido = "tributoCalculado/2";
            var classificacao = Classificacao();
            classificacao.MonofasiaPadrao = true;
            classificacao.MonofasiaRetida = true;
            classificacao.MonofasiaDiferimento = true;
            var cbs = Calcular(Tributo.Cbs, tratamento, classificacao, 10m);
            var ibs = Calcular(Tributo.IbsEstadual, tratamento, classificacao, 10m);

            var resultado = service.Consolidar(cbs, ibs, null!);

            Assert.Equal(0.5m, resultado.Padrao.Quantidade);
            Assert.Equal(0.1922m, resultado.Padrao.AliquotaCbs);
            Assert.Equal(7.92m, resultado.Padrao.ValorCbs);
            Assert.Equal(3.96m, resultado.Diferimento.ValorCbs);
            Assert.Equal(3.96m, resultado.RetidoAnteriormente.ValorCbs);
            Assert.Equal(3.96m, resultado.TotalCbs);
        }

        [Fact]
        public void MantemAusenciasEDivisaoPorZeroDaReferencia()
        {
            var tratamento = Tratamento();
            var classificacao = Classificacao();
            classificacao.MonofasiaDiferimento = true;
            tratamento.ExpressaoTributoDevido = "0";

            Assert.Throws<DivideByZeroException>(
                () => Calcular(Tributo.Cbs, tratamento, classificacao, 0m));
            Assert.Null(service.Calcular(
                Tributo.Cbs, new ItemOperacao(), tratamento, classificacao,
                new SituacaoTributaria { Monofasia = false }));
            Assert.Null(service.Consolidar(null!, null!, null!));

            classificacao.MonofasiaDiferimento = false;
            classificacao.MonofasiaPadrao = true;
            var apenasCbs = Calcular(Tributo.Cbs, tratamento, classificacao, 1m);
            Assert.Null(service.Consolidar(apenasCbs, null!, null!));
            Assert.Null(service.Consolidar(null!, null!, apenasCbs));
        }

        [Fact]
        public void QuantidadeAusenteEmRetencaoNaoViraZero()
        {
            var classificacao = Classificacao();
            classificacao.MonofasiaRetencao = true;

            Assert.Throws<InvalidOperationException>(
                () => Calcular(Tributo.Cbs, Tratamento(), classificacao, null));
        }

        [Fact]
        public void ExpressoesInvalidasNaoProduzemResultadosFicticios()
        {
            var tratamento = Tratamento();
            tratamento.ExpressaoTributoCalculado = "1+";

            Assert.Throws<FormatException>(
                () => Calcular(Tributo.Cbs, tratamento, Classificacao(), 1m));
        }

        private ResultadoMonofasicoInterno Calcular(
            Tributo tributo,
            TratamentoTributario tratamento,
            ClassificacaoTributaria classificacao,
            decimal? quantidade)
        {
            return service.Calcular(
                tributo,
                new ItemOperacao { Quantidade = quantidade },
                tratamento,
                classificacao,
                new SituacaoTributaria { Monofasia = true, IbsCbs = false });
        }

        private static ClassificacaoTributaria Classificacao()
        {
            return new ClassificacaoTributaria { TipoAliquota = "Uniforme setorial" };
        }

        private static TratamentoTributario Tratamento()
        {
            return new TratamentoTributario
            {
                PossuiMonofasia = true,
                ExpressaoAliquota = "aliquotaAdRemPrincipal",
                ExpressaoAliquotaEfetiva = "aliquotaAdRemSecundaria",
                ExpressaoBaseCalculo = "quantidade",
                ExpressaoTributoCalculado = "quantidade*aliquotaAdRemPrincipal",
                ExpressaoTributoDevido = "tributoCalculado"
            };
        }
    }
}
