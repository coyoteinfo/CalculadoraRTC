using System;
using System.Collections.Generic;
using System.Globalization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Data;
using Coyote.CalculadoraRTC.RegimeRegular.Enums;
using Coyote.CalculadoraRTC.RegimeRegular.Models.Input;
using Coyote.CalculadoraRTC.RegimeRegular.Models.Output;

namespace Coyote.CalculadoraRTC.RegimeRegular.Services
{
    internal sealed class CalculoMonofasiaService
    {
        internal ResultadoMonofasicoInterno Calcular(
            Tributo tributo,
            ItemOperacao item,
            TratamentoTributario tratamento,
            ClassificacaoTributaria classificacao,
            SituacaoTributaria situacao)
        {
            if (item == null || tratamento == null || classificacao == null || situacao == null)
            {
                throw new ArgumentNullException("Dados obrigatorios para o calculo monofasico.");
            }

            if (tributo != Tributo.Cbs && tributo != Tributo.IbsEstadual && tributo != Tributo.IbsMunicipal)
            {
                throw new ArgumentOutOfRangeException("tributo");
            }

            if (situacao.Monofasia != true)
            {
                return null;
            }

            if (tratamento.PossuiMonofasia != true || classificacao.TipoAliquota != "Uniforme setorial")
            {
                throw new NotSupportedException("Tratamento monofasico nao suportado.");
            }

            if (tratamento.PossuiAjuste == true || tratamento.PossuiRedutor == true
                || item.TributacaoRegular != null)
            {
                throw new NotSupportedException("Combinacao de tratamento monofasico nao suportada.");
            }

            if (string.IsNullOrWhiteSpace(tratamento.ExpressaoBaseCalculo)
                || string.IsNullOrWhiteSpace(tratamento.ExpressaoTributoCalculado))
            {
                throw new ArgumentException("As expressoes de base e tributo calculado sao obrigatorias.");
            }

            ExactDecimal quantidade = ConversaoDecimal.ParaExato(item.Quantidade);
            ExactDecimal percentualBio = TaxMath.PercentToFraction(ParametrosMonofasiaReferencia.PercentualBio);
            ExactDecimal percentualDiferimento = TaxMath.PercentToFraction(
                ParametrosMonofasiaReferencia.PercentualDiferimento);
            var variaveis = new Dictionary<string, ExactDecimal>(StringComparer.Ordinal)
            {
                { "quantidade", quantidade ?? ExactDecimal.Zero },
                { "aliquota", ExactDecimal.Zero },
                { "aliquotaEfetiva", ExactDecimal.Zero },
                { "percentualReducao", ExactDecimal.Zero },
                { "aliquotaPadraoOuReferencia", ExactDecimal.Zero },
                { "aliquotaReferencia", ExactDecimal.Zero },
                { "aliquotaAdValorem", ExactDecimal.Zero },
                { "aliquotaAdRem", ExactDecimal.Zero },
                { "ajuste", ExactDecimal.Zero },
                { "redutor", ExactDecimal.Zero },
                { "baseCalculoInformada", ConversaoDecimal.ParaExato(item.BaseCalculo) ?? ExactDecimal.Zero },
                { "impostoSeletivoInformado", ExactDecimal.Zero },
                { "impostoSeletivoCalculado", ExactDecimal.Zero },
                { "aliquotaAdRemPrincipal", ParametrosMonofasiaReferencia.Gasolina },
                { "aliquotaAdRemSecundaria", ParametrosMonofasiaReferencia.Etanol },
                { "variacaoPontoPercentual", ParametrosMonofasiaReferencia.VariacaoEtanol },
                { "pBio", percentualBio },
                { "percentualDiferimento", percentualDiferimento }
            };

            var avaliador = new AvaliadorExpressaoAritmetica();
            ExactDecimal aliquota = AvaliarOpcional(avaliador, tratamento.ExpressaoAliquota, variaveis);
            variaveis["aliquota"] = aliquota ?? ExactDecimal.Zero;
            ExactDecimal aliquotaEfetiva = AvaliarOpcional(avaliador, tratamento.ExpressaoAliquotaEfetiva, variaveis);
            variaveis["aliquotaEfetiva"] = aliquotaEfetiva ?? ExactDecimal.Zero;
            ExactDecimal baseCalculo = avaliador.Avaliar(tratamento.ExpressaoBaseCalculo, variaveis);

            if (baseCalculo.CompareTo(ExactDecimal.Zero) < 0)
            {
                baseCalculo = ExactDecimal.Zero;
            }

            variaveis.Add("baseCalculo", baseCalculo);
            ExactDecimal tributoExato = avaliador.Avaliar(tratamento.ExpressaoTributoCalculado, variaveis);
            ExactDecimal tributoCalculado = TaxMath.RoundFiscalValue(tributoExato);
            variaveis.Add("tributoCalculado", tributoCalculado);
            ExactDecimal tributoDevido = AvaliarOpcional(avaliador, tratamento.ExpressaoTributoDevido, variaveis);
            tributoDevido = TaxMath.RoundFiscalValue(tributoDevido);

            if (!string.IsNullOrWhiteSpace(tratamento.ExpressaoPercentualDiferimento)
                && !string.IsNullOrWhiteSpace(tratamento.ExpressaoValorDiferimento))
            {
                ExactDecimal diferimento = avaliador.Avaliar(tratamento.ExpressaoPercentualDiferimento, variaveis);
                diferimento = TaxMath.PercentToFraction(TaxMath.RoundPublishedRate(TaxMath.FractionToPercent(diferimento)));
                variaveis["percentualDiferimento"] = diferimento;
                variaveis["tributoCalculado"] = tributoExato;
                ExactDecimal valorDiferido = TaxMath.RoundFiscalValue(
                    avaliador.Avaliar(tratamento.ExpressaoValorDiferimento, variaveis));
                tributoDevido = tributoCalculado.Subtract(valorDiferido);

                if (tributoDevido.CompareTo(ExactDecimal.Zero) < 0)
                {
                    tributoDevido = ExactDecimal.Zero;
                }
            }

            var resultado = new ResultadoMonofasicoInterno();

            if (classificacao.MonofasiaPadrao == true)
            {
                ExactDecimal quantidadePadrao = quantidade;
                ExactDecimal aliquotaPadrao = aliquota;

                if (classificacao.MonofasiaRetida == true)
                {
                    quantidadePadrao = TaxMath.PercentToFraction(
                        ExigirQuantidade(quantidade).Multiply(ParametrosMonofasiaReferencia.VariacaoEtanol));
                    aliquotaPadrao = aliquotaEfetiva;
                }

                resultado.Padrao = CriarEtapa(quantidadePadrao, aliquotaPadrao, tributoCalculado);
            }

            if (classificacao.MonofasiaRetencao == true)
            {
                ExactDecimal fator = TaxMath.Divide(percentualBio, ExactDecimal.One.Subtract(percentualBio));
                resultado.Retencao = CriarEtapa(ExigirQuantidade(quantidade).Multiply(fator), aliquotaEfetiva, tributoDevido);
            }

            if (classificacao.MonofasiaRetida == true)
            {
                resultado.RetidoAnteriormente = CriarEtapa(quantidade, aliquota, tributoDevido);
            }

            if (classificacao.MonofasiaDiferimento == true)
            {
                if (tributoDevido == null)
                {
                    throw new InvalidOperationException("Tributo devido obrigatorio no diferimento monofasico.");
                }

                resultado.ValorDiferimento = tributoCalculado.Subtract(tributoDevido);
                resultado.PercentualDiferimento = TaxMath.RoundPublishedRate(TaxMath.FractionToPercent(
                    TaxMath.Divide(resultado.ValorDiferimento, tributoCalculado)));
            }

            return resultado;
        }

        internal ResultadoMonofasia Consolidar(
            ResultadoMonofasicoInterno cbs,
            ResultadoMonofasicoInterno ibsEstadual,
            ResultadoMonofasicoInterno ibsMunicipal)
        {
            EtapaMonofasicaInterna padraoIbs = ibsEstadual == null ? null : ibsEstadual.Padrao;
            EtapaMonofasicaInterna retencaoIbs = ibsEstadual == null ? null : ibsEstadual.Retencao;
            EtapaMonofasicaInterna retidoIbs = ibsEstadual == null ? null : ibsEstadual.RetidoAnteriormente;
            bool temDiferimentoIbs = ibsEstadual != null && ibsEstadual.ValorDiferimento != null;

            var resultado = new ResultadoMonofasia
            {
                Padrao = ConsolidarEtapa(cbs == null ? null : cbs.Padrao, padraoIbs),
                Retencao = ConsolidarEtapa(cbs == null ? null : cbs.Retencao, retencaoIbs),
                RetidoAnteriormente = ConsolidarEtapa(cbs == null ? null : cbs.RetidoAnteriormente, retidoIbs),
                Diferimento = temDiferimentoIbs ? new ResultadoDiferimentoMonofasico
                {
                    PercentualCbs = Numero(cbs == null ? null : cbs.PercentualDiferimento) ?? 0m,
                    ValorCbs = Numero(cbs == null ? null : cbs.ValorDiferimento) ?? 0m,
                    PercentualIbs = Numero(ibsEstadual.PercentualDiferimento),
                    ValorIbs = Numero(ibsEstadual.ValorDiferimento)
                } : null
            };

            if (resultado.Padrao == null && resultado.Retencao == null
                && resultado.RetidoAnteriormente == null && resultado.Diferimento == null)
            {
                return null;
            }

            resultado.TotalCbs = Total(resultado.Padrao, resultado.Retencao, resultado.Diferimento, true);
            resultado.TotalIbs = Total(resultado.Padrao, resultado.Retencao, resultado.Diferimento, false);
            return resultado;
        }

        private static decimal Total(
            ResultadoEtapaMonofasica padrao,
            ResultadoEtapaMonofasica retencao,
            ResultadoDiferimentoMonofasico diferimento,
            bool cbs)
        {
            decimal? valorPadrao = padrao == null ? 0m : cbs ? padrao.ValorCbs : padrao.ValorIbs;
            decimal? valorRetencao = retencao == null ? 0m : cbs ? retencao.ValorCbs : retencao.ValorIbs;
            decimal? valorDiferimento = diferimento == null ? 0m : cbs ? diferimento.ValorCbs : diferimento.ValorIbs;

            if (!valorPadrao.HasValue || !valorRetencao.HasValue || !valorDiferimento.HasValue)
            {
                throw new InvalidOperationException("Valor monofasico necessario ao total nao informado.");
            }

            return checked(valorPadrao.Value + valorRetencao.Value - valorDiferimento.Value);
        }

        private static ResultadoEtapaMonofasica ConsolidarEtapa(
            EtapaMonofasicaInterna cbs,
            EtapaMonofasicaInterna ibs)
        {
            if (ibs == null)
            {
                return null;
            }

            return new ResultadoEtapaMonofasica
            {
                Quantidade = Quantidade(ibs.Quantidade),
                AliquotaCbs = cbs == null ? 0m : Numero(cbs.Aliquota),
                ValorCbs = cbs == null ? 0m : Numero(cbs.Valor),
                AliquotaIbs = Numero(ibs.Aliquota),
                ValorIbs = Numero(ibs.Valor)
            };
        }

        private static decimal? Quantidade(ExactDecimal valor)
        {
            if (valor == null)
            {
                return null;
            }

            // decimal possui ate 29 algarismos significativos; o calculo permanece exato internamente.
            return decimal.Parse(valor.ToString(), NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture);
        }

        private static decimal? Numero(ExactDecimal valor)
        {
            return ConversaoDecimal.ParaDecimal(valor);
        }

        private static ExactDecimal ExigirQuantidade(ExactDecimal quantidade)
        {
            if (quantidade == null)
            {
                throw new InvalidOperationException("Quantidade monofasica nao informada.");
            }

            return quantidade;
        }

        private static EtapaMonofasicaInterna CriarEtapa(
            ExactDecimal quantidade,
            ExactDecimal aliquota,
            ExactDecimal valor)
        {
            return new EtapaMonofasicaInterna
            {
                Quantidade = quantidade,
                Aliquota = TaxMath.RoundPublishedRate(aliquota),
                Valor = valor
            };
        }

        private static ExactDecimal AvaliarOpcional(
            AvaliadorExpressaoAritmetica avaliador,
            string expressao,
            IDictionary<string, ExactDecimal> variaveis)
        {
            if (string.IsNullOrWhiteSpace(expressao))
            {
                return null;
            }

            return avaliador.Avaliar(expressao, variaveis);
        }
    }
}
