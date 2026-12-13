using System;
using System.IO;
using System.Linq;
using Coyote.CalculadoraRTC.Core.Data;
using Coyote.CalculadoraRTC.RegimeRegular.Enums;
using Coyote.CalculadoraRTC.RegimeRegular.Models.Input;
using Coyote.CalculadoraRTC.RegimeRegular.Models.Output;
using Xunit;

namespace Coyote.CalculadoraRTC.RegimeRegular.Tests
{
    // Testes opt-in: nenhuma fixture e nenhuma alteração no banco oficial.
    public sealed class BaseOficialFactAttribute : FactAttribute
    {
        public BaseOficialFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("RTC_OFICIAL_DB")))
                Skip = "Defina RTC_OFICIAL_DB com o caminho da base V0074.";
        }
    }

    // Entradas e expectativas dos testes Java no commit
    // 0d4b073da96db8d015e50736d1552bbc7623224e.
    [Trait("Categoria", "BaseOficial")]
    public sealed class BaseOficialV0074Tests
    {
        [BaseOficialFact]
        public void VersaoDaBase()
        {
            Assert.Equal("V0074", new OfficialDatabase(Caminho()).GetLatestVersion());
        }

        [BaseOficialFact]
        public void Integral_000001_1()
        {
            var item = Calcular(CriarOperacao(2026, "000", "000001"), EstadoItem.Calculado);
            ConferirTributos(item, 200m, 0.90m, 0.10m, 0m, 1.80m, 0.20m, 0m);
            Assert.Null(item.ImpostoSeletivo);
        }

        [BaseOficialFact]
        public void IsCombinado_000001_2()
        {
            var operacao = CriarOperacao(2027, "000", "000001");
            InformarIs(operacao.Itens[0], 13m, 21.30m);
            var item = Calcular(operacao, EstadoItem.CalculoSimulado);
            ConferirTributos(item, 247.30m, 8.40m, 0.05m, 0.05m, 20.77m, 0.12m, 0.12m);
            ConferirIs(item, 13m, 21.30m, 47.30m);
        }

        [BaseOficialFact]
        public void Suspensao_000001_3()
        {
            var operacao = CriarOperacao(2026, "550", "550001");
            operacao.Itens[0].TributacaoRegular = new TributacaoRegularInput
            {
                Cst = "000", ClassificacaoTributaria = "000001"
            };
            var item = Calcular(operacao, EstadoItem.Calculado);
            ConferirTributos(item, 200m, 0m, 0m, 0m, 0m, 0m, 0m);
            Assert.NotNull(item.Cbs.TributacaoRegular);
            Assert.NotNull(item.IbsEstadual.TributacaoRegular);
            Assert.NotNull(item.IbsMunicipal.TributacaoRegular);
            Assert.Equal(0.90m, item.Cbs.TributacaoRegular.AliquotaEfetiva);
            Assert.Equal(1.80m, item.Cbs.TributacaoRegular.Valor);
            Assert.Equal(0.10m, item.IbsEstadual.TributacaoRegular.AliquotaEfetiva);
            Assert.Equal(0.20m, item.IbsEstadual.TributacaoRegular.Valor);
            Assert.Equal(0m, item.IbsMunicipal.TributacaoRegular.Valor);
        }

        [BaseOficialFact]
        public void IsAdValorem_000001_6()
        {
            var operacao = CriarOperacao(2028, "000", "000001", "87032100", "UN");
            InformarIs(operacao.Itens[0], 5.27m, null);
            var item = Calcular(operacao, EstadoItem.CalculoSimulado);
            ConferirTributos(item, 210.54m, 8.40m, 0.05m, 0.05m, 17.69m, 0.11m, 0.11m);
            ConferirIs(item, 5.27m, null, 10.54m);
        }

        [BaseOficialFact]
        public void Reducao_200032_1()
        {
            var item = Calcular(CriarOperacao(2026, "200", "200032"), EstadoItem.Calculado);
            ConferirTributos(item, 200m, 0.90m, 0.10m, 0m, 0.72m, 0.08m, 0m);
            ConferirReducao(item, 0.36m, 0.04m, 0m);
            Assert.Null(item.ImpostoSeletivo);
        }

        [BaseOficialFact]
        public void ReducaoComIs_200032_2()
        {
            var operacao = CriarOperacao(2027, "200", "200032");
            InformarIs(operacao.Itens[0], 13m, 21.30m);
            var item = Calcular(operacao, EstadoItem.CalculoSimulado);
            ConferirTributos(item, 247.30m, 8.40m, 0.05m, 0.05m, 8.31m, 0.05m, 0.05m);
            ConferirReducao(item, 3.36m, 0.02m, 0.02m);
            ConferirIs(item, 13m, 21.30m, 47.30m);
        }

        [BaseOficialFact]
        public void ReducaoIntegral_200002_1()
        {
            var item = Calcular(CriarOperacao(2026, "200", "200002"), EstadoItem.Calculado);
            ConferirTributos(item, 200m, 0.90m, 0.10m, 0m, 0m, 0m, 0m);
            Assert.Null(item.ImpostoSeletivo);
        }

        // Casos adicionais derivados da incidência efetivamente cadastrada na V0074
        // para NCM 87032100 (valor Ad Valorem NULL, vigência 2027-2033).
        [BaseOficialFact]
        public void IncidenciaIsSemGrupo()
        {
            var operacao = CriarOperacao(2028, "000", "000001", "87032100", "UN");
            operacao.Itens[0].AliquotasNominais = Nominais();
            var item = Calcular(operacao, EstadoItem.InconsistenciaEntrada);
            Assert.Contains(item.Erros, erro => erro.Codigo == "REG-013");
            Assert.Null(item.ImpostoSeletivo);
        }

        [BaseOficialFact]
        public void IncidenciaIsSemValorDaAliquota()
        {
            var operacao = CriarOperacao(2028, "000", "000001", "87032100", "UN");
            InformarIs(operacao.Itens[0], null, null);
            var item = Calcular(operacao, EstadoItem.InconsistenciaEntrada);
            Assert.Contains(item.Erros, erro => erro.Codigo == "REG-035");
            Assert.Null(item.ImpostoSeletivo);
        }

        private static string Caminho()
        {
            var caminho = Environment.GetEnvironmentVariable("RTC_OFICIAL_DB");
            Assert.False(string.IsNullOrWhiteSpace(caminho), "RTC_OFICIAL_DB não foi definida.");
            Assert.True(File.Exists(caminho), "Base não encontrada: " + caminho);
            return Path.GetFullPath(caminho!);
        }

        private static Operacao CriarOperacao(int ano, string cst, string classificacao, string ncm = "24021000", string unidade = "VN")
        {
            var operacao = new Operacao
            {
                DataFatoGerador = new DateTime(ano, 1, 1),
                Municipio = 4314902,
                Uf = "RS"
            };
            operacao.Itens.Add(new ItemOperacao
            {
                Numero = 1, Ncm = ncm, Cst = cst, ClassificacaoTributaria = classificacao,
                BaseCalculo = 200m, Quantidade = 1m, Unidade = unidade
            });
            return operacao;
        }

        private static AliquotasNominais Nominais()
        {
            return new AliquotasNominais { Cbs = 8.40m, IbsEstadual = 0.05m, IbsMunicipal = 0.05m };
        }

        private static void InformarIs(ItemOperacao item, decimal? adValorem, decimal? adRem)
        {
            item.ImpostoSeletivo = new ImpostoSeletivoInput
            {
                Cst = "000", ClassificacaoTributaria = "000001", BaseCalculo = 200m,
                Quantidade = 1m, Unidade = item.Unidade, ImpostoInformado = 0m
            };
            item.AliquotasNominais = Nominais();
            item.AliquotasNominais.ImpostoSeletivoAdValorem = adValorem;
            item.AliquotasNominais.ImpostoSeletivoAdRem = adRem;
        }

        private static ResultadoItem Calcular(Operacao operacao, EstadoItem esperado)
        {
            var resultado = new CalculadoraRegimeRegular(Caminho()).Calcular(operacao);
            Assert.True(resultado.ErrosGlobais.Count == 0, string.Join("; ", resultado.ErrosGlobais.Select(e => e.Codigo + ": " + e.Mensagem)));
            var item = Assert.Single(resultado.Itens);
            Assert.True(item.Estado == esperado,
                "Estado esperado: " + esperado + "; obtido: " + item.Estado + "; " +
                string.Join("; ", item.Erros.Select(e => e.Codigo + ": " + e.Mensagem)));
            if (esperado == EstadoItem.Calculado || esperado == EstadoItem.CalculoSimulado)
            {
                Assert.Empty(item.Erros);
                Assert.NotNull(resultado.Totais);
            }
            else
                Assert.Null(resultado.Totais);
            return item;
        }

        private static void ConferirTributos(ResultadoItem item, decimal baseCalculo,
            decimal pCbs, decimal pUf, decimal pMun, decimal vCbs, decimal vUf, decimal vMun)
        {
            ConferirTributo(item.Cbs, baseCalculo, pCbs, vCbs);
            ConferirTributo(item.IbsEstadual, baseCalculo, pUf, vUf);
            ConferirTributo(item.IbsMunicipal, baseCalculo, pMun, vMun);
        }

        private static void ConferirTributo(ResultadoTributo tributo, decimal baseCalculo, decimal aliquota, decimal valor)
        {
            Assert.NotNull(tributo);
            Assert.Equal(baseCalculo, tributo.BaseCalculo);
            Assert.Equal(aliquota, tributo.Aliquota);
            Assert.Equal(valor, tributo.Valor);
        }

        private static void ConferirIs(ResultadoItem item, decimal adValorem, decimal? adRem, decimal valor)
        {
            Assert.NotNull(item.ImpostoSeletivo);
            Assert.Equal(200m, item.ImpostoSeletivo.BaseCalculo);
            Assert.Equal(adValorem, item.ImpostoSeletivo.AliquotaAdValorem);
            Assert.Equal(adRem, item.ImpostoSeletivo.AliquotaAdRem);
            Assert.Equal(valor, item.ImpostoSeletivo.Valor);
        }

        private static void ConferirReducao(ResultadoItem item, decimal cbs, decimal uf, decimal mun)
        {
            Assert.Equal(60m, item.Cbs.PercentualReducao);
            Assert.Equal(60m, item.IbsEstadual.PercentualReducao);
            Assert.Equal(60m, item.IbsMunicipal.PercentualReducao);
            Assert.Equal(cbs, item.Cbs.AliquotaEfetiva);
            Assert.Equal(uf, item.IbsEstadual.AliquotaEfetiva);
            Assert.Equal(mun, item.IbsMunicipal.AliquotaEfetiva);
        }
    }
}
