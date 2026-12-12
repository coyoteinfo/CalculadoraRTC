using System;
using System.Collections.Generic;
using System.Linq;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.BaseCalculo;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.BaseCalculo.Enumeration;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.Calculadora.Enumeration;
using Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Entity;
using Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Enumeration;
using Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception;
using Xunit;

namespace Coyote.CalculadoraRTC.RegimeRegular.Tests
{
    public class EnumsEExcecoesTests
    {
        [Fact]
        public void ExcecoesConcretasTemMensagemEHierarquia()
        {
            var tipos = typeof(ValidacaoException).Assembly.GetTypes()
                .Where(t => t.Namespace == typeof(ValidacaoException).Namespace && t.IsClass && !t.IsAbstract && typeof(System.Exception).IsAssignableFrom(t)).ToArray();
            Assert.Equal(56, tipos.Length);
            foreach (var tipo in tipos)
            {
                if (tipo == typeof(TributoSituacaoTributariaNaoEncontradoException)) continue;
                var construtor = tipo.GetConstructors().OrderBy(c => c.GetParameters().Length).First();
                var parametros = construtor.GetParameters().Select(p => Valor(p.ParameterType)).ToArray();
                var excecao = (System.Exception)construtor.Invoke(parametros);
                Assert.False(string.IsNullOrEmpty(excecao.Message), tipo.Name);
                Assert.True(excecao is ValidacaoException || excecao is EntidadeNaoEncontradaException || excecao is NegocioException || excecao is ErroInternoSistemaException || excecao is PlataformaDownloadNaoEncontradaException, tipo.Name);
            }
        }

        private static object Valor(Type tipo)
        {
            if (tipo == typeof(string)) return "000001";
            if (tipo == typeof(long?) || tipo == typeof(long)) return 1L;
            if (tipo == typeof(int?) || tipo == typeof(int)) return 55;
            if (tipo == typeof(DateTime?)) return new DateTime(2026, 1, 1);
            if (tipo == typeof(ExactDecimal)) return ExactDecimal.Parse("100.00");
            if (tipo == typeof(TipoDfe)) return new TipoDfe { Tipo = 55, Sigla = "NFe" };
            if (tipo == typeof(IEnumerable<string>)) return new[] { "linux", "windows" };
            throw new InvalidOperationException(tipo.FullName);
        }

        [Fact]
        public void MensagensEHerancaDeExcecoes()
        {
            Assert.IsAssignableFrom<NegocioException>(new CampoInvalidoException("inválido"));
            Assert.IsAssignableFrom<CampoInvalidoException>(new DataFatoGeradorNaoInformadaException());
            Assert.IsAssignableFrom<ValidacaoException>(new NcmNbsSimultaneasException());
            Assert.IsAssignableFrom<EntidadeNaoEncontradaException>(new NcmNaoEncontradaException("24021000", new DateTime(2026, 1, 2)));
            Assert.Equal("NCM de código 24021000 não encontrada para a data 2026-01-02", new NcmNaoEncontradaException("24021000", new DateTime(2026, 1, 2)).Message);
            Assert.Equal("Alíquota de referência não pode ter valor negativo", new AliquotaNegativaException("referencia").Message);
            Assert.Equal("Alíquota não pode ter valor negativo", new AliquotaNegativaException("outro").Message);
            Assert.Equal("REG-034", BaseCalculoComponentesInconsistenteException.CODIGO_ERRO);
            Assert.Equal("A base de cálculo declarada (1.00) diverge da base calculada a partir dos componentes informados (1.005)", new BaseCalculoComponentesInconsistenteException(ExactDecimal.Parse("1"), ExactDecimal.Parse("1.005")).Message);
            Assert.Throws<FormatException>(() => new TributoSituacaoTributariaNaoEncontradoException(1, 2, new DateTime(2026, 1, 1)));
        }

        [Fact]
        public void ElementosAplicamVigenciaNaturezaDocumentoEBase()
        {
            Assert.Equal(15, ElementoBaseCalculo.Values().Length);
            var ii = ElementoBaseCalculo.V_II;
            Assert.Equal("vII", ii.Tag);
            Assert.Equal(BaseCalculoOperacao.SOMA, ii.Operacao);
            Assert.True(ii.AplicaBase(BaseCalculoBase.RG));
            Assert.False(ii.AplicaBase(BaseCalculoBase.SN));
            Assert.True(ii.CampoCompoeBase(2026, BaseCalculoNatureza.BEM, 55));
            Assert.False(ii.CampoCompoeBase(2026, BaseCalculoNatureza.SERVICO, 55));
            Assert.False(ii.CampoCompoeBase(2026, BaseCalculoNatureza.BEM, 65));
            Assert.Equal("Campo vII não compõe as bases para o ano 2025 (vigência 2026–2033) e foi ignorado no cálculo", ii.MotivoNaoComposicao(2025, null, 65));
            Assert.Equal("Campo vII não compõe as bases para a natureza null (aplicável apenas a BEM) e foi ignorado no cálculo", ii.MotivoNaoComposicao(2026, null, 65));
            Assert.Equal("Campo vII não compõe as bases para o documento modelo 65 e foi ignorado no cálculo", ii.MotivoNaoComposicao(2026, BaseCalculoNatureza.BEM, 65));
            Assert.Null(ii.MotivoNaoComposicao(2026, BaseCalculoNatureza.BEM, 55));
            Assert.True(ElementoBaseCalculo.V_PIS.CampoCompoeBase(2026, null, 55));
            Assert.False(ElementoBaseCalculo.V_PIS.CampoCompoeBase(2027, null, 55));
            Assert.True(ElementoBaseCalculo.V_ICMS.CampoCompoeBase(2032, BaseCalculoNatureza.BEM, 65));
            Assert.False(ElementoBaseCalculo.V_ICMS.CampoCompoeBase(2033, BaseCalculoNatureza.BEM, 65));
        }

        [Fact]
        public void ComponentesMapeiamOsQuinzeElementosOficiais()
        {
            var vazio = new ComponentesBaseCalculoInput();
            foreach (var elemento in ElementoBaseCalculo.Values()) Assert.Null(vazio.GetValor(elemento));
            Assert.False(vazio.PossuiComponentes());
            var c = new ComponentesBaseCalculoInput {
                VProd = ExactDecimal.Parse("1000"), VFrete = ExactDecimal.Parse("50"), VSeg = ExactDecimal.Parse("20"),
                VOutro = ExactDecimal.Parse("10"), VII = ExactDecimal.Parse("150"), VIS = ExactDecimal.Parse("30"),
                VDesc = ExactDecimal.Parse("40"), VPIS = ExactDecimal.Parse("9.25"), VCOFINS = ExactDecimal.Parse("46.25"),
                VICMS = ExactDecimal.Parse("180"), VICMSUFDest = ExactDecimal.Parse("20"), VFCP = ExactDecimal.Parse("5"),
                VFCPUFDest = ExactDecimal.Parse("3"), VICMSMono = ExactDecimal.Parse("100"), VISSQN = ExactDecimal.Parse("35")
            };
            string[] esperados = { "1000", "50", "20", "10", "150", "30", "40", "9.25", "46.25", "180", "20", "5", "3", "100", "35" };
            var elementos = ElementoBaseCalculo.Values();
            for (int i = 0; i < elementos.Length; i++) Assert.Equal(esperados[i], c.GetValor(elementos[i]).ToString());
            Assert.True(c.PossuiComponentes());
        }

        [Fact]
        public void EnumsDeNfseMantemCodigosERegras()
        {
            Assert.Same(BaseCalculoNatureza.SERVICO, BaseCalculoNatureza.FromString("serviço"));
            Assert.Null(BaseCalculoNatureza.FromString(" serviço "));
            Assert.True(OpcaoSimplesNacional.OPTANTE_PENDENTE.IsOptante());
            Assert.False(OpcaoSimplesNacional.OPTANTE_PENDENTE.VedaLocacao());
            Assert.True(OpcaoSimplesNacional.MEI.BaseSNInaplicavel());
            Assert.Same(RegimeApuracaoIbsCbsSN.AMBOS_REGULARES, RegimeApuracaoIbsCbsSN.FromCodigo(3));
            Assert.False(RegimeApuracaoIbsCbsSN.AMBOS_REGULARES.IsCalculaBaseSN());
            Assert.True(SituacaoOperacaoNfse.LOCACAO_9903.IgnoraDocumentos());
            Assert.True(TipoAjusteNfse.RequerDescricao("199"));
            Assert.True(TipoAjusteNfse.RepercuteSN("9"));
            Assert.False(TipoAjusteNfse.RepercuteIbsCbs("9"));
            Assert.False(TipoAjusteNfse.IsConhecido("999"));
            Assert.Throws<ArgumentException>(() => OpcaoSimplesNacional.FromCodigo(0));
        }

        [Fact]
        public void EntesGovernamentaisESiglasMantemRegras()
        {
            Assert.True(TipoEnteGovernamental.DISTRITO_FEDERAL.IsEstado());
            Assert.True(TipoEnteGovernamental.CONSORCIO_PUBLICO.IsMunicipio());
            Assert.True(TipoEnteGovernamental.COMITE_GESTOR_IBS.IsMunicipio());
            Assert.Same(TipoOperacaoGovernamental.FORNECIMENTO_RECEBIMENTO_CONCOMITANTES, TipoOperacaoGovernamental.FromCodigo(5));
            Assert.Same(SiglasDFeEnum.CTESIMPLIFICADO, SiglasDFeEnum.GetPorSiglaNormalizada("CT-e Simplificado"));
            Assert.True(SiglasDFeEnum.NcmAplicavel("NF-e"));
            Assert.False(SiglasDFeEnum.NbsAplicavel("NF-e"));
            Assert.True(SiglasDFeEnum.ImpostoSeletivoAplicavel("NFC-e"));
            Assert.Equal("Sigla DFe inválida: desconhecida", Assert.Throws<SiglaDFeNaoEncontradaException>(() => SiglasDFeEnum.GetPorSiglaNormalizada("desconhecida")).Message);
        }

        [Fact]
        public void ListasCodigosEDescricoesDeDominio()
        {
            Assert.Equal(29, LocalFornecimento.Values().Length);
            Assert.Equal("Localidade do Imóvel (BICE)", LocalFornecimento.FromCodigo(29).Descricao);
            Assert.Equal("Localização do Trecho", LocalIncidencia.FromCodigo(7).Descricao);
            Assert.Equal("IBS Municipal", TributoEnum.Get(4).Nome);
            Assert.Same(EnteFederativoEnum.UNIAO, EnteFederativoEnum.Get("UNIÃO"));
            Assert.Same(TipoAliquotaEnum.REFERENCIA, TipoAliquotaEnum.Get("Referência"));
            Assert.Equal("Fornecedor", PapelAtorEnum.FORNECEDOR.ValorBanco);
            Assert.Same(PapelAtorEnum.ADQUIRENTE, PapelAtorEnum.FromString("adquirente"));
            Assert.Equal("EXCECAO_NCM", NomenclaturaResultEnum.EXCECAO_NCM.Value);
            Assert.Equal(6, TipoWarningDadosSimulados.CASO_CALCULOS_SIMULADOS.Valor);
        }
    }
}
