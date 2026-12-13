using System.Globalization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Enums;
using Coyote.CalculadoraRTC.RegimeRegular.Models.Input;

namespace Coyote.CalculadoraRTC.RegimeRegular.Tests
{
    public sealed partial class DadosTributariosTests
    {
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
        public void CalculadoraPublicaCalculaComponentesInformados()
        {
            PrepararCalculadora();
            var operacao = OperacaoTeste();
            var item = ItemTeste(1);
            item.ComponentesBaseCalculo = new ComponentesBaseCalculo { VProd = 200m, VFrete = 0m };
            operacao.TipoDocumento = 55;
            operacao.Itens.Add(item);

            var resultado = new CalculadoraRegimeRegular(path).Calcular(operacao);

            Assert.Equal(EstadoItem.Calculado, resultado.Itens[0].Estado);
            Assert.Equal(200m, resultado.Totais.BaseCalculo);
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

        [Theory]
        [InlineData(55)]
        [InlineData(65)]
        public void NotaFiscalAceitaNcmAplicavelERejeitaExcecao(int tipoDocumento)
        {
            PrepararCalculadora();
            Executar(@"DELETE FROM ALIQUOTA_AD_VALOREM_PRODUTO;
                DELETE FROM ALIQUOTA_AD_REM_PRODUTO;
                INSERT INTO NCM_APLICAVEL(NCMA_ID,NCMA_NCM_CD,NCMA_CLTR_ID,NCMA_INICIO_VIGENCIA) VALUES(5,'12',100,'2026-01-01');
                INSERT INTO TIPO_DFE(TPDF_ID,TPDF_TIPO,TPDF_SIGLA,TPDF_DESCRICAO,TPDF_INICIO_VIGENCIA) VALUES(2,65,'NFC-e','Nota','2026-01-01');
                INSERT INTO TIPO_DFE_CLASSIFICACAO(TDCL_ID,TDCL_CLTR_ID,TDCL_TPDF_ID,TDCL_INICIO_VIGENCIA) VALUES(2,100,2,'2026-01-01');");
            var operacao = OperacaoTeste();
            operacao.TipoDocumento = tipoDocumento;
            var item = ItemTeste(1);
            item.Ncm = "12345678";
            operacao.Itens.Add(item);
            var calculadora = new CalculadoraRegimeRegular(path);

            var permitido = calculadora.Calcular(operacao);

            Assert.Equal(EstadoItem.Calculado, permitido.Itens[0].Estado);
            Executar("INSERT INTO EXCECAO_NCM_APLICAVEL(ENCM_ID,ENCM_NCM_CD,ENCM_NCMA_ID,ENCM_INICIO_VIGENCIA) VALUES(5,'1234',5,'2026-01-01')");
            var excluido = calculadora.Calcular(operacao);
            Assert.Equal("REG-011", excluido.Itens[0].Erros[0].Codigo);
        }

        [Fact]
        public void NfseValidaNbsEIncompatibilidadeDeNcm()
        {
            PrepararCalculadora();
            Executar(@"DELETE FROM ALIQUOTA_AD_VALOREM_SERVICO;
                DELETE FROM ALIQUOTA_AD_VALOREM_PRODUTO;
                DELETE FROM ALIQUOTA_AD_REM_PRODUTO;
                INSERT INTO NBS_APLICAVEL(NBSA_ID,NBSA_NBS_CD,NBSA_CLTR_ID,NBSA_INICIO_VIGENCIA) VALUES(5,'11',100,'2026-01-01');
                INSERT INTO TIPO_DFE(TPDF_ID,TPDF_TIPO,TPDF_SIGLA,TPDF_DESCRICAO,TPDF_INICIO_VIGENCIA) VALUES(3,99,'NFS-e','Serviço','2026-01-01');
                INSERT INTO TIPO_DFE_CLASSIFICACAO(TDCL_ID,TDCL_CLTR_ID,TDCL_TPDF_ID,TDCL_INICIO_VIGENCIA) VALUES(3,100,3,'2026-01-01');");
            var operacao = OperacaoTeste();
            operacao.TipoDocumento = 99;
            var item = ItemTeste(1);
            item.Nbs = "112233445";
            operacao.Itens.Add(item);
            var calculadora = new CalculadoraRegimeRegular(path);

            Assert.Equal(EstadoItem.Calculado, calculadora.Calcular(operacao).Itens[0].Estado);
            Executar("INSERT INTO EXCECAO_NBS_APLICAVEL(ENBS_ID,ENBS_NBS_CD,ENBS_NBSA_ID,ENBS_INICIO_VIGENCIA) VALUES(5,'1122',5,'2026-01-01')");
            Assert.Equal("REG-012", calculadora.Calcular(operacao).Itens[0].Erros[0].Codigo);
            item.Nbs = null;
            item.Ncm = "12345678";
            Assert.Equal("REG-030", calculadora.Calcular(operacao).Itens[0].Erros[0].Codigo);
        }

        [Fact]
        public void DocumentoPermiteNormalizarNcmZeroSemModificarEntrada()
        {
            PrepararCalculadora();
            var operacao = OperacaoTeste();
            operacao.TipoDocumento = 55;
            var item = ItemTeste(1);
            item.Ncm = "00000000";
            operacao.Itens.Add(item);

            var resultado = new CalculadoraRegimeRegular(path).Calcular(operacao);

            Assert.Equal(EstadoItem.Calculado, resultado.Itens[0].Estado);
            Assert.Equal("00000000", item.Ncm);
        }

        [Theory]
        [InlineData("200038")]
        [InlineData("515001")]
        public void ClassificacoesEspeciaisExigemNcmNaNfe(string classificacao)
        {
            PrepararCalculadora();
            Executar("UPDATE CLASSIFICACAO_TRIBUTARIA SET CLTR_CD = '" + classificacao + "' WHERE CLTR_ID = 100");
            var operacao = OperacaoTeste();
            operacao.TipoDocumento = 55;
            var item = ItemTeste(1);
            item.ClassificacaoTributaria = classificacao;
            operacao.Itens.Add(item);

            var resultado = new CalculadoraRegimeRegular(path).Calcular(operacao);

            Assert.Equal("REG-015", resultado.Itens[0].Erros[0].Codigo);
        }

        [Fact]
        public void EntradaComQuantidadeEBaseForaDaPrecisaoEhRejeitada()
        {
            PrepararCalculadora();
            var operacao = OperacaoTeste();
            var item = ItemTeste(1);
            item.BaseCalculo = 1.001m;
            operacao.Itens.Add(item);
            var calculadora = new CalculadoraRegimeRegular(path);

            Assert.Equal("VAL-010", calculadora.Calcular(operacao).Itens[0].Erros[0].Codigo);
            item.BaseCalculo = 1m;
            item.Quantidade = 1.00001m;
            Assert.Equal("VAL-010", calculadora.Calcular(operacao).Itens[0].Erros[0].Codigo);
        }

        [Fact]
        public void PreencheBasesDeComponentesSemAlterarImpostoOriginal()
        {
            PrepararCalculadora();
            Executar(@"INSERT INTO TRIBUTO(TBTO_ID,TBTO_NOME,TBTO_SIGLA,TBTO_ENTE_FEDERATIVO,TBTO_INICIO_VIGENCIA) VALUES(1,'IS','IS','UNIÃO','2026-01-01');
                INSERT INTO TRIBUTO_SITUACAO_TRIBUTARIA(TRST_ID,TRST_SITR_ID,TRST_TBTO_ID,TRST_INICIO_VIGENCIA) VALUES(2,10,1,'2026-01-01');
                INSERT INTO CLASSIFICACAO_TRIBUTARIA(CLTR_ID,CLTR_CD,CLTR_DESCRICAO,CLTR_MEMORIA_CALCULO,CLTR_SITR_ID,CLTR_TIPO_ALIQUOTA,CLTR_INICIO_VIGENCIA)
                    VALUES(101,'000002','IS','',10,'Fixa','2026-01-01');
                INSERT INTO TRATAMENTO_TRIBUTARIO(TRTR_ID,TRTR_DESCRICAO,TRTR_EXPRESSAO_BASE_CALCULO,TRTR_EXPRESSAO_TRIBUTO_CALCULADO,TRTR_EXPRESSAO_TRIBUTO_DEVIDO,TRTR_IN_INCOMPATIVEL_COM_SUSPENSAO,TRTR_IN_EXIGE_GRUPO_DESONERACAO,TRTR_IN_POSSUI_PERCENTUAL_REDUCAO,TRTR_IN_POSSUI_AJUSTE,TRTR_IN_POSSUI_REDUTOR,TRTR_INICIO_VIGENCIA)
                    VALUES(201,'IS','baseCalculoInformada','baseCalculo*aliquotaAdValorem','tributoCalculado',0,0,0,0,0,'2026-01-01');
                INSERT INTO TRATAMENTO_CLASSIFICACAO(TRCL_ID,TRCL_CLTR_ID,TRCL_TRTR_ID,TRCL_INICIO_VIGENCIA) VALUES(2,101,201,'2026-01-01');
                DELETE FROM ALIQUOTA_AD_REM_PRODUTO;
                UPDATE ALIQUOTA_AD_VALOREM SET AADV_VALOR = 5 WHERE AADV_ID = 2;");
            var operacao = OperacaoTeste();
            operacao.TipoDocumento = 55;
            var item = ItemTeste(1);
            item.Ncm = "12345678";
            item.BaseCalculo = null;
            item.ComponentesBaseCalculo = new ComponentesBaseCalculo { VProd = 200m };
            item.ImpostoSeletivo = new ImpostoSeletivoInput { Cst = "000", ClassificacaoTributaria = "000002" };
            operacao.Itens.Add(item);

            var resultado = new CalculadoraRegimeRegular(path).Calcular(operacao);

            Assert.Equal(EstadoItem.Calculado, resultado.Itens[0].Estado);
            Assert.Equal(10m, resultado.Itens[0].ImpostoSeletivo.Valor);
            Assert.Equal(210m, resultado.Itens[0].Cbs.BaseCalculo);
            Assert.Null(item.BaseCalculo);
            Assert.Null(item.ImpostoSeletivo.BaseCalculo);
            Assert.Null(item.Quantidade);
        }

        [Fact]
        public void IncidenciaDeIsSemAliquotaEhDistintaDeAusenciaDeRegistro()
        {
            PrepararCalculadora();
            Executar(@"UPDATE SITUACAO_TRIBUTARIA SET SITR_FIM_VIGENCIA = NULL;
                UPDATE TRIBUTO_SITUACAO_TRIBUTARIA SET TRST_FIM_VIGENCIA = NULL;
                UPDATE CLASSIFICACAO_TRIBUTARIA SET CLTR_FIM_VIGENCIA = NULL;
                UPDATE TRATAMENTO_CLASSIFICACAO SET TRCL_FIM_VIGENCIA = NULL;
                UPDATE ALIQUOTA_AD_VALOREM_PRODUTO SET AAVP_FIM_VIGENCIA = NULL;
                DELETE FROM ALIQUOTA_AD_REM_PRODUTO;
                PRAGMA legacy_alter_table=ON;
                ALTER TABLE ALIQUOTA_AD_VALOREM RENAME TO ALIQUOTA_AD_VALOREM_ANTIGA;
                CREATE TABLE ALIQUOTA_AD_VALOREM (
                    AADV_ID INTEGER PRIMARY KEY, AADV_VALOR REAL, AADV_TBTO_ID INTEGER NOT NULL,
                    AADV_INICIO_VIGENCIA TEXT NOT NULL, AADV_FIM_VIGENCIA TEXT, AADV_CLTR_ID INTEGER);
                INSERT INTO ALIQUOTA_AD_VALOREM SELECT * FROM ALIQUOTA_AD_VALOREM_ANTIGA;
                DROP TABLE ALIQUOTA_AD_VALOREM_ANTIGA;
                UPDATE ALIQUOTA_AD_VALOREM SET AADV_VALOR = NULL WHERE AADV_ID IN (1,2);");
            var operacao = OperacaoTeste();
            operacao.DataFatoGerador = new DateTime(2027, 1, 1);
            var item = ItemTeste(1);
            item.Ncm = "12345678";
            item.AliquotasNominais = new AliquotasNominais { Cbs = 1m, IbsEstadual = 1m, IbsMunicipal = 1m };
            operacao.Itens.Add(item);

            var resultado = new CalculadoraRegimeRegular(path).Calcular(operacao);

            Assert.Equal("REG-013", resultado.Itens[0].Erros[0].Codigo);
            Executar(@"INSERT INTO TRIBUTO(TBTO_ID,TBTO_NOME,TBTO_SIGLA,TBTO_ENTE_FEDERATIVO,TBTO_INICIO_VIGENCIA)
                    VALUES(1,'IS','IS','UNIÃO','2026-01-01');
                INSERT INTO TRIBUTO_SITUACAO_TRIBUTARIA(TRST_ID,TRST_SITR_ID,TRST_TBTO_ID,TRST_INICIO_VIGENCIA)
                    VALUES(2,10,1,'2026-01-01');");
            item.ImpostoSeletivo = new ImpostoSeletivoInput
            {
                Cst = "000",
                ClassificacaoTributaria = "000001",
                BaseCalculo = 200m
            };

            resultado = new CalculadoraRegimeRegular(path).Calcular(operacao);

            Assert.Equal("REG-035", resultado.Itens[0].Erros[0].Codigo);
        }

        [Fact]
        public void TratamentoNaoImplementadoNaoEhIgnoradoSemGrupoIbsCbs()
        {
            PrepararCalculadora();
            Executar(@"UPDATE SITUACAO_TRIBUTARIA SET SITR_IND_GIBSCBS = 0;
                UPDATE TRATAMENTO_TRIBUTARIO SET TRTR_IN_POSSUI_AJUSTE = 1 WHERE TRTR_ID = 200;");
            var operacao = OperacaoTeste();
            operacao.Itens.Add(ItemTeste(1));

            var resultado = new CalculadoraRegimeRegular(path).Calcular(operacao);

            Assert.Equal(EstadoItem.NaoImplementado, resultado.Itens[0].Estado);
            Assert.Equal("CAL-007", resultado.Itens[0].Erros[0].Codigo);
        }

        [Fact]
        public void TratamentoMonofasicoSemGrupoNaoEhApresentadoComoCalculado()
        {
            PrepararCalculadora();
            Executar(@"UPDATE SITUACAO_TRIBUTARIA SET SITR_IND_GIBSCBS = 0, SITR_IND_GIBSCBSMONO = 0;
                UPDATE TRATAMENTO_TRIBUTARIO SET TRTR_IN_POSSUI_MONOFASIA = 1 WHERE TRTR_ID = 200;");
            var operacao = OperacaoTeste();
            operacao.Itens.Add(ItemTeste(1));

            var resultado = new CalculadoraRegimeRegular(path).Calcular(operacao);

            Assert.Equal(EstadoItem.NaoImplementado, resultado.Itens[0].Estado);
            Assert.Null(resultado.Totais);
        }

        [Theory]
        [InlineData("100", "5", "ACRESCIMO", "105")]
        [InlineData("100", "15", "DECRESCIMO", "85")]
        [InlineData("100", "25", "SUBSTITUICAO", "25")]
        [InlineData("50", "0", "ACRESCIMO", "50")]
        [InlineData("50", "0", "DECRESCIMO", "50")]
        [InlineData("12.345", "2.655", "ACRESCIMO", "15")]
        [InlineData("25.750", "5.250", "DECRESCIMO", "20.5")]
        public void AliquotaAplicavelComValoresDoTesteJava(
            string referencia, string padrao, string forma, string esperada)
        {
            PrepararCalculadora();
            Executar("UPDATE ALIQUOTA_REFERENCIA SET ALRE_VALOR = " + referencia + " WHERE ALRE_ID = 1; "
                + "INSERT INTO ALIQUOTA_PADRAO(ALPA_ID,ALPA_VALOR,ALPA_ALRE_ID,ALPA_FORMA_APLICACAO,ALPA_INICIO_VIGENCIA) "
                + "VALUES(9," + padrao + ",1,'" + forma + "','2026-01-01')");
            var operacao = OperacaoTeste();
            operacao.Itens.Add(ItemTeste(1));

            var resultado = new CalculadoraRegimeRegular(path).Calcular(operacao);

            Assert.Equal(EstadoItem.Calculado, resultado.Itens[0].Estado);
            Assert.Equal(decimal.Parse(esperada, CultureInfo.InvariantCulture), resultado.Itens[0].Cbs.Aliquota);
        }

        [Fact]
        public void ObservabilidadePreservaAusenciaDoGrupoEmImunidade()
        {
            PrepararCalculadora();
            Executar(@"UPDATE SITUACAO_TRIBUTARIA SET SITR_CD = '410', SITR_IND_GIBSCBS = 0;
                UPDATE CLASSIFICACAO_TRIBUTARIA SET CLTR_CD = '410001';");
            var operacao = OperacaoTeste();
            var item = ItemTeste(1);
            item.Cst = "410";
            item.ClassificacaoTributaria = "410001";
            operacao.Itens.Add(item);

            var resultado = new CalculadoraRegimeRegular(path).Calcular(operacao);

            Assert.Equal(EstadoItem.Calculado, resultado.Itens[0].Estado);
            Assert.Null(resultado.Itens[0].Cbs);
            Assert.Null(resultado.Itens[0].IbsEstadual);
            Assert.Null(resultado.Itens[0].IbsMunicipal);
        }

        [Fact]
        public void DivergenciaDeVisEImpostoInformadoBloqueiaBaseDeclaradaInconsistente()
        {
            PrepararCalculadora();
            Executar("UPDATE TIPO_DFE SET TPDF_FIM_VIGENCIA = NULL WHERE TPDF_TIPO = 55");
            var operacao = OperacaoTeste();
            operacao.TipoDocumento = 55;
            operacao.DataFatoGerador = new DateTime(2027, 1, 1);
            var item = ItemTeste(1);
            item.ComponentesBaseCalculo = new ComponentesBaseCalculo { VProd = 200m, VIS = 15m };
            item.ImpostoSeletivo = new ImpostoSeletivoInput { BaseCalculo = 200m, ImpostoInformado = 10m };
            operacao.Itens.Add(item);

            var resultado = new CalculadoraRegimeRegular(path).Calcular(operacao);

            Assert.Equal(EstadoItem.InconsistenciaEntrada, resultado.Itens[0].Estado);
            Assert.Equal("REG-034", resultado.Itens[0].Erros[0].Codigo);
            Assert.Null(resultado.Totais);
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

    }
}
