#nullable disable
using System;
using System.Collections.Generic;
using System.Linq;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.BaseCalculo;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.BaseCalculo.Enumeration;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.Calculadora.Converter;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.Calculadora.Enumeration;
using Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Entity;
using Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception;
using Xunit;

namespace Coyote.CalculadoraRTC.RegimeRegular.Tests
{
    public class ContratosEntradaTests
    {
        public static IEnumerable<object[]> ComponentesOficiais()
        {
            string[] propriedades = { "VProd", "VFrete", "VSeg", "VOutro", "VII", "VIS", "VDesc", "VPIS", "VCOFINS", "VICMS", "VICMSUFDest", "VFCP", "VFCPUFDest", "VICMSMono", "VISSQN" };
            string[] valores = { "1000.00", "50.00", "20.00", "10.00", "150.00", "30.00", "50.00", "9.25", "46.25", "180.00", "20.00", "10.00", "5.00", "100.00", "30.00" };
            var elementos = ElementoBaseCalculo.Values();
            for (int i = 0; i < elementos.Length; i++) yield return new object[] { propriedades[i], elementos[i], valores[i] };
        }

        [Theory]
        [MemberData(nameof(ComponentesOficiais))]
        public void ComponentesRetornamValorEPermitemAusencia(string propriedade, ElementoBaseCalculo elemento, string valor)
        {
            var entrada = new ComponentesBaseCalculoInput();
            Assert.Null(entrada.GetValor(elemento));
            typeof(ComponentesBaseCalculoInput).GetProperty(propriedade).SetValue(entrada, ExactDecimal.Parse(valor));
            Assert.Equal(ExactDecimal.Parse(valor), entrada.GetValor(elemento));
        }

        [Fact]
        public void DataDoFatoGeradorTemPrecedenciaEPreservaDataLocalDoOffset()
        {
            var entrada = new OperacaoInput { DhFatoGerador = DateTimeOffset.Parse("2026-01-05T23:42:49.95-03:00"), DataHoraEmissao = DateTimeOffset.Parse("2026-01-10T09:00:00-03:00") };
            Assert.Equal(new DateTime(2026, 1, 5), entrada.GetFatoGeradorAplicavel());
            entrada.DhFatoGerador = null;
            Assert.Equal(new DateTime(2026, 1, 10), entrada.GetFatoGeradorAplicavel());
            entrada.DataHoraEmissao = null;
            Assert.Throws<DataFatoGeradorNaoInformadaException>(() => entrada.GetFatoGeradorAplicavel());
        }

        [Theory]
        [InlineData(true, "00", null)]
        [InlineData(true, "00000000", null)]
        [InlineData(true, "24021000", "24021000")]
        [InlineData(false, "00", "00")]
        [InlineData(false, "00000000", "00000000")]
        [InlineData(false, "24021000", "24021000")]
        [InlineData(true, null, null)]
        [InlineData(false, null, null)]
        public void AjustarNcmRespeitaTipoDfe(bool permite, string ncm, string esperado)
        {
            var item = new ItemOperacaoInput { Ncm = ncm };
            item.AjustarNcm(new TipoDfe { PermiteNcmZero = permite });
            Assert.Equal(esperado, item.Ncm);
        }

        [Fact]
        public void AjustarNcmSemTipoMantemNcm()
        {
            var item = new ItemOperacaoInput { Ncm = "00" }; item.AjustarNcm(null); Assert.Equal("00", item.Ncm);
        }

        [Fact]
        public void PadroesENulosSaoDistintos()
        {
            var c = new BaseCalculoCibsInput();
            Assert.Null(c.AnoFatoGerador); Assert.Equal(ExactDecimal.Zero, c.ValorBem);
            c.ValorBem = null; Assert.Null(c.ValorBem);
            var componentes = new ComponentesBaseCalculoInput();
            Assert.False(componentes.PossuiComponentes());
            componentes.VProd = ExactDecimal.Zero; Assert.True(componentes.PossuiComponentes());
            Assert.Null(new ImpostoSeletivoInput().ImpostoInformado);
            Assert.Equal(ExactDecimal.Zero, new ImpostoSeletivoInput().GetValorImpostoSeletivoInformado());
            Assert.NotNull(new BaseCalculoUnificadaInput().Componentes);
        }

        [Fact]
        public void ValidacoesDeEntradaCascateiamEUsamEscalaExata()
        {
            var item = new ItemOperacaoInput { Numero = 1, Cst = "00A", CClassTrib = "000001", BaseCalculo = ExactDecimal.Parse("1.000"), Quantidade = ExactDecimal.Parse("-1") };
            var op = new OperacaoInput { Id = "id", Versao = "1", Municipio = 1, Uf = "RS", Itens = new List<ItemOperacaoInput> { item } };
            var erros = ValidacaoContratosEntrada.Validar(op);
            Assert.Contains("itens[0].cst:Pattern", erros);
            Assert.Contains("itens[0].baseCalculo:Digits", erros);
            Assert.DoesNotContain("itens[0].quantidade:PositiveOrZero", erros);
            item.Cst = "000"; item.BaseCalculo = ExactDecimal.Parse("1.00");
            Assert.Empty(ValidacaoContratosEntrada.Validar(op));
        }

        [Fact]
        public void ValidaObrigatoriedadeVigenciaEstruturalEValorDeAliquotas()
        {
            var erros = ValidacaoContratosEntrada.Validar(new OperacaoInput());
            Assert.Contains("id:NotNull", erros); Assert.Contains("municipio:NotNull", erros); Assert.Contains("itens:NotEmpty", erros);
            var cibs = new BaseCalculoCibsInput { AnoFatoGerador = 0, Pis = ExactDecimal.Parse("-0.01") };
            Assert.Contains("anoFatoGerador:Positive", ValidacaoContratosEntrada.Validar(cibs));
            Assert.Contains("pis:PositiveOrZero", ValidacaoContratosEntrada.Validar(cibs));
            var aliquotas = new AliquotasNominaisImpostoSeletivo { AdValorem = ExactDecimal.Parse("100.00001"), AdRem = ExactDecimal.Parse("-1") };
            erros = ValidacaoContratosEntrada.Validar(aliquotas);
            Assert.Contains("adValorem:DecimalMax", erros); Assert.Contains("adValorem:Digits", erros); Assert.Contains("adRem:DecimalMin", erros);
        }

        [Fact]
        public void ConversoresDelegamAsRegrasDosEnums()
        {
            Assert.Same(TipoEnteGovernamental.DISTRITO_FEDERAL, new TipoEnteGovernamentalConverter().Convert(3));
            Assert.Same(TipoOperacaoGovernamental.FORNECIMENTO_RECEBIMENTO_CONCOMITANTES, new TipoOperacaoGovernamentalConverter().Convert(5));
            Assert.Throws<InvalidOperationException>(() => new TipoEnteGovernamentalConverter().Convert(null));
        }
    }
}
