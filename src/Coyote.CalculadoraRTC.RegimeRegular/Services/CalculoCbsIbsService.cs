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
            ExactDecimal impostoSeletivoCalculado)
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
                || tratamento.PossuiMonofasia == true || tratamento.ExigeDesoneracao == true
                || classificacao.MonofasiaPadrao == true || classificacao.MonofasiaRetencao == true
                || classificacao.MonofasiaRetida == true || classificacao.MonofasiaDiferimento == true
                || item.TributacaoRegular != null
                || classificacao.TipoAliquota == "Alíquotas Combinadas (Ad Valorem e Ad Rem)")
            {
                throw new NotSupportedException("Tratamento tributario ainda nao suportado.");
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

            return new ResultadoTributo
            {
                BaseCalculo = ConversaoDecimal.ParaDecimal(baseCalculo),
                Aliquota = ConversaoDecimal.ParaDecimal(TaxMath.FractionToPercent(resultadoAliquota)),
                PercentualReducao = temGrupoReducao ? ConversaoDecimal.ParaDecimal(percentualReducao) : null,
                AliquotaEfetiva = temGrupoReducao
                    ? ConversaoDecimal.ParaDecimal(TaxMath.FractionToPercent(aliquotaEfetiva))
                    : null,
                PercentualDiferimento = ConversaoDecimal.ParaDecimal(TaxMath.FractionToPercent(percentualDiferimento)),
                ValorDiferimento = ConversaoDecimal.ParaDecimal(valorDiferimento),
                Valor = ConversaoDecimal.ParaDecimal(tributoDevido)
            };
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
