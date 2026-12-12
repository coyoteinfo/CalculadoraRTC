#nullable disable
using System;
using System.Collections.Generic;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.Calculadora.Enumeration;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Output;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Output.BaseCalculo;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc;
using Xunit;

namespace Coyote.CalculadoraRTC.RegimeRegular.Tests
{
    public class SaidasECompraGovernamentalTests
    {
        private static ExactDecimal D(string valor) { return ExactDecimal.Parse(valor); }

        [Theory]
        [InlineData(true, true)] [InlineData(true, false)] [InlineData(false, true)] [InlineData(false, false)]
        public void MergeExigeSegundoValorEmCadaPropriedade(bool primeiro, bool segundo)
        {
            ExactDecimal a = primeiro ? D("1.0") : null;
            ExactDecimal b = segundo ? D("2.0") : null;
            var etapa1 = new GrupoEtapaMonofasiaOutput { Quantidade = a, AliquotaAdRem = D("4") };
            var etapa2 = new GrupoEtapaMonofasiaOutput { Quantidade = b, AliquotaAdRem = D("5") };
            var taxa1 = new GrupoEtapaMonofasiaOutput { Quantidade = D("4"), AliquotaAdRem = a };
            var taxa2 = new GrupoEtapaMonofasiaOutput { Quantidade = D("5"), AliquotaAdRem = b };
            var diferimento1 = new GrupoDiferimentoMonofasiaOutput { PercentualDiferimento = a };
            var diferimento2 = new GrupoDiferimentoMonofasiaOutput { PercentualDiferimento = b };
            if (!segundo)
            {
                Assert.Throws<ArgumentNullException>(() => GrupoEtapaMonofasiaOutput.Merge(etapa1, etapa2));
                Assert.Throws<ArgumentNullException>(() => GrupoEtapaMonofasiaOutput.Merge(taxa1, taxa2));
                Assert.Throws<ArgumentNullException>(() => GrupoDiferimentoMonofasiaOutput.Merge(diferimento1, diferimento2));
            }
            else
            {
                var esperado = a ?? b;
                Assert.Equal(esperado, GrupoEtapaMonofasiaOutput.Merge(etapa1, etapa2).Quantidade);
                Assert.Equal(esperado, GrupoEtapaMonofasiaOutput.Merge(taxa1, taxa2).AliquotaAdRem);
                Assert.Equal(esperado, GrupoDiferimentoMonofasiaOutput.Merge(diferimento1, diferimento2).PercentualDiferimento);
            }
        }

        [Fact]
        public void MergeMonofasiaPreservaNulosEscalasEValores()
        {
            var a = GrupoEtapaMonofasiaOutput.Builder().Valor(D("1.25")).Build();
            var b = GrupoEtapaMonofasiaOutput.Builder().Quantidade(D("2.0000")).AliquotaAdRem(D("2.20")).Valor(D("2.75")).Build();
            Assert.Same(a, GrupoEtapaMonofasiaOutput.Merge(a, null));
            var r = GrupoEtapaMonofasiaOutput.Merge(a, b);
            Assert.Equal(D("2.0000"), r.Quantidade); Assert.Equal(D("2.20"), r.AliquotaAdRem); Assert.Equal(D("4.00"), r.Valor);
            Assert.Throws<ArgumentNullException>(() => GrupoEtapaMonofasiaOutput.Merge(b, a));
            var d1 = GrupoDiferimentoMonofasiaOutput.Builder().ValorDiferimento(D("1.25")).Build();
            var d2 = GrupoDiferimentoMonofasiaOutput.Builder().PercentualDiferimento(D("7.50")).ValorDiferimento(D("2.75")).Build();
            var d = GrupoDiferimentoMonofasiaOutput.Merge(d1, d2);
            Assert.Equal(D("7.50"), d.PercentualDiferimento); Assert.Equal(D("4.00"), d.ValorDiferimento);
            Assert.Throws<ArgumentNullException>(() => GrupoDiferimentoMonofasiaOutput.Merge(d2, d1));
        }

        [Fact]
        public void CompraGovernoUsaAliquotasPublicadasEConservaASoma()
        {
            var detalhe = TributacaoCompraGovernamentalDomain.Builder().PAliqCBS(D("1.2345")).Build();
            var uf = detalhe.GetValoresEfetivos(TipoEnteGovernamental.ESTADO, D("10"), new DateTime(2029, 1, 1), D("1000.00"));
            Assert.Equal(D("1.1110"), uf.PAliqCBS); Assert.Equal(D("11.11"), uf.VTribCBS);
            Assert.Equal(D("0.1235"), uf.PAliqIBSUF); Assert.Equal(D("1.24"), uf.VTribIBSUF);
            Assert.Equal(D("1.2345"), uf.PAliqCBS.Add(uf.PAliqIBSUF).Add(uf.PAliqIBSMun));
            var mun = detalhe.GetValoresEfetivos(TipoEnteGovernamental.MUNICIPIO, D("10"), new DateTime(2029, 1, 1), D("1000.00"));
            Assert.Equal(D("0.1235"), mun.PAliqIBSMun); Assert.Equal(D("1.24"), mun.VTribIBSMun);
            Assert.Same(detalhe, detalhe.GetValoresEfetivos(TipoEnteGovernamental.ESTADO, D("10"), new DateTime(2026, 12, 31), D("1")));
            Assert.Null(detalhe.GetValoresEfetivos(null, null, null, null));
            Assert.Throws<ArgumentNullException>(() => detalhe.GetValoresEfetivos(TipoEnteGovernamental.ESTADO, D("10"), null, D("1")));
        }

        [Fact]
        public void CompraDaUniaoRecalculaValorPelaAliquota()
        {
            var detalhe = TributacaoCompraGovernamentalDomain.Builder().PAliqCBS(D("8.8000")).PAliqIBSUF(D("0.0500")).PAliqIBSMun(D("0.0500")).Build();
            var r = detalhe.GetValoresEfetivos(TipoEnteGovernamental.UNIAO, ExactDecimal.Zero, new DateTime(2027, 3, 15), D("12.00"));
            Assert.Equal(0, r.PAliqCBS.CompareTo(D("8.90"))); Assert.Equal(D("1.07"), r.VTribCBS);
            Assert.Equal(D("0.00"), r.VTribIBSUF); Assert.Equal(D("0.00"), r.VTribIBSMun);
        }

        [Fact]
        public void SaidasPreservamValoresPadraoEConstrucoes()
        {
            Assert.False(new CbsIbsOutput().PossuiCompraGov());
            Assert.True(CbsIbsOutput.Builder().CompraGovernamental(new TributacaoCompraGovernamentalDomain()).Build().PossuiCompraGov());
            Assert.Equal(ExactDecimal.Zero, DiferimentoDomain.Builder().Build().PDif);
            Assert.NotEqual(new BaseCalculoCibsModel(D("1.0")), new BaseCalculoCibsModel(D("1.00")));
            Assert.Null(new BaseCalculoUnificadaOutput().Avisos);
            var avisos = new List<string>(); var entrada = new BaseCalculoUnificadaOutput(null, null, null, avisos);
            Assert.Same(avisos, entrada.Avisos);
            Assert.Empty(new BaseCalculoUnificadaOutput(null, null, null).Avisos);
            Assert.Equal(new DownloadUrlOutput("x"), new DownloadUrlOutput("x"));
        }
    }
}
