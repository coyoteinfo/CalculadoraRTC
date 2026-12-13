using System;
using System.IO;
using System.Linq;
using Coyote.CalculadoraRTC.RegimeRegular.Enums;
using Coyote.CalculadoraRTC.RegimeRegular.Models.Input;
using Coyote.CalculadoraRTC.RegimeRegular.Models.Output;
using Xunit;

namespace Coyote.CalculadoraRTC.RegimeRegular.Tests
{
    [Trait("Categoria", "BaseOficial")]
    public sealed class BaseOficialV0074ComplementarTests
    {
        [BaseOficialFact]
        public void ComponentesIsConsistentes()
        {
            var operacao = CriarComComponentes(210m, 10m);
            ConferirCalculoComIs(operacao);
        }

        // Divergencia intencional da referencia Java 1.7.3:
        // o Java retorna 37.30; o C# compoe a base ausente.
        [BaseOficialFact]
        public void ComponentesIsSemBaseRegular()
        {
            var operacao = CriarComComponentes(null, 10m);
            ConferirCalculoComIs(operacao);
            Assert.Null(operacao.Itens[0].BaseCalculo);
        }

        // Validacao adicional proposta para nao substituir silenciosamente
        // dois valores informados e incompatíveis de IS.
        [BaseOficialFact]
        public void ComponentesIsValoresDivergentes()
        {
            var operacao = CriarComComponentes(215m, 15m);
            ConferirErro(operacao, "REG-023");
        }

        // O Java aceita esta base, mas o C# valida os componentes.
        [BaseOficialFact]
        public void ComponentesIsBaseDivergente()
        {
            var operacao = CriarComComponentes(200m, 15m);
            ConferirErro(operacao, "REG-034");
        }

        [BaseOficialFact]
        public void MultiplosItensComFalha()
        {
            var operacao = CriarOperacao(2026);
            operacao.Itens.Add(CriarItem(3, "200", "200002"));
            operacao.Itens.Add(CriarItem(1, "000", "000001"));
            var invalido = CriarItem(4, "000", "000001");
            invalido.Nbs = "109052100";
            operacao.Itens.Add(invalido);
            operacao.Itens.Add(CriarItem(2, "200", "200032"));

            var resultado = Calcular(operacao);
            Assert.Equal(new[] { 1, 2, 3, 4 }, resultado.Itens.Select(item => item.Numero).ToArray());
            Assert.All(resultado.Itens.Take(3), item => Assert.Equal(EstadoItem.Calculado, item.Estado));
            Assert.Equal(1.80m, resultado.Itens[0].Cbs.Valor);
            Assert.Equal(0.72m, resultado.Itens[1].Cbs.Valor);
            Assert.Equal(0m, resultado.Itens[2].Cbs.Valor);
            var erro = resultado.Itens[3];
            Assert.Equal(EstadoItem.InconsistenciaEntrada, erro.Estado);
            Assert.Contains(erro.Erros, e => e.Codigo == "REG-001");
            Assert.Null(erro.Cbs);
            Assert.Null(erro.IbsEstadual);
            Assert.Null(erro.IbsMunicipal);
            ConferirTotais(resultado, 600m, 2.52m, 0.28m, 0m, null);
        }

        private static Operacao CriarOperacao(int ano)
        {
            return new Operacao
            {
                DataFatoGerador = new DateTime(ano, 1, 1),
                Uf = "RS",
                Municipio = 4314902
            };
        }

        private static ItemOperacao CriarItem(int numero, string cst, string classificacao)
        {
            return new ItemOperacao
            {
                Numero = numero,
                Ncm = "24021000",
                Cst = cst,
                ClassificacaoTributaria = classificacao,
                BaseCalculo = 200m,
                Quantidade = 1m,
                Unidade = "VN"
            };
        }

        private static Operacao CriarComComponentes(decimal? baseRegular, decimal vis)
        {
            var operacao = CriarOperacao(2027);
            operacao.TipoDocumento = 55;
            var item = CriarItem(1, "000", "000001");
            item.BaseCalculo = baseRegular;
            item.ComponentesBaseCalculo = new ComponentesBaseCalculo { VProd = 200m, VIS = vis };
            item.ImpostoSeletivo = new ImpostoSeletivoInput
            {
                Cst = "000", ClassificacaoTributaria = "000001", BaseCalculo = 200m,
                Quantidade = 1m, Unidade = "VN", ImpostoInformado = 10m
            };
            item.AliquotasNominais = new AliquotasNominais
            {
                Cbs = 8.40m, IbsEstadual = 0.05m, IbsMunicipal = 0.05m,
                ImpostoSeletivoAdValorem = 13m, ImpostoSeletivoAdRem = 21.30m
            };
            operacao.Itens.Add(item);
            return operacao;
        }

        private static ResultadoOperacao Calcular(Operacao operacao)
        {
            var caminho = Environment.GetEnvironmentVariable("RTC_OFICIAL_DB");
            Assert.True(File.Exists(caminho), "Base oficial não encontrada: " + caminho);
            var resultado = new CalculadoraRegimeRegular(Path.GetFullPath(caminho!)).Calcular(operacao);
            Assert.True(resultado.ErrosGlobais.Count == 0,
                string.Join("; ", resultado.ErrosGlobais.Select(e => e.Codigo + ": " + e.Mensagem)));
            return resultado;
        }

        private static void ConferirCalculoComIs(Operacao operacao)
        {
            var entrada = operacao.Itens[0];
            var baseOriginal = entrada.BaseCalculo;
            var resultado = Calcular(operacao);
            var item = Assert.Single(resultado.Itens);
            Assert.True(item.Estado == EstadoItem.CalculoSimulado,
                string.Join("; ", item.Erros.Select(e => e.Codigo + ": " + e.Mensagem)));
            Assert.Empty(item.Erros);
            Assert.Equal(247.30m, item.Cbs.BaseCalculo);
            Assert.Equal(247.30m, item.IbsEstadual.BaseCalculo);
            Assert.Equal(247.30m, item.IbsMunicipal.BaseCalculo);
            Assert.Equal(20.77m, item.Cbs.Valor);
            Assert.Equal(0.12m, item.IbsEstadual.Valor);
            Assert.Equal(0.12m, item.IbsMunicipal.Valor);
            Assert.Equal(200m, item.ImpostoSeletivo.BaseCalculo);
            Assert.Equal(47.30m, item.ImpostoSeletivo.Valor);
            ConferirTotais(resultado, 247.30m, 20.77m, 0.12m, 0.12m, 47.30m);
            Assert.Equal(baseOriginal, entrada.BaseCalculo);
            Assert.Equal(200m, entrada.ImpostoSeletivo.BaseCalculo);
            Assert.Equal(10m, entrada.ImpostoSeletivo.ImpostoInformado);
            Assert.Equal(10m, entrada.ComponentesBaseCalculo.VIS);
        }

        private static void ConferirErro(Operacao operacao, string codigo)
        {
            var resultado = Calcular(operacao);
            var item = Assert.Single(resultado.Itens);
            Assert.True(item.Estado == EstadoItem.InconsistenciaEntrada,
                "Estado obtido: " + item.Estado + "; " + string.Join("; ", item.Erros.Select(e => e.Codigo + ": " + e.Mensagem)));
            Assert.Contains(item.Erros, e => e.Codigo == codigo);
            Assert.Null(item.Cbs);
            Assert.Null(item.ImpostoSeletivo);
            Assert.Null(resultado.Totais);
        }

        private static void ConferirTotais(ResultadoOperacao resultado, decimal baseCalculo,
            decimal cbs, decimal uf, decimal mun, decimal? isTotal)
        {
            Assert.NotNull(resultado.Totais);
            Assert.Equal(baseCalculo, resultado.Totais.BaseCalculo);
            Assert.Equal(cbs, resultado.Totais.Cbs);
            Assert.Equal(uf, resultado.Totais.IbsEstadual);
            Assert.Equal(mun, resultado.Totais.IbsMunicipal);
            Assert.Equal(uf + mun, resultado.Totais.Ibs);
            Assert.Equal(isTotal, resultado.Totais.ImpostoSeletivo);
        }
    }
}
