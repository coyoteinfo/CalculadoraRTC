using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.BaseCalculo;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input
{
    /// <summary>Restrições declaradas nos DTOs Java. Cada item contém o caminho e o nome da restrição.</summary>
    public static class ValidacaoContratosEntrada
    {
        public static IList<string> Validar(OperacaoInput entrada)
        {
            if (entrada == null) throw new ArgumentNullException("entrada");
            var erros = new List<string>();
            Obrigatorio(erros, "id", entrada.Id); Obrigatorio(erros, "versao", entrada.Versao);
            Obrigatorio(erros, "municipio", entrada.Municipio);
            Intervalo(erros, "municipio", entrada.Municipio, 0, 9999999);
            Tamanho(erros, "uf", entrada.Uf, 2); Intervalo(erros, "tpDoc", entrada.TpDoc, 1, 999);
            if (entrada.GCompraGov != null) Compra(erros, "gCompraGov.", entrada.GCompraGov);
            if (entrada.Itens == null || entrada.Itens.Count == 0) erros.Add("itens:NotEmpty");
            if (entrada.Itens != null)
                for (int i = 0; i < entrada.Itens.Count; i++) if (entrada.Itens[i] != null) Item(erros, "itens[" + i + "].", entrada.Itens[i]);
            return erros;
        }

        public static IList<string> Validar(ItemOperacaoInput entrada)
        {
            if (entrada == null) throw new ArgumentNullException("entrada");
            var erros = new List<string>(); Item(erros, "", entrada); return erros;
        }

        public static IList<string> Validar(CompraGovernamentalInput entrada)
        { if (entrada == null) throw new ArgumentNullException("entrada"); var erros = new List<string>(); Compra(erros, "", entrada); return erros; }

        public static IList<string> Validar(ImpostoSeletivoInput entrada)
        { if (entrada == null) throw new ArgumentNullException("entrada"); var erros = new List<string>(); Imposto(erros, "", entrada); return erros; }

        public static IList<string> Validar(TributacaoRegularInput entrada)
        { if (entrada == null) throw new ArgumentNullException("entrada"); var erros = new List<string>(); Codigo(erros, "cst", entrada.Cst, 3); Codigo(erros, "cClassTrib", entrada.CClassTrib, 6); return erros; }

        public static IList<string> Validar(AliquotasNominaisInput entrada)
        { if (entrada == null) throw new ArgumentNullException("entrada"); var erros = new List<string>(); Aliquotas(erros, "", entrada); return erros; }

        public static IList<string> Validar(AliquotasNominaisImpostoSeletivo entrada)
        {
            if (entrada == null) throw new ArgumentNullException("entrada");
            var erros = new List<string>(); Aliquota(erros, "adValorem", entrada.AdValorem); AdRem(erros, "adRem", entrada.AdRem); return erros;
        }

        public static IList<string> Validar(ComponentesBaseCalculoInput entrada)
        {
            if (entrada == null) throw new ArgumentNullException("entrada");
            var erros = new List<string>(); Componentes(erros, "", entrada); return erros;
        }

        public static IList<string> Validar(BaseCalculoUnificadaInput entrada)
        {
            if (entrada == null) throw new ArgumentNullException("entrada");
            var erros = new List<string>();
            Obrigatorio(erros, "anoFatoGerador", entrada.AnoFatoGerador);
            Obrigatorio(erros, "tipoDocumento", entrada.TipoDocumento);
            Obrigatorio(erros, "natureza", entrada.Natureza);
            if (entrada.Componentes != null) Componentes(erros, "componentes.", entrada.Componentes);
            return erros;
        }

        public static IList<string> Validar(BaseCalculoCibsInput entrada)
        {
            if (entrada == null) throw new ArgumentNullException("entrada");
            var erros = new List<string>(); Ano(erros, entrada.AnoFatoGerador);
            var nomes = new[] { "valorBem", "ajusteAcrescimos", "juros", "multas", "encargos", "frete", "impostoSeletivo", "outrosTributos", "demaisImportancias", "icms", "iss", "pis", "pisImportacao", "cofins", "cofinsImportacao", "cosip", "ipi", "descontoIncondicional" };
            var valores = new[] { entrada.ValorBem, entrada.AjusteAcrescimos, entrada.Juros, entrada.Multas, entrada.Encargos, entrada.Frete, entrada.ImpostoSeletivo, entrada.OutrosTributos, entrada.DemaisImportancias, entrada.Icms, entrada.Iss, entrada.Pis, entrada.PisImportacao, entrada.Cofins, entrada.CofinsImportacao, entrada.Cosip, entrada.Ipi, entrada.DescontoIncondicional };
            for (int i = 0; i < nomes.Length; i++) PositivoOuZero(erros, nomes[i], valores[i]);
            return erros;
        }

        public static IList<string> Validar(BaseCalculoISMercadoriasInput entrada)
        {
            if (entrada == null) throw new ArgumentNullException("entrada");
            var erros = new List<string>(); Ano(erros, entrada.AnoFatoGerador);
            var nomes = new[] { "valorBem", "ajusteAcrescimos", "juros", "multas", "encargos", "freteCobrado", "outrosTributos", "demaisImportancias", "icms", "iss", "cosip", "ipi", "descontoIncondicional", "bonificacao", "devolucaoVendas" };
            var valores = new[] { entrada.ValorBem, entrada.AjusteAcrescimos, entrada.Juros, entrada.Multas, entrada.Encargos, entrada.FreteCobrado, entrada.OutrosTributos, entrada.DemaisImportancias, entrada.Icms, entrada.Iss, entrada.Cosip, entrada.Ipi, entrada.DescontoIncondicional, entrada.Bonificacao, entrada.DevolucaoVendas };
            for (int i = 0; i < nomes.Length; i++) PositivoOuZero(erros, nomes[i], valores[i]);
            return erros;
        }

        private static void Ano(List<string> erros, int? ano)
        {
            Obrigatorio(erros, "anoFatoGerador", ano);
            if (ano.HasValue && ano.Value <= 0) erros.Add("anoFatoGerador:Positive");
        }

        private static void Item(List<string> erros, string p, ItemOperacaoInput item)
        {
            Obrigatorio(erros, p + "numero", item.Numero); Intervalo(erros, p + "numero", item.Numero, 1, 9999999);
            Codigo(erros, p + "cst", item.Cst, 3); Codigo(erros, p + "cClassTrib", item.CClassTrib, 6);
            PositivoOuZero(erros, p + "baseCalculo", item.BaseCalculo); Digitos(erros, p + "baseCalculo", item.BaseCalculo, 13, 2);
            Digitos(erros, p + "quantidade", item.Quantidade, 11, 4);
            if (item.ImpostoSeletivo != null) Imposto(erros, p + "impostoSeletivo.", item.ImpostoSeletivo);
            if (item.TributacaoRegular != null) { Codigo(erros, p + "tributacaoRegular.cst", item.TributacaoRegular.Cst, 3); Codigo(erros, p + "tributacaoRegular.cClassTrib", item.TributacaoRegular.CClassTrib, 6); }
            if (item.GComponentesBC != null) Componentes(erros, p + "gComponentesBC.", item.GComponentesBC);
            if (item.AliquotasNominais != null) Aliquotas(erros, p + "aliquotasNominais.", item.AliquotasNominais);
        }

        private static void Compra(List<string> erros, string p, CompraGovernamentalInput compra) { Obrigatorio(erros, p + "tpEnteGov", compra.TpEnteGov); }
        private static void Imposto(List<string> erros, string p, ImpostoSeletivoInput imposto)
        {
            Codigo(erros, p + "cst", imposto.Cst, 3); Codigo(erros, p + "cClassTrib", imposto.CClassTrib, 6);
            Obrigatorio(erros, p + "baseCalculo", imposto.BaseCalculo);
            PositivoOuZero(erros, p + "baseCalculo", imposto.BaseCalculo); Digitos(erros, p + "baseCalculo", imposto.BaseCalculo, 13, 2);
            PositivoOuZero(erros, p + "quantidade", imposto.Quantidade); Digitos(erros, p + "quantidade", imposto.Quantidade, 11, 4);
            PositivoOuZero(erros, p + "impostoInformado", imposto.ImpostoInformado); Digitos(erros, p + "impostoInformado", imposto.ImpostoInformado, 13, 2);
        }

        private static void Aliquotas(List<string> erros, string p, AliquotasNominaisInput aliquotas)
        {
            Aliquota(erros, p + "cbs", aliquotas.Cbs); Aliquota(erros, p + "ibsEstadual", aliquotas.IbsEstadual); Aliquota(erros, p + "ibsMunicipal", aliquotas.IbsMunicipal);
            if (aliquotas.ImpostoSeletivo == null) return;
            Aliquota(erros, p + "impostoSeletivo.adValorem", aliquotas.ImpostoSeletivo.AdValorem);
            AdRem(erros, p + "impostoSeletivo.adRem", aliquotas.ImpostoSeletivo.AdRem);
        }

        private static void AdRem(List<string> erros, string nome, ExactDecimal valor)
        { if (valor != null && valor.CompareTo(ExactDecimal.Zero) < 0) erros.Add(nome + ":DecimalMin"); }

        private static void Aliquota(List<string> erros, string nome, ExactDecimal valor)
        {
            PositivoOuZero(erros, nome, valor); Digitos(erros, nome, valor, 3, 4);
            if (valor != null && valor.CompareTo(ExactDecimal.Parse("100.00")) > 0) erros.Add(nome + ":DecimalMax");
        }

        private static void Componentes(List<string> erros, string p, ComponentesBaseCalculoInput c)
        {
            var nomes = new[] { "vProd", "vFrete", "vSeg", "vOutro", "vII", "vIS", "vDesc", "vPIS", "vCOFINS", "vICMS", "vICMSUFDest", "vFCP", "vFCPUFDest", "vICMSMono", "vISSQN" };
            var valores = new[] { c.VProd, c.VFrete, c.VSeg, c.VOutro, c.VII, c.VIS, c.VDesc, c.VPIS, c.VCOFINS, c.VICMS, c.VICMSUFDest, c.VFCP, c.VFCPUFDest, c.VICMSMono, c.VISSQN };
            for (int i = 0; i < nomes.Length; i++) PositivoOuZero(erros, p + nomes[i], valores[i]);
        }

        private static void Obrigatorio(List<string> erros, string nome, object valor) { if (valor == null) erros.Add(nome + ":NotNull"); }
        private static void Intervalo(List<string> erros, string nome, long? valor, long minimo, long maximo)
        { if (valor.HasValue && valor.Value < minimo) erros.Add(nome + ":Min"); if (valor.HasValue && valor.Value > maximo) erros.Add(nome + ":Max"); }
        private static void PositivoOuZero(List<string> erros, string nome, ExactDecimal valor) { if (valor != null && valor.CompareTo(ExactDecimal.Zero) < 0) erros.Add(nome + ":PositiveOrZero"); }
        private static void Tamanho(List<string> erros, string nome, string valor, int tamanho) { if (valor != null && valor.Length != tamanho) erros.Add(nome + ":Size"); }
        private static void Codigo(List<string> erros, string nome, string valor, int tamanho)
        {
            Obrigatorio(erros, nome, valor); Tamanho(erros, nome, valor, tamanho);
            if (valor != null) { bool valido = valor.Length > 0; foreach (char c in valor) valido &= c >= '0' && c <= '9'; if (!valido) erros.Add(nome + ":Pattern"); }
        }
        private static void Digitos(List<string> erros, string nome, ExactDecimal valor, int inteiros, int fracao)
        {
            if (valor == null) return;
            int precisao = BigInteger.Abs(valor.Coefficient).ToString(CultureInfo.InvariantCulture).Length;
            long parteInteira = Math.Max(0L, (long)precisao - valor.Scale);
            long parteFracionaria = Math.Max(0L, (long)valor.Scale);
            if (parteInteira > inteiros || parteFracionaria > fracao) erros.Add(nome + ":Digits");
        }
    }
}
