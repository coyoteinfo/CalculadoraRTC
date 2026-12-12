using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using Coyote.CalculadoraRTC.Core.Data;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Data;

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
                    VALUES(200,'Normal','ALIQUOTA','BASE_CALCULO','BASE_CALCULO * ALIQUOTA','TRIBUTO_CALCULADO',0,0,1,0,0,'2026-01-01');
                INSERT INTO TRATAMENTO_CLASSIFICACAO(TRCL_ID,TRCL_CLTR_ID,TRCL_TRTR_ID,TRCL_INICIO_VIGENCIA,TRCL_FIM_VIGENCIA)
                    VALUES(1,100,200,'2026-01-01','2026-12-31');
                INSERT INTO ALIQUOTA_REFERENCIA(ALRE_ID,ALRE_VALOR,ALRE_INICIO_VIGENCIA,ALRE_FIM_VIGENCIA,ALRE_TBTO_ID)
                    VALUES(1,8.81234567890123,'2026-01-01','2026-12-31',2),(2,0,'2026-01-01',NULL,3);
                INSERT INTO ALIQUOTA_PADRAO(ALPA_ID,ALPA_VALOR,ALPA_UF_CD,ALPA_MUNI_CD,ALPA_ALRE_ID,ALPA_FORMA_APLICACAO,ALPA_INICIO_VIGENCIA,ALPA_FIM_VIGENCIA)
                    VALUES(1,0.125,43,NULL,1,'ACRESCIMO','2026-01-01','2026-12-31'),(2,0,43,4314902,1,'SUBSTITUICAO','2026-01-01','2026-12-31');
                INSERT INTO PERCENTUAL_REDUCAO(PERE_ID,PERE_CLTR_ID,PERE_TBTO_ID,PERE_VALOR,PERE_INICIO_VIGENCIA,PERE_FIM_VIGENCIA)
                    VALUES(1,100,2,0,'2026-01-01','2026-12-31');");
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
            Assert.Equal("BASE_CALCULO * ALIQUOTA", tratamento.ExpressaoTributoCalculado);
            Assert.Null(tratamento.ExpressaoValorDiferimento); Assert.True(tratamento.PossuiReducao);
            Assert.Null(tratamento.FimVigencia); Assert.Null(dados.BuscarTratamento(999));
        }

        [Fact]
        public void AliquotasEReducaoDiferenciamAusenciaDeZero()
        {
            // SQLite REAL stores binary64; SQLite 3.55 exposes this text for the stored value.
            Assert.Equal("8.8123456789012309", dados.BuscarAliquotaReferencia(2, Inicio).Valor.ToString());
            Assert.Equal(0, dados.BuscarAliquotaReferencia(3, Inicio).Valor.CompareTo(ExactDecimal.Zero));
            Assert.Null(dados.BuscarAliquotaReferencia(1, Inicio));
            var estadual = dados.BuscarAliquotaPadrao(2, 43, null, Inicio);
            Assert.Equal(1, estadual.IdPadrao); Assert.Equal("ACRESCIMO", estadual.FormaAplicacao);
            Assert.Equal(0, estadual.Padrao.CompareTo(ExactDecimal.Parse("0.125")));
            var municipal = dados.BuscarAliquotaPadrao(2, 43, 4314902, Fim);
            Assert.Equal(2, municipal.IdPadrao); Assert.Equal(0, municipal.Padrao.CompareTo(ExactDecimal.Zero));
            var semPadrao = dados.BuscarAliquotaPadrao(2, 35, null, Inicio);
            Assert.NotNull(semPadrao); Assert.NotNull(semPadrao.Referencia); Assert.Null(semPadrao.IdPadrao); Assert.Null(semPadrao.Padrao);
            Assert.Null(dados.BuscarAliquotaPadrao(2, 43, null, Fim.AddDays(1)));
            Assert.Equal(0, dados.BuscarPercentualReducao(100, 2, Inicio).Valor.CompareTo(ExactDecimal.Zero));
            Assert.Null(dados.BuscarPercentualReducao(100, 3, Inicio));
        }

        [Fact]
        public void DuplicidadeNaoEhTratadaComoPrimeiroRegistro()
        {
            Executar("INSERT INTO ALIQUOTA_REFERENCIA(ALRE_ID,ALRE_VALOR,ALRE_INICIO_VIGENCIA,ALRE_TBTO_ID) VALUES(9,1,'2026-01-01',2)");
            Assert.Throws<InvalidOperationException>(() => dados.BuscarAliquotaReferencia(2, Inicio));
        }

        private void Executar(string sql)
        {
            int result = sqlite3_open_v2(Encoding.UTF8.GetBytes(path + "\0"), out var db, 6, IntPtr.Zero);
            try
            {
                Assert.Equal(0, result);
                int codigo = sqlite3_exec(db, Encoding.UTF8.GetBytes(sql + "\0"), IntPtr.Zero, IntPtr.Zero, out var erro);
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
