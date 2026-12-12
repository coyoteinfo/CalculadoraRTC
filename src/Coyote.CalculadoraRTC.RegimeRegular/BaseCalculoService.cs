// Adaptado de BaseCalculoService da Receita Federal do Brasil, MIT (2026).
using System;
using System.Collections.Generic;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.BaseCalculo;
using Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception;

namespace Coyote.CalculadoraRTC.RegimeRegular
{
    public sealed class BaseCalculoService
    {
        public ExactDecimal CalcularCibs(BaseCalculoCibsInput input)
        {
            if (input == null) throw new ArgumentNullException("input");
            ValidarAno(input.AnoFatoGerador.Value, 2026, "CBS/IBS");
            ValidarVigencia(input.AnoFatoGerador.Value, 2027, new[] { "PIS", "PIS Importação", "COFINS", "COFINS Importação" }, new[] { input.Pis, input.PisImportacao, input.Cofins, input.CofinsImportacao });
            ValidarVigencia(input.AnoFatoGerador.Value, 2033, new[] { "ICMS", "ISS" }, new[] { input.Icms, input.Iss });
            return Calcular(new[] { input.ValorBem, input.AjusteAcrescimos, input.Juros, input.Multas, input.Encargos, input.Frete, input.ImpostoSeletivo, input.OutrosTributos, input.DemaisImportancias }, new[] { input.Cosip, input.Ipi, input.DescontoIncondicional, input.Pis, input.PisImportacao, input.Cofins, input.CofinsImportacao, input.Icms, input.Iss });
        }

        public ExactDecimal CalcularISMercadorias(BaseCalculoISMercadoriasInput input)
        {
            if (input == null) throw new ArgumentNullException("input");
            ValidarAno(input.AnoFatoGerador.Value, 2027, "IS");
            ValidarVigencia(input.AnoFatoGerador.Value, 2033, new[] { "ICMS", "ISS" }, new[] { input.Icms, input.Iss });
            return Calcular(new[] { input.ValorBem, input.AjusteAcrescimos, input.Juros, input.Multas, input.Encargos, input.FreteCobrado, input.OutrosTributos, input.DemaisImportancias }, new[] { input.Cosip, input.Ipi, input.DescontoIncondicional, input.Bonificacao, input.DevolucaoVendas, input.Icms, input.Iss });
        }

        private static ExactDecimal Calcular(ExactDecimal[] adicionais, ExactDecimal[] deducoes)
        {
            ExactDecimal resultado = Somar(adicionais).Subtract(Somar(deducoes));
            if (resultado.CompareTo(ExactDecimal.Zero) < 0)
                throw new CampoInvalidoException("Base de cálculo não pode ser negativa. A soma dos valores que não integram a base é maior que a soma dos valores que integram a base.");
            return resultado;
        }

        private static ExactDecimal Somar(ExactDecimal[] valores)
        {
            var total = ExactDecimal.Zero;
            foreach (var valor in valores) total = total.Add(valor);
            return total;
        }

        private static void ValidarAno(int ano, int inicio, string tributo)
        {
            if (ano < inicio) throw new CampoInvalidoException("Para " + tributo + ", o ano do fato gerador deve ser " + inicio + " ou superior");
        }

        private static void ValidarVigencia(int ano, int limite, string[] nomes, ExactDecimal[] valores)
        {
            if (ano < limite) return;
            var informados = new List<string>();
            for (int i = 0; i < nomes.Length; i++)
                if (valores[i] != null && valores[i].CompareTo(ExactDecimal.Zero) != 0) informados.Add(nomes[i]);
            informados.Sort(StringComparer.Ordinal);
            if (informados.Count != 0)
                throw new CampoInvalidoException("Os seguintes campos não podem ser informados a partir de " + limite + ": " + string.Join(", ", informados));
        }
    }
}
