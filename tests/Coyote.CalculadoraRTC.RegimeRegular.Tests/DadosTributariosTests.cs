using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using Coyote.CalculadoraRTC.Core.Data;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Data;
using Coyote.CalculadoraRTC.RegimeRegular.Enums;
using Coyote.CalculadoraRTC.RegimeRegular.Models.Input;
using Coyote.CalculadoraRTC.RegimeRegular.Services;

namespace Coyote.CalculadoraRTC.RegimeRegular.Tests
{
    public sealed class DadosTributariosTests : IDisposable
    {
        private readonly string directory = Path.Combine(Path.GetTempPath(), "rtc-regular-" + Guid.NewGuid().ToString("N"));
        private readonly string path;
        private readonly DadosTributarios dados;
        private static readonly DateTime Inicio = new DateTime(2026, 1, 1);
        private static readonly DateTime Fim = new DateTime(2026, 12, 31);

        public DadosTributariosTests()
        {
            Directory.CreateDirectory(directory);
            path = Path.Combine(directory, "dados-oficiais.db");
            string ddl = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Schema.sql"));
            Executar(ddl + @"
                INSERT INTO UF(UF_CD,UF_NOME,UF_SIGLA) VALUES(43,'Rio Grande do Sul','RS'),(35,'São Paulo','SP');
                INSERT INTO MUNICIPIO(MUNI_CD,MUNI_UF_CD,MUNI_NOME) VALUES(4314902,43,'Porto Alegre');
                INSERT INTO TRIBUTO(TBTO_ID,TBTO_NOME,TBTO_SIGLA,TBTO_ENTE_FEDERATIVO,TBTO_INICIO_VIGENCIA,TBTO_FIM_VIGENCIA)
                    VALUES(2,'CBS','CBS','UNIÃO','2026-01-01','2027-12-31'),(3,'IBS UF','IBS','ESTADO','2026-01-01',NULL);
                INSERT INTO SITUACAO_TRIBUTARIA(SITR_ID,SITR_CD,SITR_DESCRICAO,SITR_INICIO_VIGENCIA,SITR_FIM_VIGENCIA,SITR_IND_GIBSCBS,SITR_IND_GRED)
                    VALUES(10,'000','Tributação integral','2026-01-01','2026-12-31',1,1);
                INSERT INTO TRIBUTO_SITUACAO_TRIBUTARIA(TRST_ID,TRST_SITR_ID,TRST_TBTO_ID,TRST_INICIO_VIGENCIA,TRST_FIM_VIGENCIA)
                    VALUES(1,10,2,'2026-01-01','2026-12-31');
                INSERT INTO CLASSIFICACAO_TRIBUTARIA(CLTR_ID,CLTR_CD,CLTR_DESCRICAO,CLTR_MEMORIA_CALCULO,CLTR_SITR_ID,CLTR_TIPO_ALIQUOTA,CLTR_NOMENCLATURA,CLTR_INICIO_VIGENCIA,CLTR_FIM_VIGENCIA,CLTR_IND_GMONOPADRAO)
                    VALUES(100,'000001','Classificação','',10,'Padrão','NCM','2026-01-01','2026-12-31',1);
                INSERT INTO TRATAMENTO_TRIBUTARIO(TRTR_ID,TRTR_DESCRICAO,TRTR_EXPRESSAO_ALIQUOTA,TRTR_EXPRESSAO_BASE_CALCULO,TRTR_EXPRESSAO_TRIBUTO_CALCULADO,TRTR_EXPRESSAO_TRIBUTO_DEVIDO,TRTR_IN_INCOMPATIVEL_COM_SUSPENSAO,TRTR_IN_EXIGE_GRUPO_DESONERACAO,TRTR_IN_POSSUI_PERCENTUAL_REDUCAO,TRTR_IN_POSSUI_AJUSTE,TRTR_IN_POSSUI_REDUTOR,TRTR_INICIO_VIGENCIA)
                    VALUES(200,'Normal','aliquota','baseCalculoInformada-impostoSeletivoInformado+impostoSeletivoCalculado','baseCalculo*aliquotaEfetiva','tributoCalculado',0,0,1,0,0,'2026-01-01');
                INSERT INTO TRATAMENTO_CLASSIFICACAO(TRCL_ID,TRCL_CLTR_ID,TRCL_TRTR_ID,TRCL_INICIO_VIGENCIA,TRCL_FIM_VIGENCIA)
                    VALUES(1,100,200,'2026-01-01','2026-12-31');
                INSERT INTO ALIQUOTA_REFERENCIA(ALRE_ID,ALRE_VALOR,ALRE_INICIO_VIGENCIA,ALRE_FIM_VIGENCIA,ALRE_TBTO_ID)
                    VALUES(1,8.81234567890123,'2026-01-01','2026-12-31',2),(2,0,'2026-01-01',NULL,3);
                INSERT INTO ALIQUOTA_PADRAO(ALPA_ID,ALPA_VALOR,ALPA_UF_CD,ALPA_MUNI_CD,ALPA_ALRE_ID,ALPA_FORMA_APLICACAO,ALPA_INICIO_VIGENCIA,ALPA_FIM_VIGENCIA)
                    VALUES(1,0.125,43,NULL,1,'ACRESCIMO','2026-01-01','2026-12-31'),(2,0,43,4314902,1,'SUBSTITUICAO','2026-01-01','2026-12-31');
                INSERT INTO PERCENTUAL_REDUCAO(PERE_ID,PERE_CLTR_ID,PERE_TBTO_ID,PERE_VALOR,PERE_INICIO_VIGENCIA,PERE_FIM_VIGENCIA)
                    VALUES(1,100,2,0,'2026-01-01','2026-12-31');");
            Executar(@"
                INSERT INTO TIPO_DFE(TPDF_ID,TPDF_TIPO,TPDF_SIGLA,TPDF_DESCRICAO,TPDF_INICIO_VIGENCIA,TPDF_FIM_VIGENCIA,TPDF_B_PERMITE_NCM_ZERO,TPDF_B_POSSUI_TRATAMENTO_CALCULADORA) VALUES(1,55,'NFe','Nota','2026-01-01','2026-12-31',1,1);
                INSERT INTO TIPO_DFE_CLASSIFICACAO(TDCL_ID,TDCL_TPDF_ID,TDCL_CLTR_ID,TDCL_INICIO_VIGENCIA,TDCL_FIM_VIGENCIA) VALUES(1,1,100,'2026-01-01','2026-12-31');
                INSERT INTO NCM(NCM_CD,NCM_DESCRICAO,NCM_INICIO_VIGENCIA) VALUES('12','Grupo','2020-01-01'),('1234','Subgrupo','2020-01-01'),('12345678','Produto','2020-01-01'),('12349999','Outro','2020-01-01');
                INSERT INTO NBS(NBS_CD,NBS_DESCRICAO,NBS_INICIO_VIGENCIA) VALUES('11','Grupo','2020-01-01'),('1122','Subgrupo','2020-01-01'),('112233445','Servico','2020-01-01');
                INSERT INTO NCM_APLICAVEL(NCMA_ID,NCMA_NCM_CD,NCMA_CLTR_ID,NCMA_INICIO_VIGENCIA,NCMA_FIM_VIGENCIA) VALUES(1,'12',100,'2026-01-01','2026-12-31'),(2,'88',100,'2024-01-01','2024-12-31');
                INSERT INTO EXCECAO_NCM_APLICAVEL(ENCM_ID,ENCM_NCM_CD,ENCM_NCMA_ID,ENCM_INICIO_VIGENCIA,ENCM_FIM_VIGENCIA) VALUES(1,'1234',1,'2026-01-01','2026-12-31'),(2,'88',2,'2026-01-01','2026-12-31');
                INSERT INTO NBS_APLICAVEL(NBSA_ID,NBSA_NBS_CD,NBSA_CLTR_ID,NBSA_INICIO_VIGENCIA,NBSA_FIM_VIGENCIA) VALUES(1,'11',100,'2026-01-01','2026-12-31');
                INSERT INTO EXCECAO_NBS_APLICAVEL(ENBS_ID,ENBS_NBS_CD,ENBS_NBSA_ID,ENBS_INICIO_VIGENCIA,ENBS_FIM_VIGENCIA) VALUES(1,'1122',1,'2026-01-01','2026-12-31');
                INSERT INTO ALIQUOTA_AD_VALOREM(AADV_ID,AADV_VALOR,AADV_TBTO_ID,AADV_CLTR_ID,AADV_INICIO_VIGENCIA,AADV_FIM_VIGENCIA) VALUES(1,2,1,NULL,'2026-01-01','2026-12-31'),(2,0,1,NULL,'2026-01-01','2026-12-31'),(3,3.5,2,100,'2026-01-01','2026-12-31'),(4,4,1,100,'2026-01-01','2026-12-31');
                INSERT INTO ALIQUOTA_AD_VALOREM_PRODUTO(AAVP_ID,AAVP_NCM_CD,AAVP_AADV_ID,AAVP_INICIO_VIGENCIA,AAVP_FIM_VIGENCIA) VALUES(1,'12',1,'2026-01-01','2026-12-31'),(2,'1234',2,'2026-01-01','2026-12-31');
                INSERT INTO EXCECAO_AD_VALOREM_PRODUTO(EAVP_ID,EAVP_NCM_CD,EAVP_AAVP_ID,EAVP_INICIO_VIGENCIA,EAVP_FIM_VIGENCIA) VALUES(1,'123456',2,'2026-06-01','2026-06-30');
                INSERT INTO UNIDADE_MEDIDA(UNMD_ID,UNMD_SIGLA,UNMD_NOME,UNMD_DESCRICAO,UNMD_INICIO_VIGENCIA) VALUES(1,'kg','Quilograma','Quilograma','2020-01-01');
                INSERT INTO ALIQUOTA_AD_REM(AARE_ID,AARE_VALOR,AARE_UNMD_ID,AARE_TBTO_ID,AARE_INICIO_VIGENCIA) VALUES(1,1.25,1,1,'2020-01-01'),(2,0,1,1,'2020-01-01');
                INSERT INTO ALIQUOTA_AD_REM_PRODUTO(AARP_ID,AARP_NCM_CD,AARP_AARE_ID,AARP_INICIO_VIGENCIA,AARP_FIM_VIGENCIA) VALUES(1,'12',1,'2026-01-01','2026-12-31'),(2,'1234',2,'2026-01-01','2026-12-31');
                INSERT INTO EXCECAO_AD_REM_PRODUTO(EARP_ID,EARP_NCM_CD,EARP_AARP_ID,EARP_INICIO_VIGENCIA,EARP_FIM_VIGENCIA) VALUES(1,'123456',2,'2026-06-01','2026-06-30');
                INSERT INTO ALIQUOTA_AD_VALOREM_SERVICO(AAVS_ID,AAVS_NBS_CD,AAVS_AADV_ID,AAVS_INICIO_VIGENCIA,AAVS_FIM_VIGENCIA) VALUES(1,'11',4,'2026-01-01','2026-12-31');
                INSERT INTO EXCECAO_AD_VALOREM_SERVICO(EAVS_ID,EAVS_NBS_CD,EAVS_AAVS_ID,EAVS_INICIO_VIGENCIA,EAVS_FIM_VIGENCIA) VALUES(1,'1122',1,'2026-06-01','2026-06-30');
                INSERT INTO REDUTOR_COMPRA_GOVERNAMENTAL(RCGO_ID,RCGO_VALOR,RCGO_INICIO_VIGENCIA,RCGO_FIM_VIGENCIA) VALUES(1,0,'2026-01-01','2026-12-31');
                INSERT INTO TRANSFERENCIA_CBS_ENTE_GOV(TCEG_ID,TCEG_VALOR,TCEG_INICIO_VIGENCIA,TCEG_FIM_VIGENCIA) VALUES(1,0.25,'2026-01-01','2026-12-31');");
            dados = new DadosTributarios(new OfficialDatabase(path));
        }

        [Fact]
        public void LocalizaUfEMunicipioComVinculoEParametros()
        {
            Assert.Equal(43, dados.BuscarUf("rs"));
            Assert.Null(dados.BuscarUf("XX"));
            Assert.Null(dados.BuscarUf("RS' OR 1=1 --"));
            var municipio = dados.BuscarMunicipio(4314902);
            Assert.Equal("Porto Alegre", municipio.Nome); Assert.Equal(43, municipio.CodigoUf); Assert.Equal("RS", municipio.Uf);
            Assert.True(dados.MunicipioPertenceUf(4314902, "rs"));
            Assert.False(dados.MunicipioPertenceUf(4314902, "SP"));
            Assert.False(dados.MunicipioPertenceUf(9999999, "RS"));
            Assert.Null(dados.BuscarMunicipio(9999999));
        }

        [Theory]
        [InlineData("2025-12-31", false)] [InlineData("2026-01-01", true)]
        [InlineData("2026-12-31", true)] [InlineData("2027-01-01", false)]
        public void VigenciasDeCstClassificacaoETratamentoSaoInclusivas(string dia, bool esperado)
        {
            DateTime data = DateTime.ParseExact(dia, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            Assert.Equal(esperado, dados.BuscarCst("000", 2, data) != null);
            Assert.Equal(esperado, dados.BuscarClassificacao("000001", 2, data) != null);
            Assert.Equal(esperado, dados.BuscarTratamentoClassificacao(100, data) != null);
            Assert.Equal(esperado, dados.BuscarAliquotaReferencia(2, data) != null);
            Assert.Equal(esperado, dados.BuscarPercentualReducao(100, 2, data) != null);
        }

        [Fact]
        public void ConsultaIndicadoresEExpressoesSemSubstituirNulos()
        {
            var cst = dados.BuscarCst("000", 2, Inicio);
            Assert.True(cst.IbsCbs); Assert.True(cst.Reducao); Assert.False(cst.Monofasia);
            Assert.Null(dados.BuscarCst("000", 3, Inicio));
            var classificacao = dados.BuscarClassificacao("000001", 2, Inicio);
            Assert.Equal(100, classificacao.Id); Assert.Equal("NCM", classificacao.Nomenclatura);
            Assert.Equal("000", classificacao.Cst); Assert.True(classificacao.MonofasiaPadrao); Assert.True(classificacao.Reducao);
            Assert.Null(dados.BuscarClassificacao("000001", 3, Inicio));
            var vinculo = dados.BuscarTratamentoClassificacao(100, Fim);
            Assert.Equal(200, vinculo.IdTratamento); Assert.False(vinculo.ExigeDesoneracao);
            var tratamento = dados.BuscarTratamento(200);
            Assert.Equal("baseCalculo*aliquotaEfetiva", tratamento.ExpressaoTributoCalculado);
            Assert.Null(tratamento.ExpressaoValorDiferimento); Assert.True(tratamento.PossuiReducao);
            Assert.Null(tratamento.FimVigencia); Assert.Null(dados.BuscarTratamento(999));
        }

        [Fact]
        public void AliquotasEReducaoDiferenciamAusenciaDeZero()
        {
            // SQLite REAL stores binary64; SQLite 3.55 exposes this text for the stored value.
            Assert.Equal("8.8123456789012309", dados.BuscarAliquotaReferencia(2, Inicio).ToString());
            Assert.Equal(0, dados.BuscarAliquotaReferencia(3, Inicio).CompareTo(ExactDecimal.Zero));
            Assert.Null(dados.BuscarAliquotaReferencia(1, Inicio));
            var estadual = dados.BuscarAliquotaPadrao(2, 43, null, Inicio);
            Assert.Equal(1, estadual.IdPadrao); Assert.Equal("ACRESCIMO", estadual.FormaAplicacao);
            Assert.Equal(0, estadual.Padrao.CompareTo(ExactDecimal.Parse("0.125")));
            var municipal = dados.BuscarAliquotaPadrao(2, 43, 4314902, Fim);
            Assert.Equal(2, municipal.IdPadrao); Assert.Equal(0, municipal.Padrao.CompareTo(ExactDecimal.Zero));
            var semPadrao = dados.BuscarAliquotaPadrao(2, 35, null, Inicio);
            Assert.NotNull(semPadrao); Assert.NotNull(semPadrao.Referencia); Assert.Null(semPadrao.IdPadrao); Assert.Null(semPadrao.Padrao);
            Assert.Null(dados.BuscarAliquotaPadrao(2, 43, null, Fim.AddDays(1)));
            Assert.Equal(0, dados.BuscarPercentualReducao(100, 2, Inicio).CompareTo(ExactDecimal.Zero));
            Assert.Null(dados.BuscarPercentualReducao(100, 3, Inicio));
        }

        [Fact]
        public void DuplicidadeNaoEhTratadaComoPrimeiroRegistro()
        {
            Executar("INSERT INTO ALIQUOTA_REFERENCIA(ALRE_ID,ALRE_VALOR,ALRE_INICIO_VIGENCIA,ALRE_TBTO_ID) VALUES(9,1,'2026-01-01',2)");
            Assert.Throws<InvalidOperationException>(() => dados.BuscarAliquotaReferencia(2, Inicio));
        }

        [Theory]
        [InlineData("2025-12-31", false)] [InlineData("2026-01-01", true)]
        [InlineData("2026-12-31", true)] [InlineData("2027-01-01", false)]
        public void ConsultasComplementaresRespeitamVigencia(string dia, bool vigente)
        {
            var data = DateTime.ParseExact(dia, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            Assert.Equal(vigente, dados.BuscarTipoDocumento(55, data) != null);
            Assert.Equal(vigente, dados.DocumentoVinculadoClassificacao(1, 100, data));
            Assert.Equal(vigente, dados.TemNcm(100, data));
            Assert.Equal(vigente, dados.TemNbs(100, data));
            Assert.Equal(vigente, dados.TemNcmAplicavel("12345678", 100, data));
            Assert.Equal(vigente, dados.TemNbsAplicavel("112233445", 100, data));
            Assert.Equal(vigente, dados.BuscarAdValoremNcm("12345678", 1, data) != null);
            Assert.Equal(vigente, dados.BuscarAdRemNcm("12345678", 1, data) != null);
            Assert.Equal(vigente, dados.BuscarAdValoremNbs("112233445", 1, 100, data) != null);
            Assert.Equal(vigente, dados.BuscarAdValoremClassificacao(2, 100, data) != null);
            Assert.Equal(vigente, dados.BuscarRedutorCompraGovernamental(data) != null);
            Assert.Equal(vigente, dados.BuscarTransferenciaCbs(data) != null);
        }

        [Fact]
        public void DocumentoEAplicabilidadePreservamExcecoes()
        {
            var documento = dados.BuscarTipoDocumento(55, Inicio);
            Assert.Equal(1, documento.Id); Assert.True(documento.PermiteNcmZero); Assert.True(documento.PossuiTratamento);
            Assert.Null(dados.BuscarTipoDocumento(65, Inicio)); Assert.False(dados.DocumentoVinculadoClassificacao(2, 100, Inicio));
            Assert.True(dados.TemExcecaoNcm("12345678", 100, Inicio)); Assert.False(dados.TemNcmSemExcecao("12345678", 100, Inicio));
            Assert.True(dados.TemNcmAplicavel("12999999", 100, Inicio)); Assert.False(dados.TemExcecaoNcm("12999999", 100, Inicio));
            Assert.False(dados.TemNcmAplicavel("88999999", 100, Inicio)); Assert.True(dados.TemExcecaoNcm("88999999", 100, Inicio));
            Assert.True(dados.TemExcecaoNbs("112233445", 100, Fim)); Assert.False(dados.TemNbsSemExcecao("112233445", 100, Fim));
            Assert.False(dados.TemExcecaoNbs("119999999", 100, Fim));
            Executar("INSERT INTO NCM_APLICAVEL(NCMA_ID,NCMA_NCM_CD,NCMA_CLTR_ID,NCMA_INICIO_VIGENCIA) VALUES(3,'1234',100,'2026-01-01'); INSERT INTO NBS_APLICAVEL(NBSA_ID,NBSA_NBS_CD,NBSA_CLTR_ID,NBSA_INICIO_VIGENCIA) VALUES(2,'1122',100,'2026-01-01')");
            Assert.True(dados.TemNcmSemExcecao("12345678", 100, Inicio)); Assert.True(dados.TemNbsSemExcecao("112233445", 100, Inicio));
        }

        [Fact]
        public void AliquotasRespeitamPrefixosExcecoesEAusencia()
        {
            var junho = new DateTime(2026, 6, 15);
            Assert.Equal(0, dados.BuscarAdValoremNcm("12345678", 1, Inicio).CompareTo(ExactDecimal.Zero));
            Assert.Equal(0, dados.BuscarAdValoremNcm("12345678", 1, junho).CompareTo(ExactDecimal.Parse("2")));
            Assert.Equal(0, dados.BuscarAdRemNcm("12345678", 1, Inicio).Valor.CompareTo(ExactDecimal.Zero));
            var adRem = dados.BuscarAdRemNcm("12345678", 1, junho);
            Assert.Equal("kg", adRem.Unidade); Assert.Equal(0, adRem.Valor.CompareTo(ExactDecimal.Parse("1.25")));
            Assert.Null(dados.BuscarAdValoremNcm("12345670", 1, Inicio)); Assert.Null(dados.BuscarAdRemNcm("12345670", 1, Inicio));
            Assert.Null(dados.BuscarAdValoremNcm("12345678", 2, Inicio));
            Assert.Equal(0, dados.BuscarAdValoremNbs("112233445", 1, 100, Inicio).CompareTo(ExactDecimal.Parse("4")));
            Assert.Null(dados.BuscarAdValoremNbs("112233445", 1, 100, junho));
            Assert.Null(dados.BuscarAdValoremNbs("112233445", 1, 999, Inicio));
            Assert.Null(dados.BuscarAdValoremNbs("112233440", 1, null, Inicio));
            Assert.Equal(0, dados.BuscarAdValoremClassificacao(2, 100, Inicio).CompareTo(ExactDecimal.Parse("3.5")));
            Assert.Null(dados.BuscarAdValoremClassificacao(2, 999, Inicio));
            Assert.Equal(0, dados.BuscarRedutorCompraGovernamental(Inicio).CompareTo(ExactDecimal.Zero));
            Assert.Equal(0, dados.BuscarTransferenciaCbs(Fim).CompareTo(ExactDecimal.Parse("0.25")));
        }

        [Fact]
        public void ExcecoesDeAliquotaIncluemLimitesEAmbosOsSentidosDePrefixo()
        {
            Assert.Equal(0, dados.BuscarAdValoremNcm("12345678", 1, new DateTime(2026, 5, 31)).CompareTo(ExactDecimal.Zero));
            Assert.Equal(0, dados.BuscarAdValoremNcm("12345678", 1, new DateTime(2026, 6, 1)).CompareTo(ExactDecimal.Parse("2")));
            Assert.Equal(0, dados.BuscarAdValoremNcm("12345678", 1, new DateTime(2026, 6, 30)).CompareTo(ExactDecimal.Parse("2")));
            Assert.Equal(0, dados.BuscarAdValoremNcm("12345678", 1, new DateTime(2026, 7, 1)).CompareTo(ExactDecimal.Zero));
            Assert.Null(dados.BuscarAdValoremNbs("112233445", 1, null, new DateTime(2026, 6, 1)));
            Assert.NotNull(dados.BuscarAdValoremNbs("112233445", 1, null, new DateTime(2026, 7, 1)));
            Executar("INSERT INTO EXCECAO_AD_VALOREM_PRODUTO(EAVP_ID,EAVP_NCM_CD,EAVP_AAVP_ID,EAVP_INICIO_VIGENCIA) VALUES(2,'1',2,'2026-01-01')");
            Assert.Equal(0, dados.BuscarAdValoremNcm("12349999", 1, Inicio).CompareTo(ExactDecimal.Parse("2")));
        }

        [Fact]
        public void MultiplasAliquotasDeServicoNaoSaoEscolhidasSilenciosamente()
        {
            Executar("INSERT INTO ALIQUOTA_AD_VALOREM_SERVICO(AAVS_ID,AAVS_NBS_CD,AAVS_AADV_ID,AAVS_INICIO_VIGENCIA) VALUES(2,'1122',4,'2026-01-01')");
            Assert.Throws<InvalidOperationException>(() => dados.BuscarAdValoremNbs("112233445", 1, 100, Inicio));
        }

        [Fact]
        public void CalculaCompraConsultandoRedutorETransferenciaNoSqlite()
        {
            var service = new CalculoCbsIbsService();
            var item = new ItemOperacao { BaseCalculo = 200m };
            var tratamento = new TratamentoTributario
            {
                ExpressaoAliquota = "aliquota",
                ExpressaoAliquotaEfetiva = "aliquota*(1-pRedutorCompraGov/100)",
                ExpressaoBaseCalculo = "baseCalculoInformada",
                ExpressaoTributoCalculado = "baseCalculo*aliquotaEfetiva",
                ExpressaoTributoDevido = "tributoCalculado"
            };
            var classificacao = new ClassificacaoTributaria();
            var situacao = new SituacaoTributaria { IbsCbs = true };
            var ente = TipoEnteGovernamental.Estado;
            var cbs = service.CalcularCompraGovernamental(
                Tributo.Cbs,
                item, tratamento, classificacao, situacao, ExactDecimal.Parse("8.4"), null!, null!, ente, Inicio, dados);
            var estadual = service.CalcularCompraGovernamental(
                Tributo.IbsEstadual,
                item, tratamento, classificacao, situacao, ExactDecimal.Parse("0.1"), null!, null!, ente, Inicio, dados);
            var municipal = service.CalcularCompraGovernamental(
                Tributo.IbsMunicipal,
                item, tratamento, classificacao, situacao, ExactDecimal.Parse("0.2"), null!, null!, ente, Inicio, dados);

            service.AplicarCompraGovernamental(cbs, estadual, municipal, ente, Inicio, dados);

            Assert.Equal(8.4m, cbs.AliquotaEfetiva);
            Assert.Equal(16.8m, cbs.Valor);
            Assert.Equal(0.2m, estadual.Valor);
            Assert.Equal(0.4m, municipal.Valor);
            Assert.Throws<InvalidOperationException>(
                () => service.AplicarCompraGovernamental(cbs, estadual, municipal, ente, Fim.AddDays(1), dados));
        }

        [Fact]
        public void CalculaMonofasiaComIndicadoresEExpressoesLidosDoSqlite()
        {
            Executar(@"UPDATE SITUACAO_TRIBUTARIA SET SITR_IND_GIBSCBS = 0, SITR_IND_GIBSCBSMONO = 1 WHERE SITR_ID = 10;
                UPDATE CLASSIFICACAO_TRIBUTARIA SET CLTR_TIPO_ALIQUOTA = 'Uniforme setorial',
                    CLTR_IND_GMONOPADRAO = 1 WHERE CLTR_ID = 100;
                UPDATE TRATAMENTO_TRIBUTARIO SET TRTR_IN_POSSUI_MONOFASIA = 1,
                    TRTR_EXPRESSAO_ALIQUOTA = 'aliquotaAdRemPrincipal',
                    TRTR_EXPRESSAO_ALIQUOTA_EFETIVA = '',
                    TRTR_EXPRESSAO_BASE_CALCULO = 'quantidade',
                    TRTR_EXPRESSAO_TRIBUTO_CALCULADO = 'quantidade*aliquotaAdRemPrincipal',
                    TRTR_EXPRESSAO_TRIBUTO_DEVIDO = '' WHERE TRTR_ID = 200;");
            var service = new CalculoMonofasiaService();
            var item = new ItemOperacao { Quantidade = 10m };
            var tratamento = dados.BuscarTratamento(200);
            var classificacao = dados.BuscarClassificacao("000001", 2, Inicio);
            var situacao = dados.BuscarCst("000", 2, Inicio);
            var cbs = service.Calcular(Tributo.Cbs, item, tratamento, classificacao, situacao);
            var ibs = service.Calcular(Tributo.IbsEstadual, item, tratamento, classificacao, situacao);
            var resultado = service.Consolidar(cbs, ibs, null!);

            Assert.Equal(7.92m, resultado.TotalCbs);
            Assert.Equal(7.92m, resultado.TotalIbs);
        }

        [Fact]
        public void CalculadoraPublicaProcessaItensIsoladamenteETotaliza()
        {
            PrepararCalculadora();
            var operacao = OperacaoTeste();
            operacao.Itens.Add(new ItemOperacao { Numero = 2, Cst = "999", ClassificacaoTributaria = "000001", BaseCalculo = 100m });
            operacao.Itens.Add(ItemTeste(1));
            var calculadora = new CalculadoraRegimeRegular(path);

            var resultado = calculadora.Calcular(operacao);

            Assert.Empty(resultado.ErrosGlobais);
            Assert.Equal(EstadoItem.Calculado, resultado.Itens[0].Estado);
            Assert.Equal(EstadoItem.InconsistenciaEntrada, resultado.Itens[1].Estado);
            Assert.Equal("REG-004", resultado.Itens[1].Erros[0].Codigo);
            Assert.Equal(1.8m, resultado.Itens[0].Cbs.Valor);
            Assert.Equal(0.2m, resultado.Itens[0].IbsEstadual.Valor);
            Assert.Equal(0m, resultado.Itens[0].IbsMunicipal.Valor);
            Assert.Equal(200m, resultado.Totais.BaseCalculo);
            Assert.Equal(1.8m, resultado.Totais.Cbs);
            Assert.Null(operacao.Uf);
            Assert.Null(operacao.Itens[1].Quantidade);
            Assert.Null(operacao.Itens[1].Unidade);
        }

        [Fact]
        public void CalculadoraPublicaInterrompeErroGlobalESemItensCalculados()
        {
            PrepararCalculadora();
            var operacao = OperacaoTeste();
            operacao.Itens.Add(ItemTeste(1));
            operacao.Uf = "SP";
            var calculadora = new CalculadoraRegimeRegular(path);
            var global = calculadora.Calcular(operacao);

            Assert.Equal("REG-018", global.ErrosGlobais[0].Codigo);
            Assert.Empty(global.Itens);
            Assert.Null(global.Totais);
            operacao.Uf = "RS";
            operacao.Itens[0].BaseCalculo = null;
            var invalido = calculadora.Calcular(operacao);
            Assert.Equal("REG-025", invalido.Itens[0].Erros[0].Codigo);
            Assert.Null(invalido.Totais);
        }

        [Fact]
        public void CalculadoraPublicaAplicaIsAntesDaBaseDeCbs()
        {
            PrepararCalculadora();
            Executar(@"INSERT INTO TRIBUTO(TBTO_ID,TBTO_NOME,TBTO_SIGLA,TBTO_ENTE_FEDERATIVO,TBTO_INICIO_VIGENCIA) VALUES(1,'IS','IS','UNIÃO','2026-01-01');
                INSERT INTO TRIBUTO_SITUACAO_TRIBUTARIA(TRST_ID,TRST_SITR_ID,TRST_TBTO_ID,TRST_INICIO_VIGENCIA) VALUES(2,10,1,'2026-01-01');
                INSERT INTO CLASSIFICACAO_TRIBUTARIA(CLTR_ID,CLTR_CD,CLTR_DESCRICAO,CLTR_MEMORIA_CALCULO,CLTR_SITR_ID,CLTR_TIPO_ALIQUOTA,CLTR_INICIO_VIGENCIA)
                    VALUES(101,'000002','IS','',10,'Fixa','2026-01-01');
                INSERT INTO TRATAMENTO_TRIBUTARIO(TRTR_ID,TRTR_DESCRICAO,TRTR_EXPRESSAO_BASE_CALCULO,TRTR_EXPRESSAO_TRIBUTO_CALCULADO,TRTR_EXPRESSAO_TRIBUTO_DEVIDO,TRTR_IN_INCOMPATIVEL_COM_SUSPENSAO,TRTR_IN_EXIGE_GRUPO_DESONERACAO,TRTR_IN_POSSUI_PERCENTUAL_REDUCAO,TRTR_IN_POSSUI_AJUSTE,TRTR_IN_POSSUI_REDUTOR,TRTR_INICIO_VIGENCIA)
                    VALUES(201,'IS','baseCalculoInformada','baseCalculo*aliquotaAdValorem+quantidade*aliquotaAdRem','tributoCalculado',0,0,0,0,0,'2026-01-01');
                INSERT INTO TRATAMENTO_CLASSIFICACAO(TRCL_ID,TRCL_CLTR_ID,TRCL_TRTR_ID,TRCL_INICIO_VIGENCIA) VALUES(2,101,201,'2026-01-01');
                DELETE FROM ALIQUOTA_AD_REM_PRODUTO;
                UPDATE ALIQUOTA_AD_VALOREM SET AADV_VALOR = 5.27 WHERE AADV_ID = 2;");
            var operacao = OperacaoTeste();
            ItemOperacao item = ItemTeste(1);
            item.Ncm = "12345678";
            item.ImpostoSeletivo = new ImpostoSeletivoInput { Cst = "000", ClassificacaoTributaria = "000002", BaseCalculo = 200m };
            operacao.Itens.Add(item);

            var resultado = new CalculadoraRegimeRegular(path).Calcular(operacao);

            Assert.Equal(EstadoItem.Calculado, resultado.Itens[0].Estado);
            Assert.Equal(10.54m, resultado.Itens[0].ImpostoSeletivo.Valor);
            Assert.Equal(210.54m, resultado.Itens[0].Cbs.BaseCalculo);
            Assert.Equal(10.54m, resultado.Totais.ImpostoSeletivo);
        }

        [Fact]
        public void CalculadoraPublicaAplicaReducaoEDiferimento()
        {
            PrepararCalculadora();
            Executar(@"UPDATE TRATAMENTO_TRIBUTARIO SET TRTR_IN_POSSUI_PERCENTUAL_REDUCAO = 1,
                    TRTR_EXPRESSAO_ALIQUOTA_EFETIVA = 'aliquota*(1-percentualReducao)',
                    TRTR_EXPRESSAO_PERCENTUAL_DIFERIMENTO = '0.5',
                    TRTR_EXPRESSAO_VALOR_DIFERIMENTO = 'tributoCalculado*percentualDiferimento' WHERE TRTR_ID = 200;
                UPDATE PERCENTUAL_REDUCAO SET PERE_VALOR = 50;
                INSERT INTO PERCENTUAL_REDUCAO(PERE_ID,PERE_CLTR_ID,PERE_TBTO_ID,PERE_VALOR,PERE_INICIO_VIGENCIA) VALUES
                    (2,100,3,50,'2026-01-01'),(3,100,4,50,'2026-01-01');");
            var operacao = OperacaoTeste();
            operacao.Itens.Add(ItemTeste(1));

            var resultado = new CalculadoraRegimeRegular(path).Calcular(operacao);

            Assert.Equal(EstadoItem.Calculado, resultado.Itens[0].Estado);
            Assert.Equal(50m, resultado.Itens[0].Cbs.PercentualReducao);
            Assert.Equal(0.45m, resultado.Itens[0].Cbs.ValorDiferimento);
            Assert.Equal(0.45m, resultado.Itens[0].Cbs.Valor);
        }

        [Fact]
        public void CalculadoraPublicaUsaNominaisEm2027EReportaSimulacao()
        {
            PrepararCalculadora();
            Executar(@"UPDATE SITUACAO_TRIBUTARIA SET SITR_FIM_VIGENCIA = NULL;
                UPDATE TRIBUTO_SITUACAO_TRIBUTARIA SET TRST_FIM_VIGENCIA = NULL;
                UPDATE CLASSIFICACAO_TRIBUTARIA SET CLTR_FIM_VIGENCIA = NULL;
                UPDATE TRATAMENTO_CLASSIFICACAO SET TRCL_FIM_VIGENCIA = NULL;");
            var operacao = OperacaoTeste();
            operacao.DataFatoGerador = new DateTime(2027, 1, 1);
            var item = ItemTeste(1);
            item.AliquotasNominais = new AliquotasNominais { Cbs = 8.4m, IbsEstadual = 0.1m, IbsMunicipal = 0m };
            operacao.Itens.Add(item);

            var resultado = new CalculadoraRegimeRegular(path).Calcular(operacao);

            Assert.Equal(EstadoItem.CalculoSimulado, resultado.Itens[0].Estado);
            Assert.Equal(16.8m, resultado.Totais.Cbs);
            Assert.NotEmpty(resultado.Avisos);
        }

        [Fact]
        public void CalculadoraPublicaCalculaSuspensaoECompraGovernamental()
        {
            PrepararCalculadora();
            Executar(@"UPDATE TRATAMENTO_TRIBUTARIO SET TRTR_IN_EXIGE_GRUPO_DESONERACAO = 1 WHERE TRTR_ID = 200;
                INSERT INTO CLASSIFICACAO_TRIBUTARIA(CLTR_ID,CLTR_CD,CLTR_DESCRICAO,CLTR_MEMORIA_CALCULO,CLTR_SITR_ID,CLTR_TIPO_ALIQUOTA,CLTR_INICIO_VIGENCIA)
                    VALUES(101,'000002','Regular','',10,'Padrão','2026-01-01');
                INSERT INTO TRATAMENTO_TRIBUTARIO(TRTR_ID,TRTR_DESCRICAO,TRTR_EXPRESSAO_ALIQUOTA,TRTR_EXPRESSAO_ALIQUOTA_EFETIVA,TRTR_EXPRESSAO_BASE_CALCULO,TRTR_EXPRESSAO_TRIBUTO_CALCULADO,TRTR_EXPRESSAO_TRIBUTO_DEVIDO,TRTR_IN_INCOMPATIVEL_COM_SUSPENSAO,TRTR_IN_EXIGE_GRUPO_DESONERACAO,TRTR_IN_POSSUI_PERCENTUAL_REDUCAO,TRTR_IN_POSSUI_AJUSTE,TRTR_IN_POSSUI_REDUTOR,TRTR_INICIO_VIGENCIA)
                    VALUES(201,'Regular','aliquota','aliquota*(1-pRedutorCompraGov/100)','baseCalculoInformada-impostoSeletivoInformado+impostoSeletivoCalculado','baseCalculo*aliquotaEfetiva','tributoCalculado',0,0,0,0,0,'2026-01-01');
                INSERT INTO TRATAMENTO_CLASSIFICACAO(TRCL_ID,TRCL_CLTR_ID,TRCL_TRTR_ID,TRCL_INICIO_VIGENCIA) VALUES(2,101,201,'2026-01-01');");
            var operacao = OperacaoTeste();
            operacao.CompraGovernamental = new CompraGovernamental { TipoEnte = TipoEnteGovernamental.Estado };
            var item = ItemTeste(1);
            item.TributacaoRegular = new TributacaoRegularInput { Cst = "000", ClassificacaoTributaria = "000002" };
            operacao.Itens.Add(item);

            var resultado = new CalculadoraRegimeRegular(path).Calcular(operacao);

            Assert.Equal(EstadoItem.Calculado, resultado.Itens[0].Estado);
            Assert.Equal(0m, resultado.Itens[0].Cbs.Valor);
            Assert.Equal(1.8m, resultado.Itens[0].Cbs.TributacaoRegular.Valor);
            Assert.Equal(0m, resultado.Itens[0].Cbs.CompraGovernamental.Valor);
        }

        [Fact]
        public void CalculadoraPublicaSeparaTotaisMonofasicos()
        {
            PrepararCalculadora();
            Executar(@"UPDATE SITUACAO_TRIBUTARIA SET SITR_IND_GIBSCBS = 0, SITR_IND_GIBSCBSMONO = 1;
                UPDATE CLASSIFICACAO_TRIBUTARIA SET CLTR_TIPO_ALIQUOTA = 'Uniforme setorial', CLTR_IND_GMONOPADRAO = 1;
                UPDATE TRATAMENTO_TRIBUTARIO SET TRTR_IN_POSSUI_MONOFASIA = 1, TRTR_EXPRESSAO_ALIQUOTA = 'aliquotaAdRemPrincipal',
                    TRTR_EXPRESSAO_ALIQUOTA_EFETIVA = '', TRTR_EXPRESSAO_BASE_CALCULO = 'quantidade',
                    TRTR_EXPRESSAO_TRIBUTO_CALCULADO = 'quantidade*aliquotaAdRemPrincipal', TRTR_EXPRESSAO_TRIBUTO_DEVIDO = '' WHERE TRTR_ID = 200;");
            var operacao = OperacaoTeste();
            var item = ItemTeste(1);
            item.Quantidade = 10m;
            operacao.Itens.Add(item);

            var resultado = new CalculadoraRegimeRegular(path).Calcular(operacao);

            Assert.Equal(EstadoItem.Calculado, resultado.Itens[0].Estado);
            Assert.Null(resultado.Itens[0].Cbs);
            Assert.Equal(7.92m, resultado.Totais.CbsMonofasica);
            Assert.Equal(7.92m, resultado.Totais.IbsMonofasico);
            Assert.Null(resultado.Totais.Cbs);
            Assert.NotEmpty(resultado.Avisos);
        }

        [Theory]
        [InlineData("ACRESCIMO", "1.15")]
        [InlineData("DECRESCIMO", "0.65")]
        [InlineData("SUBSTITUICAO", "0.25")]
        public void CalculadoraPublicaAplicaFormaDaAliquotaPadrao(string forma, string esperado)
        {
            PrepararCalculadora();
            Executar("INSERT INTO ALIQUOTA_PADRAO(ALPA_ID,ALPA_VALOR,ALPA_ALRE_ID,ALPA_FORMA_APLICACAO,ALPA_INICIO_VIGENCIA) VALUES(9,0.25,1,'" + forma + "','2026-01-01')");
            var operacao = OperacaoTeste();
            operacao.Itens.Add(ItemTeste(1));

            var resultado = new CalculadoraRegimeRegular(path).Calcular(operacao);

            Assert.Equal(EstadoItem.Calculado, resultado.Itens[0].Estado);
            Assert.Equal(decimal.Parse(esperado, CultureInfo.InvariantCulture), resultado.Itens[0].Cbs.Aliquota);
        }

        [Fact]
        public void CalculadoraPublicaIdentificaComponentesNaoSuportados()
        {
            PrepararCalculadora();
            var operacao = OperacaoTeste();
            var item = ItemTeste(1);
            item.ComponentesBaseCalculo = new ComponentesBaseCalculo { VFrete = 0m };
            operacao.Itens.Add(item);

            var resultado = new CalculadoraRegimeRegular(path).Calcular(operacao);

            Assert.Equal(EstadoItem.NaoImplementado, resultado.Itens[0].Estado);
            Assert.Null(resultado.Totais);
        }

        [Fact]
        public void CalculadoraPublicaTotalizaDoisItensCalculados()
        {
            PrepararCalculadora();
            var operacao = OperacaoTeste();
            operacao.Itens.Add(ItemTeste(2));
            operacao.Itens.Add(ItemTeste(1));

            var resultado = new CalculadoraRegimeRegular(path).Calcular(operacao);

            Assert.Equal(1, resultado.Itens[0].Numero);
            Assert.Equal(2, resultado.Itens[1].Numero);
            Assert.Equal(400m, resultado.Totais.BaseCalculo);
            Assert.Equal(3.6m, resultado.Totais.Cbs);
            Assert.Equal(0.4m, resultado.Totais.Ibs);
        }

        [Fact]
        public void CalculadoraPublicaRedistribuiCompraGovernamentalEm2027()
        {
            PrepararCalculadora();
            Executar(@"UPDATE SITUACAO_TRIBUTARIA SET SITR_FIM_VIGENCIA = NULL;
                UPDATE TRIBUTO_SITUACAO_TRIBUTARIA SET TRST_FIM_VIGENCIA = NULL;
                UPDATE CLASSIFICACAO_TRIBUTARIA SET CLTR_FIM_VIGENCIA = NULL;
                UPDATE TRATAMENTO_CLASSIFICACAO SET TRCL_FIM_VIGENCIA = NULL;
                UPDATE REDUTOR_COMPRA_GOVERNAMENTAL SET RCGO_FIM_VIGENCIA = NULL, RCGO_VALOR = 25;
                UPDATE TRANSFERENCIA_CBS_ENTE_GOV SET TCEG_FIM_VIGENCIA = NULL, TCEG_VALOR = 40;");
            var operacao = OperacaoTeste();
            operacao.DataFatoGerador = new DateTime(2027, 1, 1);
            operacao.CompraGovernamental = new CompraGovernamental { TipoEnte = TipoEnteGovernamental.Estado };
            var item = ItemTeste(1);
            item.AliquotasNominais = new AliquotasNominais { Cbs = 8.4m, IbsEstadual = 0.1m, IbsMunicipal = 0.2m };
            operacao.Itens.Add(item);

            var resultado = new CalculadoraRegimeRegular(path).Calcular(operacao);

            Assert.Equal(EstadoItem.CalculoSimulado, resultado.Itens[0].Estado);
            Assert.Equal(3.78m, resultado.Itens[0].Cbs.AliquotaEfetiva);
            Assert.Equal(2.745m, resultado.Itens[0].IbsEstadual.AliquotaEfetiva);
            Assert.Equal(0m, resultado.Itens[0].IbsMunicipal.AliquotaEfetiva);
        }

        private void PrepararCalculadora()
        {
            Executar(@"DELETE FROM NCM_APLICAVEL;
                DELETE FROM NBS_APLICAVEL;
                UPDATE CLASSIFICACAO_TRIBUTARIA SET CLTR_IND_GMONOPADRAO = 0, CLTR_TIPO_ALIQUOTA = 'Padrão';
                UPDATE TRATAMENTO_TRIBUTARIO SET TRTR_IN_POSSUI_PERCENTUAL_REDUCAO = 0,
                    TRTR_EXPRESSAO_ALIQUOTA = 'aliquota', TRTR_EXPRESSAO_ALIQUOTA_EFETIVA = 'aliquota*(1-pRedutorCompraGov/100)',
                    TRTR_EXPRESSAO_BASE_CALCULO = 'baseCalculoInformada-impostoSeletivoInformado+impostoSeletivoCalculado',
                    TRTR_EXPRESSAO_TRIBUTO_CALCULADO = 'baseCalculo*aliquotaEfetiva', TRTR_EXPRESSAO_TRIBUTO_DEVIDO = 'tributoCalculado'
                    WHERE TRTR_ID = 200;
                UPDATE ALIQUOTA_REFERENCIA SET ALRE_VALOR = 0.9 WHERE ALRE_ID = 1;
                UPDATE ALIQUOTA_REFERENCIA SET ALRE_VALOR = 0.1 WHERE ALRE_ID = 2;
                DELETE FROM ALIQUOTA_PADRAO;
                INSERT INTO ALIQUOTA_REFERENCIA(ALRE_ID,ALRE_VALOR,ALRE_INICIO_VIGENCIA,ALRE_TBTO_ID) VALUES(3,0,'2026-01-01',4);");
        }

        private static Operacao OperacaoTeste()
        {
            return new Operacao { Municipio = 4314902, DataFatoGerador = new DateTime(2026, 1, 1) };
        }

        private static ItemOperacao ItemTeste(int numero)
        {
            return new ItemOperacao { Numero = numero, Cst = "000", ClassificacaoTributaria = "000001", BaseCalculo = 200m };
        }

        private void Executar(string sql)
        {
            int result = sqlite3_open_v2(Encoding.UTF8.GetBytes(path + "\0"), out var db, 6, IntPtr.Zero);
            try
            {
                Assert.Equal(0, result);
                int codigo = sqlite3_exec(db, Encoding.UTF8.GetBytes("PRAGMA foreign_keys=OFF;" + sql + "\0"), IntPtr.Zero, IntPtr.Zero, out var erro);
                string mensagem = erro == IntPtr.Zero ? "" : Marshal.PtrToStringUTF8(erro) ?? "";
                if (erro != IntPtr.Zero) sqlite3_free(erro);
                Assert.True(codigo == 0, mensagem);
            }
            finally { sqlite3_close_v2(db); }
        }
        [DllImport("rtc_sqlite3", CallingConvention = CallingConvention.Cdecl)] private static extern int sqlite3_open_v2(byte[] file, out IntPtr db, int flags, IntPtr vfs);
        [DllImport("rtc_sqlite3", CallingConvention = CallingConvention.Cdecl)] private static extern int sqlite3_exec(IntPtr db, byte[] sql, IntPtr callback, IntPtr context, out IntPtr error);
        [DllImport("rtc_sqlite3", CallingConvention = CallingConvention.Cdecl)] private static extern void sqlite3_free(IntPtr pointer);
        [DllImport("rtc_sqlite3", CallingConvention = CallingConvention.Cdecl)] private static extern int sqlite3_close_v2(IntPtr db);
        public void Dispose() { Directory.Delete(directory, true); }
    }
}
