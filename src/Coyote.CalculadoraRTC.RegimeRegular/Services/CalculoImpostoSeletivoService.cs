using System;
using System.Collections.Generic;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Data;
using Coyote.CalculadoraRTC.RegimeRegular.Models.Input;
using Coyote.CalculadoraRTC.RegimeRegular.Models.Output;

namespace Coyote.CalculadoraRTC.RegimeRegular.Services
{
    internal sealed class CalculoImpostoSeletivoService
    {
        internal ResultadoImpostoSeletivo Calcular(
            ImpostoSeletivoInput imposto,
            TratamentoTributario tratamento,
            ExactDecimal aliquotaAdValorem,
            ExactDecimal aliquotaAdRem)
        {
            if (imposto == null)
            {
                throw new ArgumentNullException("imposto");
            }

            if (tratamento == null)
            {
                throw new ArgumentNullException("tratamento");
            }

            if (string.IsNullOrWhiteSpace(tratamento.ExpressaoBaseCalculo))
            {
                throw new ArgumentException("A expressao de base de calculo e obrigatoria.", "tratamento");
            }

            if (string.IsNullOrWhiteSpace(tratamento.ExpressaoTributoCalculado))
            {
                throw new ArgumentException("A expressao de tributo calculado e obrigatoria.", "tratamento");
            }

            ExactDecimal aliquotaPublicada = TaxMath.RoundPublishedRate(aliquotaAdValorem);
            ExactDecimal aliquotaEspecifica = TaxMath.RoundPublishedRate(aliquotaAdRem);
            ExactDecimal aliquotaFracao = TaxMath.PercentToFraction(aliquotaPublicada);

            var variaveis = new Dictionary<string, ExactDecimal>(StringComparer.Ordinal)
            {
                { "quantidade", ConversaoDecimal.ParaExato(imposto.Quantidade) ?? ExactDecimal.Zero },
                { "aliquota", ExactDecimal.Zero },
                { "aliquotaEfetiva", ExactDecimal.Zero },
                { "baseCalculoInformada", ConversaoDecimal.ParaExato(imposto.BaseCalculo) ?? ExactDecimal.Zero },
                { "impostoSeletivoInformado", ConversaoDecimal.ParaExato(imposto.ImpostoInformado) ?? ExactDecimal.Zero },
                { "impostoSeletivoCalculado", ExactDecimal.Zero },
                { "percentualReducao", ExactDecimal.Zero },
                { "aliquotaPadraoOuReferencia", ExactDecimal.Zero },
                { "aliquotaReferencia", ExactDecimal.Zero },
                { "aliquotaAdValorem", aliquotaFracao ?? ExactDecimal.Zero },
                { "aliquotaAdRem", aliquotaEspecifica ?? ExactDecimal.Zero },
                { "ajuste", ExactDecimal.Zero },
                { "redutor", ExactDecimal.Zero }
            };

            var avaliador = new AvaliadorExpressaoAritmetica();
            ExactDecimal baseCalculo = TaxMath.RoundFiscalValue(
                avaliador.Avaliar(tratamento.ExpressaoBaseCalculo, variaveis));
            variaveis.Add("baseCalculo", baseCalculo);

            ExactDecimal tributoCalculado = TaxMath.RoundFiscalValue(
                avaliador.Avaliar(tratamento.ExpressaoTributoCalculado, variaveis));
            ExactDecimal tributoDevido = null;

            if (!string.IsNullOrWhiteSpace(tratamento.ExpressaoTributoDevido))
            {
                variaveis.Add("tributoCalculado", tributoCalculado);
                tributoDevido = TaxMath.RoundFiscalValue(
                    avaliador.Avaliar(tratamento.ExpressaoTributoDevido, variaveis));
            }

            return new ResultadoImpostoSeletivo
            {
                Cst = imposto.Cst,
                ClassificacaoTributaria = imposto.ClassificacaoTributaria,
                BaseCalculo = ConversaoDecimal.ParaDecimal(baseCalculo),
                AliquotaAdValorem = ConversaoDecimal.ParaDecimal(aliquotaPublicada),
                AliquotaAdRem = ConversaoDecimal.ParaDecimal(aliquotaEspecifica),
                Quantidade = imposto.Quantidade,
                Unidade = imposto.Unidade,
                Valor = ConversaoDecimal.ParaDecimal(tributoDevido)
            };
        }

    }
}
