using System;
using System.Text.RegularExpressions;
using Coyote.CalculadoraRTC.Core.Data;
using Coyote.CalculadoraRTC.RegimeRegular.Data;
using Coyote.CalculadoraRTC.RegimeRegular.Enums;
using Coyote.CalculadoraRTC.RegimeRegular.Models.Input;

namespace Coyote.CalculadoraRTC.RegimeRegular.Services
{
    internal sealed class ValidacaoNomenclaturaService
    {
        private readonly DadosTributarios dados;
        private readonly OfficialDatabase database;

        internal ValidacaoNomenclaturaService(DadosTributarios dados, OfficialDatabase database)
        {
            this.dados = dados;
            this.database = database;
        }

        internal void Normalizar(ItemOperacao item, TipoDocumentoFiscal documento)
        {
            if (documento != null && documento.PermiteNcmZero == true
                && (item.Ncm == "00" || item.Ncm == "00000000"))
            {
                item.Ncm = null;
            }
        }

        internal void ValidarExistencia(ItemOperacao item, DateTime data)
        {
            bool ncmInformado = !string.IsNullOrWhiteSpace(item.Ncm);
            bool nbsInformada = !string.IsNullOrWhiteSpace(item.Nbs);

            if (ncmInformado && nbsInformada)
            {
                throw Erro("REG-001", null, "NCM e NBS não podem ser informadas simultaneamente.");
            }

            if (ncmInformado && !database.NcmExists(item.Ncm, data))
            {
                throw Erro("REG-002", "ncm", "NCM não encontrada ou fora de vigência.");
            }

            if (nbsInformada && !database.NbsExists(item.Nbs, data))
            {
                throw Erro("REG-003", "nbs", "NBS não encontrada ou fora de vigência.");
            }
        }

        internal void Validar(ItemOperacao item, ClassificacaoTributaria classificacao, TipoDocumentoFiscal documento, DateTime data)
        {
            bool temNcm = dados.TemNcm(classificacao.Id, data);
            bool temNbs = dados.TemNbs(classificacao.Id, data);
            bool ncmInformado = !string.IsNullOrWhiteSpace(item.Ncm);
            bool nbsInformada = !string.IsNullOrWhiteSpace(item.Nbs);

            if (documento == null)
            {
                if (!nbsInformada)
                {
                    ValidarNcm(item.Ncm, classificacao.Id, data, temNcm);
                }

                if (!ncmInformado)
                {
                    ValidarNbs(item.Nbs, classificacao.Id, data, temNbs);
                }

                return;
            }

            string sigla = Regex.Replace(documento.Sigla ?? "", "[\\s_-]", "").ToUpperInvariant();
            string[] siglasConhecidas =
            {
                "NFEABI", "NFE", "NFCE", "CTE", "CTEOS", "CTESIMPLIFICADO", "BPE", "BPETA", "BPETM",
                "NF3E", "NFSE", "NFSEVIA", "NFCOM", "DERE", "DIR", "DUIMP", "NFAG", "NFGAS"
            };

            if (Array.IndexOf(siglasConhecidas, sigla) < 0)
            {
                throw new ErroProcessamentoException("CAL-999", null, "Sigla de documento fiscal não reconhecida.", EstadoItem.FalhaTecnica);
            }

            bool notaMercadoria = sigla == "NFE" || sigla == "NFCE";
            bool notaServico = sigla == "NFSE";
            bool especial = classificacao.Codigo == "200038" || classificacao.Codigo == "515001";
            bool exigeNcm = especial ? notaMercadoria : notaMercadoria && temNcm || notaServico && temNcm && !temNbs;
            bool exigeNbs = especial ? notaServico : notaServico && temNbs && !temNcm;
            bool misto = !especial && notaServico && temNcm && temNbs;

            if (exigeNcm)
            {
                if (nbsInformada)
                {
                    throw Erro("REG-030", null, "NBS incompatível com o documento e a classificação.");
                }

                ExigirNcm(item.Ncm);
                ValidarNcm(item.Ncm, classificacao.Id, data, temNcm);
                return;
            }

            if (exigeNbs)
            {
                if (ncmInformado)
                {
                    throw Erro("REG-030", null, "NCM incompatível com o documento e a classificação.");
                }

                ExigirNbs(item.Nbs);
                ValidarNbs(item.Nbs, classificacao.Id, data, temNbs);
                return;
            }

            if (misto && !ncmInformado && !nbsInformada)
            {
                throw Erro("REG-033", null, "Informe NCM ou NBS para esta classificação.");
            }

            if (misto)
            {
                if (ncmInformado)
                {
                    ExigirNcm(item.Ncm);
                    ValidarNcm(item.Ncm, classificacao.Id, data, temNcm);
                }
                else
                {
                    ExigirNbs(item.Nbs);
                    ValidarNbs(item.Nbs, classificacao.Id, data, temNbs);
                }

                return;
            }

            if ((notaServico && ncmInformado) || (notaMercadoria && nbsInformada))
            {
                throw Erro("REG-030", null, "Nomenclatura incompatível com o documento fiscal.");
            }

            if (!notaMercadoria && !notaServico)
            {
                if (ncmInformado)
                {
                    ValidarNcm(item.Ncm, classificacao.Id, data, temNcm);
                }
                else if (nbsInformada)
                {
                    ValidarNbs(item.Nbs, classificacao.Id, data, temNbs);
                }
            }
        }

        private void ValidarNcm(string codigo, long classificacao, DateTime data, bool temAnexo)
        {
            if (!temAnexo)
            {
                return;
            }

            ExigirNcm(codigo);

            if (!dados.TemNcmAplicavel(codigo, classificacao, data)
                || (dados.TemExcecaoNcm(codigo, classificacao, data)
                    && !dados.TemNcmSemExcecao(codigo, classificacao, data)))
            {
                throw Erro("REG-011", "ncm", "NCM não vinculada à classificação tributária.");
            }
        }

        private void ValidarNbs(string codigo, long classificacao, DateTime data, bool temAnexo)
        {
            if (!temAnexo)
            {
                return;
            }

            ExigirNbs(codigo);

            if (!dados.TemNbsAplicavel(codigo, classificacao, data)
                || (dados.TemExcecaoNbs(codigo, classificacao, data)
                    && !dados.TemNbsSemExcecao(codigo, classificacao, data)))
            {
                throw Erro("REG-012", "nbs", "NBS não vinculada à classificação tributária.");
            }
        }

        private static void ExigirNcm(string codigo)
        {
            if (codigo == null || codigo.Length != 8)
            {
                throw Erro("REG-015", "ncm", "NCM completo não informado.");
            }
        }

        private static void ExigirNbs(string codigo)
        {
            if (codigo == null || codigo.Length != 9)
            {
                throw Erro("REG-016", "nbs", "NBS completa não informada.");
            }
        }

        private static ErroProcessamentoException Erro(string codigo, string campo, string mensagem)
        {
            return new ErroProcessamentoException(codigo, campo, mensagem, EstadoItem.InconsistenciaEntrada);
        }
    }
}
