using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Data;
using Coyote.CalculadoraRTC.RegimeRegular.Enums;
using Coyote.CalculadoraRTC.RegimeRegular.Models.Input;
using Coyote.CalculadoraRTC.RegimeRegular.Models.Output;

namespace Coyote.CalculadoraRTC.RegimeRegular.Services
{
    internal sealed class CalculoCbsIbsService
    {
        internal ResultadoTributo Calcular(
            Tributo tributo,
            ItemOperacao item,
            TratamentoTributario tratamento,
            ClassificacaoTributaria classificacao,
            SituacaoTributaria situacao,
            ExactDecimal aliquotaAplicavel,
            ExactDecimal percentualReducao,
            ExactDecimal redutorGovernamental,
            ExactDecimal impostoSeletivoCalculado,
            TipoEnteGovernamental? enteGovernamental = null)
        {
            if (item == null)
            {
                throw new ArgumentNullException("item");
            }

            if (tratamento == null)
            {
                throw new ArgumentNullException("tratamento");
            }

            if (classificacao == null)
            {
                throw new ArgumentNullException("classificacao");
            }

            if (situacao == null)
            {
                throw new ArgumentNullException("situacao");
            }

            if (tributo != Tributo.Cbs && tributo != Tributo.IbsEstadual && tributo != Tributo.IbsMunicipal)
            {
                throw new ArgumentOutOfRangeException("tributo");
            }

            if (tratamento.PossuiAjuste == true || tratamento.PossuiRedutor == true
                || tratamento.PossuiMonofasia == true
                || classificacao.MonofasiaPadrao == true || classificacao.MonofasiaRetencao == true
                || classificacao.MonofasiaRetida == true || classificacao.MonofasiaDiferimento == true
                || classificacao.TipoAliquota == "Alíquotas Combinadas (Ad Valorem e Ad Rem)")
            {
                throw new NotSupportedException("Tratamento tributario ainda nao suportado.");
            }

            if (tratamento.ExigeDesoneracao == true && item.TributacaoRegular == null)
            {
                throw new ArgumentException("A tributacao regular e obrigatoria neste tratamento.", "item");
            }

            if (string.IsNullOrWhiteSpace(tratamento.ExpressaoBaseCalculo)
                || string.IsNullOrWhiteSpace(tratamento.ExpressaoTributoCalculado))
            {
                throw new ArgumentException("As expressoes de base e tributo calculado sao obrigatorias.", "tratamento");
            }

            ExactDecimal aliquotaNominal = ObterAliquotaNominal(tributo, item);
            ExactDecimal aliquota = TaxMath.PercentToFraction(aliquotaNominal ?? aliquotaAplicavel);
            ExactDecimal reducao = tratamento.PossuiReducao == true
                ? TaxMath.PercentToFraction(percentualReducao)
                : null;
            ExactDecimal impostoInformado = item.ImpostoSeletivo == null
                ? null
                : ConversaoDecimal.ParaExato(item.ImpostoSeletivo.ImpostoInformado);

            var variaveis = new Dictionary<string, ExactDecimal>(StringComparer.Ordinal)
            {
                { "quantidade", ConversaoDecimal.ParaExato(item.Quantidade) ?? ExactDecimal.Zero },
                { "aliquota", aliquota ?? ExactDecimal.Zero },
                { "percentualReducao", reducao ?? ExactDecimal.Zero },
                { "aliquotaPadraoOuReferencia", ExactDecimal.Zero },
                { "aliquotaReferencia", ExactDecimal.Zero },
                { "aliquotaAdValorem", ExactDecimal.Zero },
                { "aliquotaAdRem", ExactDecimal.Zero },
                { "ajuste", ExactDecimal.Zero },
                { "redutor", ExactDecimal.Zero },
                { "baseCalculoInformada", ConversaoDecimal.ParaExato(item.BaseCalculo) ?? ExactDecimal.Zero },
                { "impostoSeletivoInformado", impostoInformado ?? ExactDecimal.Zero },
                { "impostoSeletivoCalculado", impostoSeletivoCalculado ?? ExactDecimal.Zero }
            };

            var avaliador = new AvaliadorExpressaoAritmetica();
            ExactDecimal resultadoAliquota = null;

            if (aliquotaNominal != null && !ExpressaoUsaAliquota(tratamento.ExpressaoAliquota))
            {
                resultadoAliquota = aliquota;
            }
            else if (!string.IsNullOrWhiteSpace(tratamento.ExpressaoAliquota))
            {
                resultadoAliquota = avaliador.Avaliar(tratamento.ExpressaoAliquota, variaveis);
            }

            resultadoAliquota = PublicarFracao(resultadoAliquota);
            variaveis["aliquota"] = resultadoAliquota ?? ExactDecimal.Zero;
            variaveis.Add("pRedutorCompraGov", redutorGovernamental ?? ExactDecimal.Zero);
            ExactDecimal aliquotaEfetiva = null;

            if (!string.IsNullOrWhiteSpace(tratamento.ExpressaoAliquotaEfetiva))
            {
                aliquotaEfetiva = PublicarFracao(
                    avaliador.Avaliar(tratamento.ExpressaoAliquotaEfetiva, variaveis));
            }

            variaveis.Remove("pRedutorCompraGov");
            variaveis.Add("aliquotaEfetiva", aliquotaEfetiva ?? ExactDecimal.Zero);
            ExactDecimal baseCalculo = TaxMath.RoundFiscalValue(
                avaliador.Avaliar(tratamento.ExpressaoBaseCalculo, variaveis));

            if (baseCalculo.CompareTo(ExactDecimal.Zero) < 0)
            {
                baseCalculo = ExactDecimal.Zero;
            }

            variaveis.Add("baseCalculo", baseCalculo);
            ExactDecimal tributoExato = avaliador.Avaliar(tratamento.ExpressaoTributoCalculado, variaveis);
            ExactDecimal tributoCalculado = TaxMath.RoundFiscalValue(tributoExato);
            ExactDecimal tributoDevido = null;

            if (!string.IsNullOrWhiteSpace(tratamento.ExpressaoTributoDevido))
            {
                variaveis.Add("tributoCalculado", tributoCalculado);
                tributoDevido = TaxMath.RoundFiscalValue(
                    avaliador.Avaliar(tratamento.ExpressaoTributoDevido, variaveis));
                variaveis.Remove("tributoCalculado");
            }

            ExactDecimal percentualDiferimento = null;
            ExactDecimal valorDiferimento = null;

            if (!string.IsNullOrWhiteSpace(tratamento.ExpressaoPercentualDiferimento)
                && !string.IsNullOrWhiteSpace(tratamento.ExpressaoValorDiferimento))
            {
                variaveis.Add("tributoCalculado", tributoCalculado);
                percentualDiferimento = PublicarFracao(
                    avaliador.Avaliar(tratamento.ExpressaoPercentualDiferimento, variaveis));
                variaveis["tributoCalculado"] = tributoExato;
                variaveis.Add("percentualDiferimento", percentualDiferimento);
                valorDiferimento = TaxMath.RoundFiscalValue(
                    avaliador.Avaliar(tratamento.ExpressaoValorDiferimento, variaveis));
                tributoDevido = tributoCalculado.Subtract(valorDiferimento);

                if (tributoDevido.CompareTo(ExactDecimal.Zero) < 0)
                {
                    tributoDevido = ExactDecimal.Zero;
                }
            }

            if (situacao.IbsCbs != true)
            {
                return null;
            }

            bool temGrupoReducao = classificacao.Reducao == true && reducao != null && aliquotaEfetiva != null;

            var resultado = new ResultadoTributo
            {
                BaseCalculo = ConversaoDecimal.ParaDecimal(baseCalculo),
                Aliquota = ConversaoDecimal.ParaDecimal(TaxMath.FractionToPercent(resultadoAliquota)),
                PercentualReducao = temGrupoReducao ? ConversaoDecimal.ParaDecimal(percentualReducao) : null,
                AliquotaEfetiva = temGrupoReducao
                    ? ConversaoDecimal.ParaDecimal(TaxMath.FractionToPercent(aliquotaEfetiva))
                    : null,
                PercentualDiferimento = ConversaoDecimal.ParaDecimal(TaxMath.FractionToPercent(percentualDiferimento)),
                ValorDiferimento = ConversaoDecimal.ParaDecimal(valorDiferimento),
                Valor = ConversaoDecimal.ParaDecimal(tributoDevido),
                AliquotaEfetivaInterna = TaxMath.FractionToPercent(aliquotaEfetiva)
            };

            if (enteGovernamental.HasValue)
            {
                resultado.CompraGovernamental = new ResultadoCompraGovernamental
                {
                    Aliquota = ConversaoDecimal.ParaDecimal(resultado.AliquotaEfetivaInterna),
                    Valor = ConversaoDecimal.ParaDecimal(tributoDevido)
                };
            }

            if (item.TributacaoRegular != null)
            {
                ExactDecimal aliquotaRegular = resultadoAliquota ?? ExactDecimal.Zero;

                if (tratamento.PossuiReducao == true && reducao != null)
                {
                    aliquotaRegular = aliquotaRegular.Multiply(ExactDecimal.One.Subtract(reducao));
                }

                aliquotaRegular = PublicarFracao(aliquotaRegular);
                ExactDecimal valorRegular = TaxMath.RoundFiscalValue(baseCalculo.Multiply(aliquotaRegular));
                resultado.TributacaoRegular = new ResultadoTributacaoRegular
                {
                    Cst = item.TributacaoRegular.Cst,
                    ClassificacaoTributaria = item.TributacaoRegular.ClassificacaoTributaria,
                    BaseCalculo = ConversaoDecimal.ParaDecimal(baseCalculo),
                    AliquotaEfetiva = ConversaoDecimal.ParaDecimal(TaxMath.FractionToPercent(aliquotaRegular)),
                    Valor = ConversaoDecimal.ParaDecimal(valorRegular)
                };
                resultado.Aliquota = 0m;
                resultado.Valor = 0m;

                if (!enteGovernamental.HasValue)
                {
                    resultado.PercentualReducao = null;
                    resultado.AliquotaEfetiva = null;
                }
            }

            return resultado;
        }

        internal ResultadoTributo CalcularCompraGovernamental(
            Tributo tributo,
            ItemOperacao item,
            TratamentoTributario tratamento,
            ClassificacaoTributaria classificacao,
            SituacaoTributaria situacao,
            ExactDecimal aliquotaAplicavel,
            ExactDecimal percentualReducao,
            ExactDecimal impostoSeletivoCalculado,
            TipoEnteGovernamental ente,
            DateTime data,
            DadosTributarios dados)
        {
            if (dados == null)
            {
                throw new ArgumentNullException("dados");
            }

            ExactDecimal redutor = dados.BuscarRedutorCompraGovernamental(data);

            if (redutor == null)
            {
                throw new InvalidOperationException("Redutor de compra governamental nao encontrado.");
            }

            return Calcular(
                tributo,
                item,
                tratamento,
                classificacao,
                situacao,
                aliquotaAplicavel,
                percentualReducao,
                redutor,
                impostoSeletivoCalculado,
                ente);
        }

        internal void AplicarCompraGovernamental(
            ResultadoTributo cbs,
            ResultadoTributo ibsEstadual,
            ResultadoTributo ibsMunicipal,
            TipoEnteGovernamental ente,
            DateTime data,
            DadosTributarios dados)
        {
            if (dados == null)
            {
                throw new ArgumentNullException("dados");
            }

            ExactDecimal transferencia = dados.BuscarTransferenciaCbs(data);

            if (transferencia == null)
            {
                throw new InvalidOperationException("Percentual de transferencia de CBS nao encontrado.");
            }

            AplicarCompraGovernamental(cbs, ibsEstadual, ibsMunicipal, ente, data, transferencia);
        }

        internal void AplicarCompraGovernamental(
            ResultadoTributo cbs,
            ResultadoTributo ibsEstadual,
            ResultadoTributo ibsMunicipal,
            TipoEnteGovernamental ente,
            DateTime data,
            ExactDecimal transferencia)
        {
            if (cbs == null || ibsEstadual == null || ibsMunicipal == null
                || cbs.CompraGovernamental == null || ibsEstadual.CompraGovernamental == null
                || ibsMunicipal.CompraGovernamental == null)
            {
                throw new InvalidOperationException("Os tres tributos devem possuir compra governamental.");
            }

            if (transferencia == null)
            {
                throw new ArgumentNullException("transferencia");
            }

            if (!Enum.IsDefined(typeof(TipoEnteGovernamental), ente))
            {
                throw new ArgumentOutOfRangeException("ente");
            }

            ExactDecimal baseCalculo = ConversaoDecimal.ParaExato(cbs.BaseCalculo);
            ExactDecimal aliquotaCbs = cbs.AliquotaEfetivaInterna;
            ExactDecimal aliquotaEstadual = ibsEstadual.AliquotaEfetivaInterna;
            ExactDecimal aliquotaMunicipal = ibsMunicipal.AliquotaEfetivaInterna;

            if (baseCalculo == null || aliquotaCbs == null || aliquotaEstadual == null || aliquotaMunicipal == null)
            {
                throw new InvalidOperationException("Base e aliquotas efetivas sao obrigatorias.");
            }

            ExactDecimal valorCbs = ConversaoDecimal.ParaExato(cbs.CompraGovernamental.Valor);
            ExactDecimal valorEstadual = ConversaoDecimal.ParaExato(ibsEstadual.CompraGovernamental.Valor);
            ExactDecimal valorMunicipal = ConversaoDecimal.ParaExato(ibsMunicipal.CompraGovernamental.Valor);

            if (data.Date >= new DateTime(2027, 1, 1))
            {
                ExactDecimal soma = aliquotaCbs.Add(aliquotaEstadual).Add(aliquotaMunicipal);

                if (ente == TipoEnteGovernamental.Uniao)
                {
                    aliquotaCbs = soma;
                    aliquotaEstadual = ExactDecimal.Zero;
                    aliquotaMunicipal = ExactDecimal.Zero;
                }
                else
                {
                    ExactDecimal parcelaTransferida = aliquotaCbs.Multiply(TaxMath.PercentToFraction(transferencia));
                    aliquotaCbs = TaxMath.RoundPublishedRate(aliquotaCbs.Subtract(parcelaTransferida));
                    ExactDecimal aliquotaRecebedora = soma.Subtract(aliquotaCbs);
                    bool estado = ente == TipoEnteGovernamental.Estado || ente == TipoEnteGovernamental.DistritoFederal;
                    aliquotaEstadual = estado ? aliquotaRecebedora : ExactDecimal.Zero;
                    aliquotaMunicipal = estado ? ExactDecimal.Zero : aliquotaRecebedora;
                }

                valorCbs = ValorPelaAliquota(baseCalculo, aliquotaCbs);
                valorEstadual = ValorPelaAliquota(baseCalculo, aliquotaEstadual);
                valorMunicipal = ValorPelaAliquota(baseCalculo, aliquotaMunicipal);
            }

            AplicarImpactoCompra(cbs, aliquotaCbs, valorCbs, baseCalculo);
            AplicarImpactoCompra(ibsEstadual, aliquotaEstadual, valorEstadual, baseCalculo);
            AplicarImpactoCompra(ibsMunicipal, aliquotaMunicipal, valorMunicipal, baseCalculo);

            if (cbs.TributacaoRegular != null || ibsEstadual.TributacaoRegular != null
                || ibsMunicipal.TributacaoRegular != null)
            {
                ZerarCompra(cbs.CompraGovernamental);
                ZerarCompra(ibsEstadual.CompraGovernamental);
                ZerarCompra(ibsMunicipal.CompraGovernamental);
            }
        }

        private static void AplicarImpactoCompra(
            ResultadoTributo tributo,
            ExactDecimal aliquota,
            ExactDecimal valor,
            ExactDecimal baseCalculo)
        {
            if (tributo.PercentualReducao == null)
            {
                tributo.PercentualReducao = 0m;
            }

            if (tributo.TributacaoRegular != null)
            {
                tributo.PercentualReducao = 0m;
                tributo.AliquotaEfetiva = 0m;
                tributo.Valor = 0m;
                tributo.TributacaoRegular.AliquotaEfetiva = ConversaoDecimal.ParaDecimal(aliquota);
                tributo.TributacaoRegular.Valor = ConversaoDecimal.ParaDecimal(valor);
                return;
            }

            tributo.AliquotaEfetiva = ConversaoDecimal.ParaDecimal(aliquota);

            if (!tributo.PercentualDiferimento.HasValue)
            {
                tributo.Valor = ConversaoDecimal.ParaDecimal(valor);
                return;
            }

            ExactDecimal tributoExato = baseCalculo.Multiply(TaxMath.PercentToFraction(aliquota));
            ExactDecimal bruto = TaxMath.RoundFiscalValue(tributoExato);
            ExactDecimal percentual = ConversaoDecimal.ParaExato(tributo.PercentualDiferimento);
            ExactDecimal diferimento = TaxMath.RoundFiscalValue(tributoExato.Multiply(TaxMath.PercentToFraction(percentual)));
            ExactDecimal devido = bruto.Subtract(diferimento);

            if (devido.CompareTo(ExactDecimal.Zero) < 0)
            {
                devido = ExactDecimal.Zero;
            }

            tributo.ValorDiferimento = ConversaoDecimal.ParaDecimal(diferimento);
            tributo.Valor = ConversaoDecimal.ParaDecimal(devido);
        }

        private static ExactDecimal ValorPelaAliquota(ExactDecimal baseCalculo, ExactDecimal aliquota)
        {
            return TaxMath.RoundFiscalValue(baseCalculo.Multiply(TaxMath.PercentToFraction(aliquota)));
        }

        private static void ZerarCompra(ResultadoCompraGovernamental compra)
        {
            compra.Aliquota = 0m;
            compra.Valor = 0m;
        }

        private static ExactDecimal PublicarFracao(ExactDecimal fracao)
        {
            return TaxMath.PercentToFraction(TaxMath.RoundPublishedRate(TaxMath.FractionToPercent(fracao)));
        }

        private static bool ExpressaoUsaAliquota(string expressao)
        {
            return !string.IsNullOrWhiteSpace(expressao) && Regex.IsMatch(expressao, @"\baliquota\b");
        }

        private static ExactDecimal ObterAliquotaNominal(Tributo tributo, ItemOperacao item)
        {
            if (item.AliquotasNominais == null)
            {
                return null;
            }

            switch (tributo)
            {
                case Tributo.Cbs:
                    return ConversaoDecimal.ParaExato(item.AliquotasNominais.Cbs);
                case Tributo.IbsEstadual:
                    return ConversaoDecimal.ParaExato(item.AliquotasNominais.IbsEstadual);
                case Tributo.IbsMunicipal:
                    return ConversaoDecimal.ParaExato(item.AliquotasNominais.IbsMunicipal);
                default:
                    throw new ArgumentOutOfRangeException("tributo");
            }
        }
    }
}
