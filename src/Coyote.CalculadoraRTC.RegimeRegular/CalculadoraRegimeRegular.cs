using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Coyote.CalculadoraRTC.Core.Data;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Data;
using Coyote.CalculadoraRTC.RegimeRegular.Enums;
using Coyote.CalculadoraRTC.RegimeRegular.Models.Input;
using Coyote.CalculadoraRTC.RegimeRegular.Models.Output;
using Coyote.CalculadoraRTC.RegimeRegular.Services;

namespace Coyote.CalculadoraRTC.RegimeRegular
{
    public sealed class CalculadoraRegimeRegular
    {
        private readonly OfficialDatabase database;
        private readonly DadosTributarios dados;
        private readonly ValidacaoNomenclaturaService validacaoNomenclatura;
        private readonly BaseCalculoService calculoBase = new BaseCalculoService();
        private readonly CalculoCbsIbsService calculoCbsIbs = new CalculoCbsIbsService();
        private readonly CalculoImpostoSeletivoService calculoIs = new CalculoImpostoSeletivoService();
        private readonly CalculoMonofasiaService calculoMonofasia = new CalculoMonofasiaService();

        public CalculadoraRegimeRegular(string caminhoSqlite)
        {
            database = new OfficialDatabase(caminhoSqlite);
            dados = new DadosTributarios(database);
            validacaoNomenclatura = new ValidacaoNomenclaturaService(dados, database);
        }

        public ResultadoOperacao Calcular(Operacao operacao)
        {
            var resultado = new ResultadoOperacao();

            try
            {
                ValidarOperacao(operacao);
                MunicipioTributario municipio = dados.BuscarMunicipio(operacao.Municipio);

                if (municipio == null)
                {
                    throw Entrada("REG-019", "municipio", "Município não encontrado.");
                }

                string uf = operacao.Uf ?? municipio.Uf;

                if (dados.BuscarUf(uf) == null)
                {
                    throw Entrada("REG-020", "uf", "UF não encontrada.");
                }

                if (!dados.MunicipioPertenceUf(operacao.Municipio, uf))
                {
                    throw Entrada("REG-018", "municipio", "Município não pertence à UF.");
                }

                TipoDocumentoFiscal documento = null;

                if (operacao.TipoDocumento.HasValue)
                {
                    documento = dados.BuscarTipoDocumento(operacao.TipoDocumento.Value, operacao.DataFatoGerador);

                    if (documento == null)
                    {
                        throw Entrada("REG-028", "tpDoc", "Tipo de documento não encontrado ou fora de vigência.");
                    }

                    if (documento.PossuiTratamento != true)
                    {
                        throw Entrada("REG-038", "tpDoc", "Tipo de documento não tratado.");
                    }
                }

                if (operacao.DataFatoGerador.Year >= 2027)
                {
                    AdicionarAviso(resultado.Avisos, "6: Dados de cálculos simulados para fatos geradores a partir de 2027.");
                }
                else if (operacao.DataFatoGerador.Year == 2026
                    && operacao.Itens.Any(item => item != null && (item.Cst == "010" || item.Cst == "220" || item.Cst == "221")))
                {
                    AdicionarAviso(resultado.Avisos, "5: Alíquotas fictícias utilizadas na referência oficial.");
                }

                foreach (ItemOperacao item in operacao.Itens)
                {
                    resultado.Itens.Add(ProcessarItem(operacao, item, municipio, documento, resultado.Avisos));
                }

                resultado.Itens = resultado.Itens.OrderBy(item => item.Numero).ToList();
                Totalizar(resultado);
            }
            catch (ErroProcessamentoException erro)
            {
                resultado.ErrosGlobais.Add(CriarErro(erro.Codigo, erro.Campo, erro.Message));
            }
            catch (Exception erro)
            {
                resultado.ErrosGlobais.Add(CriarErro("CAL-999", null, erro.Message));
            }

            return resultado;
        }

        private static void ValidarOperacao(Operacao operacao)
        {
            if (operacao == null)
            {
                throw Entrada("VAL-001", "operacao", "Operação obrigatória.");
            }

            if (operacao.Itens == null || operacao.Itens.Count == 0)
            {
                throw Entrada("VAL-003", "itens", "Informe ao menos um item.");
            }

            if (operacao.DataFatoGerador == default(DateTime))
            {
                throw Entrada("REG-021", "dataFatoGerador", "Data do fato gerador não informada.");
            }

            if (operacao.Municipio < 0 || operacao.Municipio > 9999999)
            {
                throw Entrada("VAL-006", "municipio", "Código de município inválido.");
            }

            if (operacao.Uf != null && operacao.Uf.Length != 2)
            {
                throw Entrada("VAL-004", "uf", "A UF deve conter dois caracteres.");
            }

            if (operacao.TipoDocumento.HasValue && (operacao.TipoDocumento < 1 || operacao.TipoDocumento > 999))
            {
                throw Entrada("VAL-006", "tpDoc", "Tipo de documento inválido.");
            }

            if (operacao.CompraGovernamental != null
                && (!Enum.IsDefined(typeof(TipoEnteGovernamental), operacao.CompraGovernamental.TipoEnte)
                    || (operacao.CompraGovernamental.TipoOperacao.HasValue
                        && !Enum.IsDefined(typeof(TipoOperacaoGovernamental), operacao.CompraGovernamental.TipoOperacao.Value))))
            {
                throw Entrada("REG-024", "compraGovernamental", "Dados de compra governamental inválidos.");
            }
        }

        private ResultadoItem ProcessarItem(
            Operacao operacao,
            ItemOperacao original,
            MunicipioTributario municipio,
            TipoDocumentoFiscal documento,
            List<string> avisos)
        {
            var resultado = new ResultadoItem { Numero = original == null ? 0 : original.Numero };

            try
            {
                ValidarItem(original);
                ItemOperacao item = CopiarItem(original);
                DateTime data = operacao.DataFatoGerador.Date;
                validacaoNomenclatura.Normalizar(item, documento);

                if (!calculoBase.Calcular(item, operacao.TipoDocumento, data.Year, avisos))
                {
                    ValidarBase(item);
                }

                validacaoNomenclatura.ValidarExistencia(item, data);
                SituacaoTributaria situacao = dados.BuscarCst(item.Cst, 2, data);

                if (situacao == null)
                {
                    throw Entrada("REG-004", "cst", "Situação tributária não encontrada ou fora de vigência.");
                }

                ValidarAliquotasNominais(item, situacao, data);
                ClassificacaoTributaria classificacao = BuscarClassificacao(item.ClassificacaoTributaria, item.Cst, 2, data, documento);
                TratamentoTributario tratamento = BuscarTratamento(classificacao, data);

                if (tratamento.ExigeDesoneracao == true)
                {
                    if (item.TributacaoRegular == null)
                    {
                        throw Entrada("REG-009", "tributacaoRegular", "Tributação regular obrigatória.");
                    }

                    classificacao = BuscarClassificacao(
                        item.TributacaoRegular.ClassificacaoTributaria, item.TributacaoRegular.Cst, 2, data, documento);
                    tratamento = BuscarTratamento(classificacao, data);

                    if (tratamento.IncompativelSuspensao == true)
                    {
                        throw Entrada("REG-010", "tributacaoRegular", "Classificação incompatível com suspensão.");
                    }

                }
                else
                {
                    if (documento != null && item.TributacaoRegular != null)
                    {
                        BuscarClassificacao(
                            item.TributacaoRegular.ClassificacaoTributaria,
                            item.TributacaoRegular.Cst,
                            2,
                            data,
                            documento);
                    }

                    item.TributacaoRegular = null;
                }

                validacaoNomenclatura.Validar(item, classificacao, documento, data);
                if (situacao.Monofasia != true
                    && (tratamento.PossuiMonofasia == true || classificacao.MonofasiaPadrao == true
                        || classificacao.MonofasiaRetencao == true || classificacao.MonofasiaRetida == true
                        || classificacao.MonofasiaDiferimento == true))
                {
                    throw NaoImplementado("Tratamento monofásico sem grupo monofásico aplicável.");
                }

                resultado.ImpostoSeletivo = CalcularImpostoSeletivo(item, data, documento);
                ExactDecimal isCalculado = resultado.ImpostoSeletivo == null
                    ? null
                    : ConversaoDecimal.ParaExato(resultado.ImpostoSeletivo.Valor);

                if (situacao.Monofasia == true || tratamento.PossuiMonofasia == true)
                {
                    if (operacao.CompraGovernamental != null || item.TributacaoRegular != null)
                    {
                        throw NaoImplementado("A combinação de monofasia com compra governamental ou suspensão não está implementada.");
                    }

                    var cbs = calculoMonofasia.Calcular(Tributo.Cbs, item, tratamento, classificacao, situacao);
                    var ibs = calculoMonofasia.Calcular(Tributo.IbsEstadual, item, tratamento, classificacao, situacao);
                    resultado.Monofasia = calculoMonofasia.Consolidar(cbs, ibs, null);
                    AdicionarAviso(avisos, "A monofasia utiliza parâmetros de homologação da referência oficial.");
                }
                else if (situacao.IbsCbs == true)
                {
                    resultado.Cbs = CalcularTributo(Tributo.Cbs, item, tratamento, classificacao, situacao, municipio, data, operacao.CompraGovernamental, isCalculado);
                    resultado.IbsEstadual = CalcularTributo(Tributo.IbsEstadual, item, tratamento, classificacao, situacao, municipio, data, operacao.CompraGovernamental, isCalculado);
                    resultado.IbsMunicipal = CalcularTributo(Tributo.IbsMunicipal, item, tratamento, classificacao, situacao, municipio, data, operacao.CompraGovernamental, isCalculado);

                    if (operacao.CompraGovernamental != null)
                    {
                        calculoCbsIbs.AplicarCompraGovernamental(
                            resultado.Cbs, resultado.IbsEstadual, resultado.IbsMunicipal,
                            operacao.CompraGovernamental.TipoEnte, data, dados);
                    }
                }

                if (situacao.IbsCbs != true && situacao.Monofasia != true
                    && (tratamento.PossuiAjuste == true || tratamento.PossuiRedutor == true))
                {
                    throw NaoImplementado("Tratamento tributário ainda não implementado.");
                }

                resultado.Estado = item.AliquotasNominais == null ? EstadoItem.Calculado : EstadoItem.CalculoSimulado;

                if (resultado.Estado == EstadoItem.CalculoSimulado)
                {
                    AdicionarAviso(avisos, "O cálculo utiliza alíquotas nominais informadas pelo usuário.");
                }
            }
            catch (ErroProcessamentoException erro)
            {
                resultado.Estado = erro.Estado;
                resultado.Erros.Add(CriarErro(erro.Codigo, erro.Campo, erro.Message));
                LimparCalculo(resultado);
            }
            catch (NotSupportedException erro)
            {
                resultado.Estado = EstadoItem.NaoImplementado;
                resultado.Erros.Add(CriarErro("CAL-007", "cClassTrib", erro.Message));
                LimparCalculo(resultado);
            }
            catch (Exception erro)
            {
                resultado.Estado = EstadoItem.FalhaTecnica;
                resultado.Erros.Add(CriarErro("CAL-999", null, erro.Message));
                LimparCalculo(resultado);
            }

            return resultado;
        }

        private static void ValidarItem(ItemOperacao item)
        {
            if (item == null)
            {
                throw Entrada("VAL-001", "item", "Item obrigatório.");
            }

            if (item.Numero < 1 || item.Numero > 9999999)
            {
                throw Entrada("VAL-005", "numero", "Número do item inválido.");
            }

            ValidarCodigo(item.Cst, 3, "cst");
            ValidarCodigo(item.ClassificacaoTributaria, 6, "cClassTrib");

            ValidarDecimal(item.BaseCalculo, 13, 2, true, "baseCalculo");
            ValidarDecimal(item.Quantidade, 11, 4, false, "quantidade");

            if (item.ImpostoSeletivo != null)
            {
                ValidarDecimal(item.ImpostoSeletivo.BaseCalculo, 13, 2, true, "impostoSeletivo/baseCalculo");
                ValidarDecimal(item.ImpostoSeletivo.Quantidade, 11, 4, true, "impostoSeletivo/quantidade");
                ValidarDecimal(item.ImpostoSeletivo.ImpostoInformado, 13, 2, true, "impostoSeletivo/impostoInformado");
            }

            if (item.AliquotasNominais != null)
            {
                ValidarAliquota(item.AliquotasNominais.Cbs, "aliquotasNominais/cbs");
                ValidarAliquota(item.AliquotasNominais.IbsEstadual, "aliquotasNominais/ibsEstadual");
                ValidarAliquota(item.AliquotasNominais.IbsMunicipal, "aliquotasNominais/ibsMunicipal");
                ValidarAliquota(item.AliquotasNominais.ImpostoSeletivoAdValorem, "aliquotasNominais/impostoSeletivo/adValorem");

                if (item.AliquotasNominais.ImpostoSeletivoAdRem < 0)
                {
                    throw Entrada("VAL-007", "aliquotasNominais/impostoSeletivo/adRem", "Alíquota deve ser positiva ou zero.");
                }
            }
        }

        private static void ValidarAliquota(decimal? valor, string campo)
        {
            ValidarDecimal(valor, 3, 4, true, campo);

            if (valor > 100m)
            {
                throw Entrada("VAL-008", campo, "Alíquota não pode ser superior a 100.");
            }
        }

        private static void ValidarDecimal(decimal? valor, int inteiros, int fracao, bool positivo, string campo)
        {
            if (!valor.HasValue)
            {
                return;
            }

            if (positivo && valor.Value < 0)
            {
                throw Entrada("VAL-013", campo, "Valor deve ser positivo ou zero.");
            }

            int escala = (decimal.GetBits(valor.Value)[3] >> 16) & 255;
            decimal limite = 1m;

            for (int indice = 0; indice < inteiros; indice++)
            {
                limite *= 10m;
            }

            if (escala > fracao || valor.Value >= limite || valor.Value <= -limite)
            {
                throw Entrada("VAL-010", campo, "Quantidade de dígitos inválida.");
            }
        }

        private static void ValidarCodigo(string valor, int tamanho, string campo)
        {
            if (valor == null)
            {
                throw Entrada("VAL-001", campo, "Campo obrigatório não informado.");
            }

            if (valor.Length != tamanho)
            {
                throw Entrada("VAL-004", campo, "Tamanho de código inválido.");
            }

            if (!Regex.IsMatch(valor, "^[0-9]+$"))
            {
                throw Entrada("VAL-009", campo, "O código deve conter somente dígitos.");
            }
        }

        private static ItemOperacao CopiarItem(ItemOperacao item)
        {
            return new ItemOperacao
            {
                Numero = item.Numero,
                Ncm = item.Ncm,
                Nbs = item.Nbs,
                Cst = item.Cst,
                ClassificacaoTributaria = item.ClassificacaoTributaria,
                BaseCalculo = item.BaseCalculo,
                Quantidade = item.Quantidade ?? 1m,
                Unidade = item.Unidade ?? "UN",
                ImpostoSeletivo = item.ImpostoSeletivo == null ? null : new ImpostoSeletivoInput
                {
                    Cst = item.ImpostoSeletivo.Cst,
                    ClassificacaoTributaria = item.ImpostoSeletivo.ClassificacaoTributaria,
                    BaseCalculo = item.ImpostoSeletivo.BaseCalculo,
                    Quantidade = item.ImpostoSeletivo.Quantidade,
                    Unidade = item.ImpostoSeletivo.Unidade,
                    ImpostoInformado = item.ImpostoSeletivo.ImpostoInformado
                },
                TributacaoRegular = item.TributacaoRegular,
                AliquotasNominais = item.AliquotasNominais,
                ComponentesBaseCalculo = item.ComponentesBaseCalculo
            };
        }

        private static void ValidarBase(ItemOperacao item)
        {
            if (item.ImpostoSeletivo == null)
            {
                if (!item.BaseCalculo.HasValue)
                {
                    throw Entrada("REG-025", "baseCalculo", "Base de cálculo não informada.");
                }

                return;
            }

            decimal? baseIs = item.ImpostoSeletivo.BaseCalculo;

            if (!baseIs.HasValue)
            {
                throw Entrada("REG-023", "impostoSeletivo/baseCalculo", "Base do Imposto Seletivo obrigatória.");
            }

            if (baseIs.Value < 0 || item.ImpostoSeletivo.ImpostoInformado < 0)
            {
                throw Entrada("VAL-013", "impostoSeletivo", "Valores negativos não são permitidos.");
            }

            decimal? imposto = item.ImpostoSeletivo.ImpostoInformado;

            if (!item.BaseCalculo.HasValue)
            {
                item.BaseCalculo = baseIs.Value + (imposto ?? 0m);
            }
            else if (imposto.HasValue && item.BaseCalculo.Value != baseIs.Value + imposto.Value)
            {
                throw Entrada("REG-026", "baseCalculo", "Base incompatível com o Imposto Seletivo informado.");
            }
            else if (!imposto.HasValue && item.BaseCalculo.Value < baseIs.Value)
            {
                throw Entrada("REG-027", "baseCalculo", "Base inferior à base do Imposto Seletivo.");
            }
        }

        private static void ValidarAliquotasNominais(ItemOperacao item, SituacaoTributaria situacao, DateTime data)
        {
            AliquotasNominais aliquotas = item.AliquotasNominais;
            bool informadas = aliquotas != null && (aliquotas.Cbs.HasValue || aliquotas.IbsEstadual.HasValue
                || aliquotas.IbsMunicipal.HasValue || aliquotas.ImpostoSeletivoAdValorem.HasValue
                || aliquotas.ImpostoSeletivoAdRem.HasValue);

            if (data.Year < 2027 && informadas)
            {
                throw Entrada("REG-036", "aliquotasNominais", "Alíquotas nominais não são admitidas antes de 2027.");
            }

            if (data.Year >= 2027 && situacao.IbsCbs == true
                && (aliquotas == null || !aliquotas.Cbs.HasValue || !aliquotas.IbsEstadual.HasValue
                    || !aliquotas.IbsMunicipal.HasValue))
            {
                throw Entrada("REG-037", "aliquotasNominais", "Informe as alíquotas nominais de CBS e IBS.");
            }

            if (aliquotas != null && (aliquotas.Cbs < 0 || aliquotas.IbsEstadual < 0 || aliquotas.IbsMunicipal < 0
                || aliquotas.ImpostoSeletivoAdValorem < 0 || aliquotas.ImpostoSeletivoAdRem < 0))
            {
                throw Entrada("VAL-013", "aliquotasNominais", "Alíquotas negativas não são permitidas.");
            }
        }

        private ClassificacaoTributaria BuscarClassificacao(
            string codigo,
            string cst,
            long tributo,
            DateTime data,
            TipoDocumentoFiscal documento)
        {
            ValidarCodigo(cst, 3, "cst");
            ValidarCodigo(codigo, 6, "cClassTrib");
            ClassificacaoTributaria classificacao = dados.BuscarClassificacao(codigo, tributo, data);

            if (classificacao == null)
            {
                throw Entrada("REG-005", "cClassTrib", "Classificação tributária não encontrada ou fora de vigência.");
            }

            if (classificacao.Cst != cst)
            {
                throw Entrada("REG-006", "cClassTrib", "Classificação não vinculada à situação tributária.");
            }

            if (documento != null && !dados.DocumentoVinculadoClassificacao(documento.Id, classificacao.Id, data))
            {
                throw Entrada("REG-029", "cClassTrib", "Classificação não vinculada ao documento fiscal.");
            }

            return classificacao;
        }

        private TratamentoTributario BuscarTratamento(ClassificacaoTributaria classificacao, DateTime data)
        {
            VinculoTratamento vinculo = dados.BuscarTratamentoClassificacao(classificacao.Id, data);

            if (vinculo == null)
            {
                throw Entrada("REG-008", "cClassTrib", "Tratamento da classificação não encontrado.");
            }

            TratamentoTributario tratamento = dados.BuscarTratamento(vinculo.IdTratamento);

            if (tratamento == null)
            {
                throw Tecnico("CAL-009", "Tratamento tributário não encontrado.");
            }

            return tratamento;
        }

        private ResultadoImpostoSeletivo CalcularImpostoSeletivo(
            ItemOperacao item,
            DateTime data,
            TipoDocumentoFiscal documento)
        {
            ExactDecimal adValorem = null;
            ExactDecimal adRem = null;
            bool possuiIncidencia = false;

            if (item.ImpostoSeletivo != null && item.AliquotasNominais != null)
            {
                adValorem = ConversaoDecimal.ParaExato(item.AliquotasNominais.ImpostoSeletivoAdValorem);
                adRem = ConversaoDecimal.ParaExato(item.AliquotasNominais.ImpostoSeletivoAdRem);
            }

            if (!string.IsNullOrWhiteSpace(item.Ncm) && item.Ncm.Length == 8)
            {
                if (adValorem == null)
                {
                    adValorem = dados.BuscarAdValoremNcm(item.Ncm, 1, data);
                }

                if (adRem == null)
                {
                    AliquotaAdRem resultadoAdRem = dados.BuscarAdRemNcm(item.Ncm, 1, data);
                    possuiIncidencia = resultadoAdRem != null;
                    adRem = resultadoAdRem == null ? null : resultadoAdRem.Valor;
                }

                if (adValorem == null && adRem == null && data.Year >= 2027)
                {
                    possuiIncidencia = possuiIncidencia || dados.ExisteAdValoremNcm(item.Ncm, 1, data);
                }
            }
            else if (!string.IsNullOrWhiteSpace(item.Nbs) && item.Nbs.Length == 9)
            {
                if (adValorem == null)
                {
                    adValorem = dados.BuscarAdValoremNbs(item.Nbs, 1, null, data);

                    if (adValorem == null && data.Year >= 2027)
                    {
                        possuiIncidencia = dados.ExisteAdValoremNbs(item.Nbs, 1, data);
                    }
                }
            }

            ClassificacaoTributaria classificacao = null;

            if (item.ImpostoSeletivo != null)
            {
                ValidarCodigo(item.ImpostoSeletivo.Cst, 3, "impostoSeletivo/cst");
                ValidarCodigo(item.ImpostoSeletivo.ClassificacaoTributaria, 6, "impostoSeletivo/cClassTrib");

                if (dados.BuscarCst(item.ImpostoSeletivo.Cst, 1, data) == null)
                {
                    throw Entrada("REG-004", "impostoSeletivo/cst", "CST do Imposto Seletivo não encontrada.");
                }

                classificacao = BuscarClassificacao(
                    item.ImpostoSeletivo.ClassificacaoTributaria, item.ImpostoSeletivo.Cst, 1, data, null);
            }

            if (adValorem == null && adRem == null)
            {
                if (possuiIncidencia && item.ImpostoSeletivo == null)
                {
                    throw Entrada("REG-013", "impostoSeletivo", "Dados do Imposto Seletivo obrigatórios.");
                }

                if (possuiIncidencia)
                {
                    throw Entrada("REG-035", "aliquotasNominais/impostoSeletivo", "Alíquota do Imposto Seletivo não informada.");
                }

                return null;
            }

            if (item.ImpostoSeletivo == null)
            {
                throw Entrada("REG-013", "impostoSeletivo", "Dados do Imposto Seletivo obrigatórios.");
            }

            if (documento != null)
            {
                string sigla = Regex.Replace(documento.Sigla ?? "", "[\\s_-]", "").ToUpperInvariant();

                if (sigla != "NFE" && sigla != "NFCE")
                {
                    throw Entrada("REG-032", "impostoSeletivo", "Documento fiscal não admite Imposto Seletivo.");
                }
            }

            if (adRem != null && (!item.ImpostoSeletivo.Quantidade.HasValue
                || item.ImpostoSeletivo.Quantidade.Value <= 0 || string.IsNullOrWhiteSpace(item.ImpostoSeletivo.Unidade)))
            {
                throw Entrada("REG-023", "impostoSeletivo", "Quantidade e unidade são obrigatórias para alíquota ad rem.");
            }

            if (item.Quantidade <= 0)
            {
                throw Entrada("REG-023", "quantidade", "Quantidade do item deve ser maior que zero.");
            }

            return calculoIs.Calcular(item.ImpostoSeletivo, BuscarTratamento(classificacao, data), adValorem, adRem);
        }

        private ResultadoTributo CalcularTributo(
            Tributo tributo,
            ItemOperacao item,
            TratamentoTributario tratamento,
            ClassificacaoTributaria classificacao,
            SituacaoTributaria situacao,
            MunicipioTributario municipio,
            DateTime data,
            CompraGovernamental compra,
            ExactDecimal impostoSeletivo)
        {
            ExactDecimal aliquota = BuscarAliquota(tributo, item, classificacao, municipio, data);
            ExactDecimal reducao = tratamento.PossuiReducao == true
                ? dados.BuscarPercentualReducao(classificacao.Id, (long)tributo, data)
                : null;

            if (tratamento.PossuiReducao == true && reducao == null)
            {
                throw Tecnico("CAL-010", "Percentual de redução não encontrado.");
            }

            if (compra != null)
            {
                return calculoCbsIbs.CalcularCompraGovernamental(
                    tributo, item, tratamento, classificacao, situacao, aliquota, reducao,
                    impostoSeletivo, compra.TipoEnte, data, dados);
            }

            return calculoCbsIbs.Calcular(
                tributo, item, tratamento, classificacao, situacao, aliquota, reducao, null, impostoSeletivo);
        }

        private ExactDecimal BuscarAliquota(
            Tributo tributo,
            ItemOperacao item,
            ClassificacaoTributaria classificacao,
            MunicipioTributario municipio,
            DateTime data)
        {
            decimal? nominal = null;

            if (item.AliquotasNominais != null)
            {
                switch (tributo)
                {
                    case Tributo.Cbs:
                        nominal = item.AliquotasNominais.Cbs;
                        break;
                    case Tributo.IbsEstadual:
                        nominal = item.AliquotasNominais.IbsEstadual;
                        break;
                    case Tributo.IbsMunicipal:
                        nominal = item.AliquotasNominais.IbsMunicipal;
                        break;
                }
            }

            string tipo = classificacao.Codigo == "510001" ? "Padrão" : classificacao.TipoAliquota;

            if (tipo != "Padrão" && tipo != "Uniforme nacional (referência)" && tipo != "Uniforme setorial"
                && tipo != "Fixa" && tipo != "Sem alíquota")
            {
                throw Tecnico("CAL-006", "Tipo de alíquota não reconhecido ou não suportado.");
            }

            if (nominal.HasValue)
            {
                return ConversaoDecimal.ParaExato(nominal);
            }

            ExactDecimal valor;

            switch (tipo)
            {
                case "Padrão":
                    long? uf = tributo == Tributo.IbsEstadual ? municipio.CodigoUf : (long?)null;
                    long? codigoMunicipio = tributo == Tributo.IbsMunicipal ? municipio.Codigo : (long?)null;
                    return AplicarAliquotaPadrao(dados.BuscarAliquotaPadrao((long)tributo, uf, codigoMunicipio, data));
                case "Uniforme nacional (referência)":
                    valor = dados.BuscarAliquotaReferencia((long)tributo, data);
                    break;
                case "Uniforme setorial":
                    valor = string.IsNullOrWhiteSpace(item.Nbs)
                        ? null
                        : dados.BuscarAdValoremNbs(item.Nbs, (long)tributo, classificacao.Id, data);
                    valor = valor ?? dados.BuscarAdValoremClassificacao((long)tributo, classificacao.Id, data);
                    break;
                case "Fixa":
                    valor = dados.BuscarAdValoremClassificacao((long)tributo, classificacao.Id, data);
                    break;
                case "Sem alíquota":
                    return ExactDecimal.Zero;
                default:
                    throw Tecnico("CAL-006", "Tipo de alíquota não reconhecido ou não suportado.");
            }

            if (valor == null)
            {
                throw Tecnico("CAL-003", "Alíquota aplicável não encontrada.");
            }

            return valor;
        }

        private static ExactDecimal AplicarAliquotaPadrao(AliquotaPadrao aliquota)
        {
            if (aliquota == null || aliquota.Referencia == null)
            {
                throw Tecnico("CAL-003", "Alíquota de referência não encontrada.");
            }

            if (aliquota.Referencia.CompareTo(ExactDecimal.Zero) < 0
                || (aliquota.Padrao != null && aliquota.Padrao.CompareTo(ExactDecimal.Zero) < 0))
            {
                throw Tecnico("CAL-005", "Alíquota negativa na base de dados.");
            }

            if (aliquota.Padrao == null && aliquota.FormaAplicacao == null)
            {
                return aliquota.Referencia;
            }

            if (aliquota.Padrao == null || aliquota.FormaAplicacao == null)
            {
                throw Tecnico("CAL-002", "Alíquota padrão ou forma de aplicação ausente.");
            }

            ExactDecimal valor;

            switch (aliquota.FormaAplicacao)
            {
                case "ACRESCIMO":
                    valor = aliquota.Referencia.Add(aliquota.Padrao);
                    break;
                case "DECRESCIMO":
                    valor = aliquota.Referencia.Subtract(aliquota.Padrao);
                    break;
                case "SUBSTITUICAO":
                    valor = aliquota.Padrao;
                    break;
                default:
                    throw Tecnico("CAL-006", "Forma de aplicação da alíquota desconhecida.");
            }

            if (valor.CompareTo(ExactDecimal.Zero) < 0)
            {
                throw Tecnico("CAL-005", "Alíquota aplicável negativa.");
            }

            return valor;
        }

        private static void Totalizar(ResultadoOperacao resultado)
        {
            List<ResultadoItem> calculados = resultado.Itens
                .Where(item => item.Estado == EstadoItem.Calculado || item.Estado == EstadoItem.CalculoSimulado)
                .ToList();

            if (calculados.Count == 0)
            {
                return;
            }

            var totais = new ResultadoTotais();

            foreach (ResultadoItem item in calculados)
            {
                ResultadoTributo primeiro = item.Cbs ?? item.IbsEstadual ?? item.IbsMunicipal;
                totais.BaseCalculo = Somar(totais.BaseCalculo, primeiro == null ? null : primeiro.BaseCalculo);
                totais.Cbs = Somar(totais.Cbs, item.Cbs == null ? null : item.Cbs.Valor);
                totais.IbsEstadual = Somar(totais.IbsEstadual, item.IbsEstadual == null ? null : item.IbsEstadual.Valor);
                totais.IbsMunicipal = Somar(totais.IbsMunicipal, item.IbsMunicipal == null ? null : item.IbsMunicipal.Valor);
                totais.ImpostoSeletivo = Somar(totais.ImpostoSeletivo, item.ImpostoSeletivo == null ? null : item.ImpostoSeletivo.Valor);
                totais.CbsMonofasica = Somar(totais.CbsMonofasica, item.Monofasia == null ? (decimal?)null : item.Monofasia.TotalCbs);
                totais.IbsMonofasico = Somar(totais.IbsMonofasico, item.Monofasia == null ? (decimal?)null : item.Monofasia.TotalIbs);
            }

            if (totais.IbsEstadual.HasValue || totais.IbsMunicipal.HasValue)
            {
                totais.Ibs = (totais.IbsEstadual ?? 0m) + (totais.IbsMunicipal ?? 0m);
            }

            resultado.Totais = totais;
        }

        private static decimal? Somar(decimal? acumulado, decimal? valor)
        {
            return valor.HasValue ? (acumulado ?? 0m) + valor.Value : acumulado;
        }

        private static void LimparCalculo(ResultadoItem item)
        {
            item.Cbs = null;
            item.IbsEstadual = null;
            item.IbsMunicipal = null;
            item.ImpostoSeletivo = null;
            item.Monofasia = null;
        }

        private static void AdicionarAviso(List<string> avisos, string aviso)
        {
            if (!avisos.Contains(aviso))
            {
                avisos.Add(aviso);
            }
        }

        private static ErroCalculo CriarErro(string codigo, string campo, string mensagem)
        {
            return new ErroCalculo { Codigo = codigo, Campo = campo, Mensagem = mensagem };
        }

        private static ErroProcessamentoException Entrada(string codigo, string campo, string mensagem)
        {
            return new ErroProcessamentoException(codigo, campo, mensagem, EstadoItem.InconsistenciaEntrada);
        }

        private static ErroProcessamentoException Tecnico(string codigo, string mensagem)
        {
            return new ErroProcessamentoException(codigo, null, mensagem, EstadoItem.FalhaTecnica);
        }

        private static ErroProcessamentoException NaoImplementado(string mensagem)
        {
            return new ErroProcessamentoException("CAL-007", "cClassTrib", mensagem, EstadoItem.NaoImplementado);
        }
    }
}
