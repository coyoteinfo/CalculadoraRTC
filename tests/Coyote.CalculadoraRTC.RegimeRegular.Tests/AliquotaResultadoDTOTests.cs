#nullable disable
using System;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Dto;
using Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Enumeration;
using Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception;
using Xunit;

namespace Coyote.CalculadoraRTC.RegimeRegular.Tests
{
    public class AliquotaResultadoDTOTests
    {
        [Theory]
        [InlineData("100.00", "5.00", "ACRESCIMO", "105.00")]
        [InlineData("50.00", "10.00", "ACRESCIMO", "60.00")]
        [InlineData("100.00", "15.00", "DECRESCIMO", "85.00")]
        [InlineData("80.00", "20.00", "DECRESCIMO", "60.00")]
        [InlineData("12.345", "2.655", "ACRESCIMO", "15.000")]
        [InlineData("25.750", "5.250", "DECRESCIMO", "20.500")]
        [InlineData("50.00", "0", "ACRESCIMO", "50.00")]
        [InlineData("50.00", "0", "DECRESCIMO", "50.00")]
        [InlineData("123.456789", "0.000001", "ACRESCIMO", "123.456790")]
        [InlineData("100.00", "25.00", "SUBSTITUICAO", "25.00")]
        [InlineData("50.00", "30.00", "SUBSTITUICAO", "30.00")]
        [InlineData("10.00", "50.00", "SUBSTITUICAO", "50.00")]
        [InlineData("80.00", "15.00", "SUBSTITUICAO", "15.00")]
        [InlineData("45.678", "12.345", "SUBSTITUICAO", "12.345")]
        [InlineData("50.00", "0", "SUBSTITUICAO", "0")]
        [InlineData("9999999.99", "0.01", "ACRESCIMO", "10000000.00")]
        [InlineData("100.00", "100.00", "DECRESCIMO", "0.00")]
        [InlineData("0", "25.00", "ACRESCIMO", "25.00")]
        [InlineData("75.50", "75.50", "SUBSTITUICAO", "75.50")]
        [InlineData("1.123456789", "2.876543211", "ACRESCIMO", "4.000000000")]
        [InlineData("10.000001", "10.000000", "DECRESCIMO", "0.000001")]
        [InlineData("0.5", "0.3", "ACRESCIMO", "0.8")]
        [InlineData("0.9", "0.4", "DECRESCIMO", "0.5")]
        [InlineData("10.0", "0.25", "SUBSTITUICAO", "0.25")]
        [InlineData("0.01", "0.01", "ACRESCIMO", "0.02")]
        public void CalculosOficiaisPreservamValorEEscala(string referencia, string padrao, string forma, string esperado)
        {
            var resultado = new AliquotaResultadoDTO(ExactDecimal.Parse(referencia), ExactDecimal.Parse(padrao), FormaAplicacaoEnum.ValueOf(forma));
            Assert.Equal(ExactDecimal.Parse(esperado), resultado.ValorPadrao);
            Assert.Equal(ExactDecimal.Parse(esperado), resultado.ValorAplicavel());
            Assert.Equal(ExactDecimal.Parse(referencia), resultado.ValorReferencia);
        }
        [Fact]
        public void ValidacoesDoConstrutorMantemHierarquiaEOrdem()
        {
            var dez = ExactDecimal.Parse("10.00"); var negativo = ExactDecimal.Parse("-1");
            Assert.Throws<AliquotaReferenciaNaoEncontradaException>(() => new AliquotaResultadoDTO(null, negativo, null));
            Assert.Equal("Alíquota de referência não pode ter valor negativo", Assert.Throws<AliquotaNegativaException>(() => new AliquotaResultadoDTO(negativo, negativo, null)).Message);
            Assert.Equal("Alíquota padrão não pode ter valor negativo", Assert.Throws<AliquotaNegativaException>(() => new AliquotaResultadoDTO(dez, negativo, null)).Message);
            Assert.Throws<FormaAplicacaoNaoDefinidaException>(() => new AliquotaResultadoDTO(dez, dez, null));
            Assert.Throws<AliquotaPadraoNaoEncontradaException>(() => new AliquotaResultadoDTO(dez, null, FormaAplicacaoEnum.ACRESCIMO));
            Assert.Equal("Alíquota aplicável resultante não pode ter valor negativo", Assert.Throws<AliquotaNegativaException>(() => new AliquotaResultadoDTO(dez, ExactDecimal.Parse("15.00"), FormaAplicacaoEnum.DECRESCIMO)).Message);
            Assert.Throws<AliquotaNegativaException>(() => new AliquotaResultadoDTO(ExactDecimal.Zero, dez, FormaAplicacaoEnum.DECRESCIMO));
        }
        [Fact]
        public void RecordComparaEscalaEValoresResultantes()
        {
            var a = new AliquotaResultadoDTO(ExactDecimal.Parse("100.00"), ExactDecimal.Parse("10.00"), FormaAplicacaoEnum.ACRESCIMO);
            var b = new AliquotaResultadoDTO(ExactDecimal.Parse("100.00"), ExactDecimal.Parse("10.00"), FormaAplicacaoEnum.ACRESCIMO);
            var c = new AliquotaResultadoDTO(ExactDecimal.Parse("100.0"), ExactDecimal.Parse("10.00"), FormaAplicacaoEnum.ACRESCIMO);
            Assert.Equal(a, b); Assert.Equal(a.GetHashCode(), b.GetHashCode()); Assert.NotEqual(a, c);
            Assert.Contains("100.00", a.ToString());
            var semPadrao = new AliquotaResultadoDTO(ExactDecimal.Parse("15.75"), null, null);
            Assert.Equal(ExactDecimal.Parse("15.75"), semPadrao.ValorAplicavel()); Assert.Null(semPadrao.ValorPadrao);
            Assert.Equal(ExactDecimal.Zero, new AliquotaResultadoDTO(ExactDecimal.Zero, null, null).ValorAplicavel());
            var primeiro = new AliquotaResultadoDTO(ExactDecimal.Parse("10.50"), null, null);
            Assert.Equal(ExactDecimal.Parse("10.50"), primeiro.ValorReferencia);
            Assert.Null(primeiro.ValorPadrao); Assert.Null(primeiro.FormaAplicacao);
        }
        [Fact]
        public void CriacoesComMesmoValorSaoIndependentes()
        {
            var referencia = ExactDecimal.Parse("100.00"); var padrao = ExactDecimal.Parse("10.00");
            Assert.Equal(ExactDecimal.Parse("110.00"), new AliquotaResultadoDTO(referencia, padrao, FormaAplicacaoEnum.ACRESCIMO).ValorPadrao);
            Assert.Equal(ExactDecimal.Parse("90.00"), new AliquotaResultadoDTO(referencia, padrao, FormaAplicacaoEnum.DECRESCIMO).ValorPadrao);
            Assert.Equal(ExactDecimal.Parse("10.00"), new AliquotaResultadoDTO(referencia, padrao, FormaAplicacaoEnum.SUBSTITUICAO).ValorPadrao);
        }
        [Fact]
        public void RecordsDosDemaisDtosComparamValoresEConsideramEscala()
        {
            var a = new AliquotaAdRemDTO(ExactDecimal.Parse("1.00"), "UN");
            var b = new AliquotaAdRemDTO(ExactDecimal.Parse("1.00"), "UN");
            Assert.Equal(a, b); Assert.Equal(a.GetHashCode(), b.GetHashCode());
            Assert.NotEqual(a, new AliquotaAdRemDTO(ExactDecimal.Parse("1.0"), "UN"));
            Assert.NotEqual(new AliquotaAdValoremDTO(null), new AliquotaAdValoremDTO(ExactDecimal.Zero));
            Assert.Equal(new ClassificacaoTributariaDTO(1, "000001", null, "000"), new ClassificacaoTributariaDTO(1, "000001", null, "000"));
        }
    }
}
