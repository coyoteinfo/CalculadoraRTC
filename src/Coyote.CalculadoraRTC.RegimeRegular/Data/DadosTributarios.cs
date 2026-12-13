// Consultas adaptadas dos repositórios da Receita Federal do Brasil, MIT (2026).
using System;
using System.Collections.Generic;
using System.Globalization;
using Coyote.CalculadoraRTC.Core.Data;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Data
{
    internal sealed class DadosTributarios
    {
        private readonly OfficialDatabase database;
        internal DadosTributarios(OfficialDatabase database) { this.database = database ?? throw new ArgumentNullException("database"); }

        internal long? BuscarUf(string sigla)
        {
            var r = Unica("SELECT UF_CD FROM UF WHERE UF_SIGLA = UPPER(?1)", sigla);
            return r == null ? (long?)null : Long(r[0]);
        }

        internal MunicipioTributario BuscarMunicipio(long codigo)
        {
            var r = Unica(@"SELECT m.MUNI_CD, m.MUNI_NOME, u.UF_CD, u.UF_SIGLA
                FROM MUNICIPIO m JOIN UF u ON u.UF_CD = m.MUNI_UF_CD WHERE m.MUNI_CD = ?1", codigo);
            return r == null ? null : new MunicipioTributario { Codigo = Long(r[0]).Value, Nome = r[1], CodigoUf = Long(r[2]).Value, Uf = r[3] };
        }

        internal bool MunicipioPertenceUf(long codigo, string sigla)
        {
            var r = Unica(@"SELECT EXISTS(SELECT 1 FROM MUNICIPIO m JOIN UF u ON u.UF_CD = m.MUNI_UF_CD
                WHERE m.MUNI_CD = ?1 AND LOWER(u.UF_SIGLA) = LOWER(?2))", codigo, sigla);
            return r[0] == "1";
        }

        internal SituacaoTributaria BuscarCst(string cst, long tributo, DateTime data)
        {
            var r = Unica(@"SELECT s.SITR_ID, s.SITR_CD, s.SITR_DESCRICAO, s.SITR_IND_GIBSCBS,
                s.SITR_IND_GIBSCBSMONO, s.SITR_IND_GRED, s.SITR_IND_GDIF, s.SITR_IND_GTRANSFCRED,
                s.SITR_IND_GCREDPRESIBSZFM, s.SITR_IND_GAJUSTECOMPET
                FROM SITUACAO_TRIBUTARIA s JOIN TRIBUTO_SITUACAO_TRIBUTARIA tst ON tst.TRST_SITR_ID = s.SITR_ID
                JOIN TRIBUTO t ON t.TBTO_ID = tst.TRST_TBTO_ID
                WHERE COALESCE(s.SITR_CD, '') = COALESCE(?1, '') AND COALESCE(t.TBTO_ID, 0) = COALESCE(?2, 0)
                  AND ?3 BETWEEN COALESCE(tst.TRST_INICIO_VIGENCIA, '') AND COALESCE(tst.TRST_FIM_VIGENCIA, ?3)
                  AND ?3 BETWEEN COALESCE(s.SITR_INICIO_VIGENCIA, '') AND COALESCE(s.SITR_FIM_VIGENCIA, ?3)
                  AND ?3 BETWEEN COALESCE(t.TBTO_INICIO_VIGENCIA, '') AND COALESCE(t.TBTO_FIM_VIGENCIA, ?3) LIMIT 1", cst, tributo, Data(data));
            return r == null ? null : new SituacaoTributaria { Id = Long(r[0]).Value, Codigo = r[1], Descricao = r[2], IbsCbs = Bool(r[3]), Monofasia = Bool(r[4]), Reducao = Bool(r[5]), Diferimento = Bool(r[6]), TransferenciaCredito = Bool(r[7]), CreditoPresumidoZfm = Bool(r[8]), AjusteCompetencia = Bool(r[9]) };
        }

        internal ClassificacaoTributaria BuscarClassificacao(string codigo, long tributo, DateTime data)
        {
            var r = Unica(@"SELECT ct.CLTR_ID, ct.CLTR_CD, ct.CLTR_NOMENCLATURA, st.SITR_CD, ct.CLTR_TIPO_ALIQUOTA,
                ct.CLTR_IND_GMONOPADRAO, ct.CLTR_IND_GMONORETEN, ct.CLTR_IND_GMONORET, ct.CLTR_IND_GMONODIF, st.SITR_IND_GRED
                FROM CLASSIFICACAO_TRIBUTARIA ct JOIN SITUACAO_TRIBUTARIA st ON ct.CLTR_SITR_ID = st.SITR_ID
                JOIN TRIBUTO_SITUACAO_TRIBUTARIA tst ON tst.TRST_SITR_ID = st.SITR_ID JOIN TRIBUTO tb ON tst.TRST_TBTO_ID = tb.TBTO_ID
                WHERE ct.CLTR_CD = ?1 AND tb.TBTO_ID = ?2
                AND ?3 BETWEEN ct.CLTR_INICIO_VIGENCIA AND COALESCE(ct.CLTR_FIM_VIGENCIA, ?3)
                AND ?3 BETWEEN st.SITR_INICIO_VIGENCIA AND COALESCE(st.SITR_FIM_VIGENCIA, ?3)
                AND ?3 BETWEEN tst.TRST_INICIO_VIGENCIA AND COALESCE(tst.TRST_FIM_VIGENCIA, ?3)
                AND ?3 BETWEEN tb.TBTO_INICIO_VIGENCIA AND COALESCE(tb.TBTO_FIM_VIGENCIA, ?3)", codigo, tributo, Data(data));
            return r == null ? null : new ClassificacaoTributaria { Id = Long(r[0]).Value, Codigo = r[1], Nomenclatura = r[2], Cst = r[3], TipoAliquota = r[4], MonofasiaPadrao = Bool(r[5]), MonofasiaRetencao = Bool(r[6]), MonofasiaRetida = Bool(r[7]), MonofasiaDiferimento = Bool(r[8]), Reducao = Bool(r[9]) };
        }

        internal VinculoTratamento BuscarTratamentoClassificacao(long classificacao, DateTime data)
        {
            var r = Unica(@"SELECT tc.TRCL_TRTR_ID, tc.TRCL_CLTR_ID, tt.TRTR_IN_INCOMPATIVEL_COM_SUSPENSAO, tt.TRTR_IN_EXIGE_GRUPO_DESONERACAO
                FROM TRATAMENTO_CLASSIFICACAO tc JOIN TRATAMENTO_TRIBUTARIO tt ON tt.TRTR_ID = tc.TRCL_TRTR_ID
                WHERE tc.TRCL_CLTR_ID = ?1 AND ?2 BETWEEN tc.TRCL_INICIO_VIGENCIA AND COALESCE(tc.TRCL_FIM_VIGENCIA, ?2)", classificacao, Data(data));
            return r == null ? null : new VinculoTratamento { IdTratamento = Long(r[0]).Value, IdClassificacao = Long(r[1]).Value, IncompativelSuspensao = Bool(r[2]), ExigeDesoneracao = Bool(r[3]) };
        }

        internal TratamentoTributario BuscarTratamento(long id)
        {
            var r = Unica(@"SELECT TRTR_ID, TRTR_DESCRICAO, TRTR_EXPRESSAO_ALIQUOTA, TRTR_EXPRESSAO_ALIQUOTA_EFETIVA,
                TRTR_EXPRESSAO_BASE_CALCULO, TRTR_EXPRESSAO_TRIBUTO_CALCULADO, TRTR_EXPRESSAO_TRIBUTO_DEVIDO,
                TRTR_EXPRESSAO_PERCENTUAL_DIFERIMENTO, TRTR_EXPRESSAO_VALOR_DIFERIMENTO,
                TRTR_IN_INCOMPATIVEL_COM_SUSPENSAO, TRTR_IN_EXIGE_GRUPO_DESONERACAO, TRTR_IN_POSSUI_PERCENTUAL_REDUCAO,
                TRTR_IN_POSSUI_AJUSTE, TRTR_IN_POSSUI_REDUTOR, TRTR_IN_POSSUI_MONOFASIA, TRTR_INICIO_VIGENCIA, TRTR_FIM_VIGENCIA
                FROM TRATAMENTO_TRIBUTARIO WHERE TRTR_ID = ?1", id);
            return r == null ? null : new TratamentoTributario { Id = Long(r[0]).Value, Descricao = r[1], ExpressaoAliquota = r[2], ExpressaoAliquotaEfetiva = r[3], ExpressaoBaseCalculo = r[4], ExpressaoTributoCalculado = r[5], ExpressaoTributoDevido = r[6], ExpressaoPercentualDiferimento = r[7], ExpressaoValorDiferimento = r[8], IncompativelSuspensao = Bool(r[9]), ExigeDesoneracao = Bool(r[10]), PossuiReducao = Bool(r[11]), PossuiAjuste = Bool(r[12]), PossuiRedutor = Bool(r[13]), PossuiMonofasia = Bool(r[14]), InicioVigencia = DataOpcional(r[15]), FimVigencia = DataOpcional(r[16]) };
        }

        internal ExactDecimal BuscarAliquotaReferencia(long tributo, DateTime data)
        {
            var r = Unica(@"SELECT ALRE_VALOR FROM ALIQUOTA_REFERENCIA WHERE ALRE_TBTO_ID = ?1
                AND ?2 BETWEEN ALRE_INICIO_VIGENCIA AND COALESCE(ALRE_FIM_VIGENCIA, ?2)", tributo, Data(data));
            return r == null ? null : Numero(r[0]);
        }

        internal AliquotaPadrao BuscarAliquotaPadrao(long tributo, long? uf, long? municipio, DateTime data)
        {
            var r = Unica(@"SELECT r.ALRE_VALOR, p.ALPA_ID, p.ALPA_VALOR, p.ALPA_FORMA_APLICACAO
                FROM ALIQUOTA_REFERENCIA r LEFT JOIN ALIQUOTA_PADRAO p ON p.ALPA_ALRE_ID = r.ALRE_ID
                AND ((?2 IS NULL AND p.ALPA_UF_CD IS NULL) OR (?2 IS NOT NULL AND p.ALPA_UF_CD = ?2))
                AND ((?3 IS NULL AND p.ALPA_MUNI_CD IS NULL) OR (?3 IS NOT NULL AND p.ALPA_MUNI_CD = ?3))
                AND ?4 BETWEEN p.ALPA_INICIO_VIGENCIA AND COALESCE(p.ALPA_FIM_VIGENCIA, ?4)
                WHERE r.ALRE_TBTO_ID = ?1 AND ?4 BETWEEN r.ALRE_INICIO_VIGENCIA AND COALESCE(r.ALRE_FIM_VIGENCIA, ?4)", tributo, uf, municipio, Data(data));
            return r == null ? null : new AliquotaPadrao { Referencia = Numero(r[0]), IdPadrao = Long(r[1]), Padrao = Numero(r[2]), FormaAplicacao = r[3] };
        }

        internal ExactDecimal BuscarPercentualReducao(long classificacao, long tributo, DateTime data)
        {
            var r = Unica(@"SELECT PERE_VALOR FROM PERCENTUAL_REDUCAO WHERE PERE_CLTR_ID = ?1 AND PERE_TBTO_ID = ?2
                AND ?3 BETWEEN PERE_INICIO_VIGENCIA AND COALESCE(PERE_FIM_VIGENCIA, ?3)", classificacao, tributo, Data(data));
            return r == null ? null : Numero(r[0]);
        }

        internal TipoDocumentoFiscal BuscarTipoDocumento(int tipo, DateTime data)
        {
            var r = Unica(@"SELECT TPDF_ID, TPDF_TIPO, TPDF_SIGLA, TPDF_DESCRICAO, TPDF_B_PERMITE_NCM_ZERO,
                TPDF_B_POSSUI_TRATAMENTO_CALCULADORA FROM TIPO_DFE WHERE TPDF_TIPO = ?1
                AND ?2 BETWEEN TPDF_INICIO_VIGENCIA AND COALESCE(TPDF_FIM_VIGENCIA, ?2)", tipo, Data(data));
            return r == null ? null : new TipoDocumentoFiscal { Id = Long(r[0]).Value, Tipo = Long(r[1]), Sigla = r[2], Descricao = r[3], PermiteNcmZero = Bool(r[4]), PossuiTratamento = Bool(r[5]) };
        }

        internal bool DocumentoVinculadoClassificacao(long documento, long classificacao, DateTime data)
        {
            return Existe(@"SELECT EXISTS(SELECT 1 FROM TIPO_DFE_CLASSIFICACAO WHERE TDCL_TPDF_ID = ?1
                AND TDCL_CLTR_ID = ?2 AND ?3 BETWEEN TDCL_INICIO_VIGENCIA AND COALESCE(TDCL_FIM_VIGENCIA, ?3))", documento, classificacao, Data(data));
        }

        internal bool TemNcm(long classificacao, DateTime data) { return TemNomenclatura("NCM", classificacao, data); }
        internal bool TemNbs(long classificacao, DateTime data) { return TemNomenclatura("NBS", classificacao, data); }
        internal bool TemNcmAplicavel(string codigo, long classificacao, DateTime data) { return TemAplicavel("NCM", codigo, classificacao, data); }
        internal bool TemNbsAplicavel(string codigo, long classificacao, DateTime data) { return TemAplicavel("NBS", codigo, classificacao, data); }
        internal bool TemExcecaoNcm(string codigo, long classificacao, DateTime data) { return TemExcecao("NCM", codigo, classificacao, data); }
        internal bool TemExcecaoNbs(string codigo, long classificacao, DateTime data) { return TemExcecao("NBS", codigo, classificacao, data); }
        internal bool TemNcmSemExcecao(string codigo, long classificacao, DateTime data) { return TemSemExcecao("NCM", codigo, classificacao, data); }
        internal bool TemNbsSemExcecao(string codigo, long classificacao, DateTime data) { return TemSemExcecao("NBS", codigo, classificacao, data); }

        private bool TemNomenclatura(string nome, long classificacao, DateTime data)
        {
            string prefixo = nome == "NCM" ? "NCMA" : "NBSA";
            return Existe("SELECT EXISTS(SELECT 1 FROM " + nome + "_APLICAVEL WHERE " + prefixo + "_CLTR_ID = ?1 AND ?2 BETWEEN " + prefixo + "_INICIO_VIGENCIA AND COALESCE(" + prefixo + "_FIM_VIGENCIA, ?2))", classificacao, Data(data));
        }

        private bool TemAplicavel(string nome, string codigo, long classificacao, DateTime data)
        {
            string p = nome == "NCM" ? "NCMA" : "NBSA";
            return Existe("SELECT EXISTS(SELECT 1 FROM " + nome + "_APLICAVEL n WHERE n." + p + "_" + nome + "_CD = SUBSTR(?1, 1, LENGTH(n." + p + "_" + nome + "_CD)) AND n." + p + "_CLTR_ID = ?2 AND ?3 BETWEEN n." + p + "_INICIO_VIGENCIA AND COALESCE(n." + p + "_FIM_VIGENCIA, ?3))", codigo, classificacao, Data(data));
        }

        private bool TemExcecao(string nome, string codigo, long classificacao, DateTime data)
        {
            string p = nome == "NCM" ? "NCMA" : "NBSA", e = nome == "NCM" ? "ENCM" : "ENBS";
            return Existe("SELECT EXISTS(SELECT 1 FROM EXCECAO_" + nome + "_APLICAVEL e JOIN " + nome + "_APLICAVEL n ON e." + e + "_" + p + "_ID = n." + p + "_ID WHERE n." + p + "_" + nome + "_CD = SUBSTR(?1, 1, LENGTH(n." + p + "_" + nome + "_CD)) AND e." + e + "_" + nome + "_CD = SUBSTR(?1, 1, LENGTH(e." + e + "_" + nome + "_CD)) AND n." + p + "_CLTR_ID = ?2 AND ?3 BETWEEN e." + e + "_INICIO_VIGENCIA AND COALESCE(e." + e + "_FIM_VIGENCIA, ?3))", codigo, classificacao, Data(data));
        }

        private bool TemSemExcecao(string nome, string codigo, long classificacao, DateTime data)
        {
            string p = nome == "NCM" ? "NCMA" : "NBSA", e = nome == "NCM" ? "ENCM" : "ENBS";
            return Existe("SELECT EXISTS(SELECT 1 FROM " + nome + "_APLICAVEL n LEFT JOIN EXCECAO_" + nome + "_APLICAVEL e ON e." + e + "_" + p + "_ID = n." + p + "_ID WHERE n." + p + "_" + nome + "_CD = SUBSTR(?1, 1, LENGTH(n." + p + "_" + nome + "_CD)) AND n." + p + "_CLTR_ID = ?2 AND ?3 BETWEEN n." + p + "_INICIO_VIGENCIA AND COALESCE(n." + p + "_FIM_VIGENCIA, ?3) AND (e." + e + "_ID IS NULL OR ?3 NOT BETWEEN e." + e + "_INICIO_VIGENCIA AND COALESCE(e." + e + "_FIM_VIGENCIA, ?3)))", codigo, classificacao, Data(data));
        }

        internal ExactDecimal BuscarAdValoremNcm(string ncm, long tributo, DateTime data)
        {
            var resultado = ConsultarAdValoremNcm(ncm, tributo, data);
            return resultado == null ? null : Numero(resultado[0]);
        }

        internal bool ExisteAdValoremNcm(string ncm, long tributo, DateTime data)
        {
            return ConsultarAdValoremNcm(ncm, tributo, data) != null;
        }

        private string[] ConsultarAdValoremNcm(string ncm, long tributo, DateTime data)
        {
            return Unica(@"SELECT v.AADV_VALOR FROM ALIQUOTA_AD_VALOREM_PRODUTO a JOIN ALIQUOTA_AD_VALOREM v ON v.AADV_ID = a.AAVP_AADV_ID
                WHERE EXISTS (SELECT 1 FROM NCM n WHERE n.NCM_CD = ?1) AND a.AAVP_NCM_CD = SUBSTR(?1,1,LENGTH(a.AAVP_NCM_CD))
                AND v.AADV_TBTO_ID = ?2 AND ?3 BETWEEN a.AAVP_INICIO_VIGENCIA AND COALESCE(a.AAVP_FIM_VIGENCIA,?3)
                AND NOT EXISTS (SELECT 1 FROM EXCECAO_AD_VALOREM_PRODUTO e WHERE e.EAVP_AAVP_ID = a.AAVP_ID
                    AND (e.EAVP_NCM_CD = SUBSTR(?1,1,LENGTH(e.EAVP_NCM_CD)) OR e.EAVP_NCM_CD = SUBSTR(a.AAVP_NCM_CD,1,LENGTH(e.EAVP_NCM_CD)))
                    AND ?3 BETWEEN e.EAVP_INICIO_VIGENCIA AND COALESCE(e.EAVP_FIM_VIGENCIA,?3))
                ORDER BY LENGTH(a.AAVP_NCM_CD) DESC LIMIT 1", ncm, tributo, Data(data));
        }

        internal AliquotaAdRem BuscarAdRemNcm(string ncm, long tributo, DateTime data)
        {
            var r = Unica(@"SELECT v.AARE_VALOR, u.UNMD_SIGLA FROM ALIQUOTA_AD_REM_PRODUTO a JOIN ALIQUOTA_AD_REM v ON v.AARE_ID = a.AARP_AARE_ID
                JOIN UNIDADE_MEDIDA u ON u.UNMD_ID = v.AARE_UNMD_ID
                WHERE EXISTS (SELECT 1 FROM NCM n WHERE n.NCM_CD = ?1) AND a.AARP_NCM_CD = SUBSTR(?1,1,LENGTH(a.AARP_NCM_CD))
                AND v.AARE_TBTO_ID = ?2 AND ?3 BETWEEN a.AARP_INICIO_VIGENCIA AND COALESCE(a.AARP_FIM_VIGENCIA,?3)
                AND NOT EXISTS (SELECT 1 FROM EXCECAO_AD_REM_PRODUTO e WHERE e.EARP_AARP_ID = a.AARP_ID
                    AND (e.EARP_NCM_CD = SUBSTR(?1,1,LENGTH(e.EARP_NCM_CD)) OR e.EARP_NCM_CD = SUBSTR(a.AARP_NCM_CD,1,LENGTH(e.EARP_NCM_CD)))
                    AND ?3 BETWEEN e.EARP_INICIO_VIGENCIA AND COALESCE(e.EARP_FIM_VIGENCIA,?3))
                ORDER BY LENGTH(a.AARP_NCM_CD) DESC LIMIT 1", ncm, tributo, Data(data));
            return r == null ? null : new AliquotaAdRem { Valor = Numero(r[0]), Unidade = r[1] };
        }

        internal ExactDecimal BuscarAdValoremNbs(string nbs, long tributo, long? classificacao, DateTime data)
        {
            var resultado = ConsultarAdValoremNbs(nbs, tributo, classificacao, data, false);
            return resultado == null ? null : Numero(resultado[0]);
        }

        internal bool ExisteAdValoremNbs(string nbs, long tributo, DateTime data)
        {
            return ConsultarAdValoremNbs(nbs, tributo, null, data, true) != null;
        }

        private string[] ConsultarAdValoremNbs(string nbs, long tributo, long? classificacao, DateTime data, bool somenteExistencia)
        {
            return Unica(@"SELECT v.AADV_VALOR FROM ALIQUOTA_AD_VALOREM_SERVICO a JOIN ALIQUOTA_AD_VALOREM v ON v.AADV_ID = a.AAVS_AADV_ID
                WHERE EXISTS (SELECT 1 FROM NBS n WHERE n.NBS_CD = ?1) AND a.AAVS_NBS_CD = SUBSTR(?1,1,LENGTH(a.AAVS_NBS_CD))
                AND v.AADV_TBTO_ID = ?2 AND (?3 IS NULL OR v.AADV_CLTR_ID = ?3)
                AND ?4 BETWEEN a.AAVS_INICIO_VIGENCIA AND COALESCE(a.AAVS_FIM_VIGENCIA,?4)
                AND NOT EXISTS (SELECT 1 FROM EXCECAO_AD_VALOREM_SERVICO e WHERE e.EAVS_AAVS_ID = a.AAVS_ID
                    AND (e.EAVS_NBS_CD = SUBSTR(?1,1,LENGTH(e.EAVS_NBS_CD)) OR e.EAVS_NBS_CD = SUBSTR(a.AAVS_NBS_CD,1,LENGTH(e.EAVS_NBS_CD)))
                    AND ?4 BETWEEN e.EAVS_INICIO_VIGENCIA AND COALESCE(e.EAVS_FIM_VIGENCIA,?4))
                ORDER BY LENGTH(a.AAVS_NBS_CD) DESC" + (somenteExistencia ? " LIMIT 1" : ""),
                nbs, tributo, classificacao, Data(data));
        }

        internal ExactDecimal BuscarAdValoremClassificacao(long tributo, long classificacao, DateTime data)
        {
            var r = Unica(@"SELECT AADV_VALOR FROM ALIQUOTA_AD_VALOREM WHERE AADV_TBTO_ID = ?1 AND AADV_CLTR_ID = ?2
                AND ?3 BETWEEN AADV_INICIO_VIGENCIA AND COALESCE(AADV_FIM_VIGENCIA,?3)", tributo, classificacao, Data(data));
            return r == null ? null : Numero(r[0]);
        }

        internal ExactDecimal BuscarRedutorCompraGovernamental(DateTime data)
        {
            var r = Unica(@"SELECT RCGO_VALOR FROM REDUTOR_COMPRA_GOVERNAMENTAL WHERE ?1 BETWEEN RCGO_INICIO_VIGENCIA AND COALESCE(RCGO_FIM_VIGENCIA,?1)", Data(data));
            return r == null ? null : Numero(r[0]);
        }

        internal ExactDecimal BuscarTransferenciaCbs(DateTime data)
        {
            var r = Unica(@"SELECT TCEG_VALOR FROM TRANSFERENCIA_CBS_ENTE_GOV WHERE ?1 BETWEEN TCEG_INICIO_VIGENCIA AND COALESCE(TCEG_FIM_VIGENCIA,?1)", Data(data));
            return r == null ? null : Numero(r[0]);
        }

        private bool Existe(string sql, params object[] parametros) { return Unica(sql, parametros)[0] == "1"; }

        private string[] Unica(string sql, params object[] parametros)
        {
            using (var conexao = database.OpenConnection())
            {
                List<string[]> linhas = conexao.Query(sql, parametros);
                if (linhas.Count > 1) throw new InvalidOperationException("A consulta retornou mais de um registro.");
                return linhas.Count == 0 ? null : linhas[0];
            }
        }
        private static string Data(DateTime value) { return value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture); }
        private static DateTime? DataOpcional(string value) { return value == null ? (DateTime?)null : DateTime.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture); }
        private static long? Long(string value) { return value == null ? (long?)null : long.Parse(value, CultureInfo.InvariantCulture); }
        private static bool? Bool(string value) { return value == null ? (bool?)null : long.Parse(value, CultureInfo.InvariantCulture) != 0; }
        private static ExactDecimal Numero(string value) { return value == null ? null : ExactDecimal.Parse(value); }
    }
}
