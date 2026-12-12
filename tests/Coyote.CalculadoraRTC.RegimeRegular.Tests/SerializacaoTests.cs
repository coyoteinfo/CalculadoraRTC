#nullable disable
using System;
using System.IO;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.BaseCalculo;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.BaseCalculo.Enumeration;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.Calculadora.Enumeration;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc;
using Coyote.CalculadoraRTC.RegimeRegular.Serialization;
using Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Entity;
using Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Enumeration;
using Coyote.CalculadoraRTC.RegimeRegular.Api.ExceptionHandler.Enumeration;
using Newtonsoft.Json;
using Xunit;

namespace Coyote.CalculadoraRTC.RegimeRegular.Tests
{
    public class SerializacaoTests
    {
        private static ExactDecimal D(string valor) { return ExactDecimal.Parse(valor); }

        [Theory]
        [InlineData("1000", "1000")] [InlineData("1", "1")] [InlineData("55.55", "55.5500")]
        [InlineData("55.5555", "55.5555")] [InlineData("55.550", "55.5500")] [InlineData("55.5500", "55.5500")]
        [InlineData("0.0001", "0.0001")] [InlineData("0.1", "0.1000")] [InlineData("0", "0")]
        public void QuantidadeSegueVetoresOficiais(string valor, string esperado)
        {
            var modelo = new MonofasiaPadraoDomain { QBCMono = D(valor), AdRemIBS = null, AdRemCBS = null, VIBSMono = null, VCBSMono = null };
            Assert.Equal("{\"qBCMono\":\"" + esperado + "\"}", CalculadoraJson.Serializar(modelo));
        }

        [Fact]
        public void FiscalOrdenaCamposFormataERejeitaValoresInvalidos()
        {
            var valor = new CBSDomain { PCBS = D("8.8000"), VCBS = D("1.065") };
            Assert.Equal("{\"pCBS\":\"8.80\",\"vCBS\":\"1.06\"}", CalculadoraJson.Serializar(valor));
            var tributo = new ImpostoSeletivoDomain { CSTIS = "123", CClassTribIS = "123456", UTrib = "UN", VIS = D("0.00") };
            Assert.Equal("{\"CSTIS\":\"123\",\"cClassTribIS\":\"123456\",\"uTrib\":\"UN\",\"vIS\":\"0.00\"}", CalculadoraJson.Serializar(tributo));
            tributo.CSTIS = "1"; Assert.Throws<JsonSerializationException>(() => CalculadoraJson.Serializar(tributo));
            tributo.CSTIS = "123"; tributo.CClassTribIS = "12345"; Assert.Throws<JsonSerializationException>(() => CalculadoraJson.Serializar(tributo));
            tributo.CClassTribIS = "123456"; tributo.UTrib = "1234567"; Assert.Throws<JsonSerializationException>(() => CalculadoraJson.Serializar(tributo));
            valor.VCBS = D("-0.01"); Assert.Throws<JsonSerializationException>(() => CalculadoraJson.Serializar(valor));
        }

        [Fact]
        public void ValoresDeEntradaConservamEscalaZeroENulo()
        {
            var entrada = CalculadoraJson.Desserializar<BaseCalculoCibsInput>("{\"anoFatoGerador\":2026,\"valorBem\":1.200,\"pis\":null}");
            Assert.Equal(D("1.200"), entrada.ValorBem); Assert.Null(entrada.Pis); Assert.Equal(ExactDecimal.Zero, entrada.Icms);
            Assert.Contains("\"valorBem\":1.200", CalculadoraJson.Serializar(entrada));
            Assert.DoesNotContain("\"pis\"", CalculadoraJson.Serializar(entrada));
        }

        [Fact]
        public void NumerosComPrecisaoMaiorQueDecimalNaoSaoArredondadosSilenciosamente()
        {
            const string numero = "123456789012345678901234567890.12345";
            Assert.Throws<JsonSerializationException>(() => CalculadoraJson.Desserializar<BaseCalculoCibsInput>("{\"valorBem\":" + numero + "}"));
            var entrada = CalculadoraJson.Desserializar<BaseCalculoCibsInput>("{\"valorBem\":\"" + numero + "\"}");
            Assert.Equal(D(numero), entrada.ValorBem);
            Assert.Contains("\"valorBem\":" + numero, CalculadoraJson.Serializar(entrada));
            const string inteiro = "123456789012345678901234567890123456789";
            Assert.Equal(D(inteiro), CalculadoraJson.Desserializar<BaseCalculoCibsInput>("{\"valorBem\":" + inteiro + "}").ValorBem);
        }

        [Fact]
        public void BaseUnificadaUsaCamposPlanos()
        {
            var entrada = CalculadoraJson.Desserializar<BaseCalculoUnificadaInput>("{\"anoFatoGerador\":2026,\"tipoDocumento\":55,\"natureza\":\"serviço\",\"vProd\":100.00}");
            Assert.Same(BaseCalculoNatureza.SERVICO, entrada.Natureza); Assert.Equal(D("100.00"), entrada.Componentes.VProd);
            Assert.Equal("{\"anoFatoGerador\":2026,\"tipoDocumento\":55,\"natureza\":\"SERVICO\",\"vProd\":100.00}", CalculadoraJson.Serializar(entrada));
        }

        [Fact]
        public void RecursoOficialDeOperacaoEDatasComOffset()
        {
            string json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "operacao-oficial.json"));
            var entrada = CalculadoraJson.Desserializar<OperacaoInput>(json);
            Assert.Equal(new DateTime(2027, 1, 1), entrada.GetFatoGeradorAplicavel());
            Assert.Equal(TimeSpan.FromHours(-3), entrada.DataHoraEmissao.Value.Offset);
            Assert.Equal(D("200"), entrada.Itens[0].BaseCalculo);
            Assert.Contains("\"dataHoraEmissao\":\"2027-01-01T09:50:05-03:00\"", CalculadoraJson.Serializar(entrada));
        }

        [Theory]
        [InlineData("2026-01-15T13:45:00-03:00")]
        [InlineData("2026-05-22T10:57:23Z")]
        public void DataComOffsetValida(string data)
        {
            var entrada = CalculadoraJson.Desserializar<OperacaoInput>("{\"dhFatoGerador\":\"" + data + "\"}");
            Assert.Equal(DateTimeOffset.Parse(data), entrada.DhFatoGerador.Value);
            Assert.Contains("\"dhFatoGerador\":\"" + data + "\"", CalculadoraJson.Serializar(entrada));
        }

        [Theory]
        [InlineData("2026-01-15T13:45:00+0300")] [InlineData("2026-01-15T13:45:00.000-03:00")]
        [InlineData("2026-01-15T13:45:00")] [InlineData("2026-02-30T13:45:00-03:00")]
        [InlineData("2026-01-15T13:45:00+03")] [InlineData("2026-01-15T13:45:00.123456-03:00")]
        [InlineData("2026-01-15T13:45:00+03:00[Europe/Moscow]")] [InlineData("2026-01-15 13:45:00")]
        [InlineData("2026-02-28T25:45:00.000-03:00")] [InlineData("2026-02-28T25:45:00.000Z")]
        [InlineData("2026-02-28T25:45-03:00")] [InlineData("2026-02-28T25:45:00-03:00")]
        [InlineData("QUALQUERCOISAQUENAOSEJAUMADATAHORA")]
        public void DataInvalidaRetornaMensagemOficial(string data)
        {
            var erro = Assert.Throws<JsonSerializationException>(() => CalculadoraJson.Desserializar<OperacaoInput>("{\"dhFatoGerador\":\"" + data + "\"}"));
            Assert.Contains("Campo 'dhFatoGerador'", erro.Message); Assert.Contains("Formato esperado", erro.Message);
        }

        [Fact]
        public void EnumsComplexosEGruposAninhados()
        {
            var grupo = new CompraGovernamentalDomain { TpEnteGov = TipoEnteGovernamental.ESTADO, TpOperGov = TipoOperacaoGovernamental.FORNECIMENTO_PAGAMENTO_POSTERIOR, PRedutor = D("0.1000") };
            Assert.Equal("{\"tpEnteGov\":2,\"pRedutor\":\"0.10\",\"tpOperGov\":1}", CalculadoraJson.Serializar(grupo));
            var lido = CalculadoraJson.Desserializar<CompraGovernamentalDomain>("{\"tpEnteGov\":2,\"tpOperGov\":1,\"pRedutor\":\"0.10\"}");
            Assert.Same(TipoEnteGovernamental.ESTADO, lido.TpEnteGov); Assert.Equal(D("0.10"), lido.PRedutor);
            Assert.Equal("\"CALCULADO\"", CalculadoraJson.Serializar(EstadoItemEnum.CALCULADO));
            Assert.Equal(EstadoItemEnum.CALCULADO, CalculadoraJson.Desserializar<EstadoItemEnum>("\"CALCULADO\""));
            Assert.Equal("\"SUBCONTRATACAO\"", CalculadoraJson.Serializar(TipoAjusteNfse.SUBCONTRATACAO));
            Assert.Equal("\"CBS\"", CalculadoraJson.Serializar(TributoEnum.CBS));
        }

        [Fact]
        public void ValidacaoRelacionaCaminhosDeEntradaAosCodigosOficiais()
        {
            var entrada = CalculadoraJson.Desserializar<OperacaoInput>("{\"id\":\"1\",\"versao\":\"1\",\"municipio\":1,\"itens\":[{\"numero\":1,\"cst\":\"x00\",\"cClassTrib\":\"000001\"}]}");
            Assert.Contains("itens[0].cst:Pattern", ValidacaoContratosEntrada.Validar(entrada));
            Assert.Equal("VAL-009", CodigoValidacao.CodeFrom("Pattern"));
        }

        [Theory]
        [InlineData("2026-01-15")] [InlineData("2024-02-29")]
        public void DataLocalSegueFormatoOficial(string data)
        {
            var tipo = CalculadoraJson.Desserializar<TipoDfe>("{\"InicioVigencia\":\"" + data + "\"}");
            Assert.Equal(data, tipo.InicioVigencia.Value.ToString("yyyy-MM-dd"));
        }

        [Theory]
        [InlineData("2026-02-30")] [InlineData("2026/01/15")] [InlineData("2026-1-15")]
        [InlineData("15/01/2026")] [InlineData("2026-13-01")] [InlineData("2026-01-32")]
        [InlineData("2026-00-15")] [InlineData("2026-01-00")] [InlineData("2026-01-1")] [InlineData("abcd-ef-gh")]
        public void DataLocalInvalidaTemCampoEFormato(string data)
        {
            var erro = Assert.Throws<JsonSerializationException>(() => CalculadoraJson.Desserializar<TipoDfe>("{\"InicioVigencia\":\"" + data + "\"}"));
            Assert.Contains("InicioVigencia", erro.Message); Assert.Contains("yyyy-MM-dd", erro.Message);
        }
    }
}
