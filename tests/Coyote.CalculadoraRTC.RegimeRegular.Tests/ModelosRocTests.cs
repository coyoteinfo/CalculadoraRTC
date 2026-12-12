using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Output;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc;
using Coyote.CalculadoraRTC.RegimeRegular.Api.ExceptionHandler.Dto;
using Coyote.CalculadoraRTC.RegimeRegular.Api.ExceptionHandler.Enumeration;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc.Reduce;
using Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception;
using System.Collections.Generic;
using Xunit;

namespace Coyote.CalculadoraRTC.RegimeRegular.Tests
{
    public class ModelosRocTests
    {
        private static ExactDecimal D(string valor) { return ExactDecimal.Parse(valor); }

        [Fact]
        public void CodigosDeValidacaoERegistrosDeErroPreservamValores()
        {
            Assert.Equal("VAL-001", CodigoValidacao.CodeFrom("NotNull"));
            Assert.Equal("VAL-000", CodigoValidacao.CodeFrom("desconhecido"));
            Assert.Equal("Digits", CodigoValidacao.FromCodigo("VAL-010").AnnotationCode);
            Assert.Null(CodigoValidacao.FromCodigo(null));
            Assert.Equal(new ErroDetalhe("tipo", "titulo", "REG-001", "/itens/0", "erro"), new ErroDetalhe("tipo", "titulo", "REG-001", "/itens/0", "erro"));
            Assert.Equal("NCM não encontrada", ProblemType.FromCodigo("REG-002").Titulo);
            Assert.Same(ProblemType.NCM_E_NBS_SIMULTANEAS, ProblemType.From(new NcmNbsSimultaneasException()));
            Assert.Equal("https://exemplo/errors/ncm-nbs-simultaneas", ProblemType.NCM_E_NBS_SIMULTANEAS.GetUri("https://exemplo").ToString());
        }

        [Fact]
        public void CreditoPresumidoDistingueGrupoAusenteEValoresNulos()
        {
            var credito = new CreditoPresumidoOperacaoDomain();
            Assert.False(credito.PossuiCredPresCbs()); Assert.False(credito.PossuiCredPresIbs());
            Assert.Equal(ExactDecimal.Zero, credito.GetVCredPresIbs());
            credito.GCBSCredPres = new IBSCBSCreditoPresumidoDomain();
            credito.GIBSCredPres = new IBSCBSCreditoPresumidoDomain { VCredPres = ExactDecimal.Zero };
            Assert.True(credito.PossuiCredPresCbs()); Assert.True(credito.PossuiCredPresIbs());
            Assert.False(credito.PossuiCredPresCondSusIbs());
            credito.GIBSCredPres.VCredPresCondSus = D("1.25");
            Assert.True(credito.PossuiCredPresCondSusIbs()); Assert.Equal(D("1.25"), credito.GetVCredPresCondSusIbs());
        }

        [Fact]
        public void TributosPreservamZeroNaAusenciaDeGruposENuloDentroDoGrupo()
        {
            var cbs = new CBSDomain(); Assert.Equal(ExactDecimal.Zero, cbs.GetVDif());
            cbs.GDif = new DiferimentoDomain { VDif = null }; Assert.Null(cbs.GetVDif());
            var uf = new IBSUFDomain { GDevTrib = new DevolucaoTributosDomain { VDevTrib = D("2.00") } };
            Assert.Equal(D("2.00"), uf.GetVDevTrib());
            Assert.Equal(ExactDecimal.Zero, new IBSMunDomain().GetVDevTrib());
        }

        [Fact]
        public void MonofasiaRetemPrioridadeEIgnoraMunicipalComoJava()
        {
            var uf = CbsIbsOutput.Builder().GrupoMonofasia(GrupoMonofasiaOutput.Builder().TributoMonofasico(
                GrupoEtapaMonofasiaOutput.Builder().Quantidade(D("2.0000")).AliquotaAdRem(D("1.10")).Valor(D("2.20")).Build()).Build()).Build();
            var resultado = MonofasiaPadraoDomain.Create(null, uf, null);
            Assert.Equal(D("2.0000"), resultado.QBCMono); Assert.Equal(D("2.20"), resultado.VIBSMono);
            Assert.Equal(ExactDecimal.Zero, resultado.VCBSMono);
            Assert.Null(MonofasiaPadraoDomain.Create(uf, null, uf));
            var mono = MonofasiaDomain.Builder().GMonoPadrao(resultado).VTotIBSMonoItem(null).Build();
            Assert.Equal(D("2.20"), mono.GetVIBSMono()); Assert.Equal(ExactDecimal.Zero, mono.VTotIBSMonoItem);
        }

        [Fact]
        public void AcumuladoresSomamSemArredondarETratamNulos()
        {
            var cbs = new CBSDomain { VCBS = D("10.10"), GDif = new DiferimentoDomain { VDif = D("0.05") } };
            var credito = new IBSCBSCreditoPresumidoDomain { VCredPres = D("2.10"), VCredPresCondSus = null };
            var acumulador = CBSTotalAccumulator.From(cbs, credito);
            Assert.Same(acumulador, acumulador.Add(null));
            var total = acumulador.Add(CBSTotalAccumulator.From(new CBSDomain { VCBS = D("0.001") }, null)).ToCBSTotal();
            Assert.Equal(D("10.101"), total.VCBS); Assert.Equal(D("0.05"), total.VDif);
            Assert.Equal(D("2.10"), total.VCredPres); Assert.Equal(ExactDecimal.Zero, total.VCredPresCondSus);
            var uf = IBSUFTotalAccumulator.From(new IBSUFDomain { VIBSUF = D("1.25") }).Add(new IBSUFTotalAccumulator(null, null, D("2.05"))).ToIBSUFTotal();
            Assert.Equal(D("3.30"), uf.VIBSUF);
            var mun = IBSMunTotalAccumulator.From(new IBSMunDomain { VIBSMun = D("0.75") }).ToIBSMunTotal();
            Assert.Equal(D("0.75"), mun.VIBSMun);
            var estorno = EstornoCreditoAccumulator.From(new EstornoCreditoDomain { VIBSEstCred = D("3.00") }).Add(EstornoCreditoAccumulator.From(new EstornoCreditoDomain { VCBSEstCred = D("4.00") })).ToEstornoCreditoDomainTotal();
            Assert.Equal(D("3.00"), estorno.VIBSEstCred); Assert.Equal(D("4.00"), estorno.VCBSEstCred);
            var mono = MonofasiaTotalAccumulator.From(new MonofasiaDomain { GMonoPadrao = new MonofasiaPadraoDomain { VIBSMono = D("1.20"), VCBSMono = D("2.30") } }).ToMonofasiaTotal();
            Assert.Equal(D("1.20"), mono.VIBSMono); Assert.Equal(D("2.30"), mono.VCBSMono);
        }

        [Fact]
        public void AcumuladoresVaziosEAdicaoNulaMantemIdentidade()
        {
            var cbs = CBSTotalAccumulator.From(null, null); Assert.Same(cbs, cbs.Add(null));
            Assert.Equal(ExactDecimal.Zero, cbs.ToCBSTotal().VCBS);
            var uf = IBSUFTotalAccumulator.From(null); Assert.Same(uf, uf.Add(null));
            Assert.Equal(ExactDecimal.Zero, uf.ToIBSUFTotal().VIBSUF);
            var mun = IBSMunTotalAccumulator.From(null); Assert.Same(mun, mun.Add(null));
            Assert.Equal(ExactDecimal.Zero, mun.ToIBSMunTotal().VIBSMun);
            var mono = MonofasiaTotalAccumulator.From(null); Assert.Same(mono, mono.Add(null));
            Assert.Equal(ExactDecimal.Zero, mono.ToMonofasiaTotal().VIBSMonoReten);
            var estorno = EstornoCreditoAccumulator.From(null); Assert.Same(estorno, estorno.Add(null));
            Assert.Equal(ExactDecimal.Zero, estorno.ToEstornoCreditoDomainTotal().VCBSEstCred);
        }

        [Fact]
        public void TotaisIncluemCreditoSemCbsEValoresPublicadosDoItem()
        {
            var grupo = new GrupoIBSCBSDomain { VBC = D("100.00"), VIBS = D("3.25"), GIBSUF = new IBSUFDomain { VIBSUF = D("2.00") }, GIBSMun = new IBSMunDomain { VIBSMun = D("1.25") } };
            var ibscbs = new IBSCBSDomain { GIBSCBS = grupo, GCredPresOper = new CreditoPresumidoOperacaoDomain { GCBSCredPres = new IBSCBSCreditoPresumidoDomain { VCredPres = D("0.50") }, GIBSCredPres = new IBSCBSCreditoPresumidoDomain { VCredPres = D("0.25") } }, GEstornoCred = new EstornoCreditoDomain { VIBSEstCred = D("0.10") } };
            var item = ObjetoDomain.Builder().NObj(1).TribCalc(TributosDomain.Builder().IBSCBS(ibscbs).Build()).Build();
            var total = ValoresTotaisDomain.Create(new List<ObjetoDomain> { item }).TribCalc.IBSCBSTot;
            Assert.Equal(D("100.00"), total.VBCIBSCBS); Assert.Equal(D("3.25"), total.GIBS.VIBS);
            Assert.Equal(D("0.25"), total.GIBS.VCredPres); Assert.Equal(D("0.50"), total.GCBS.VCredPres);
            Assert.Equal(D("0.10"), total.GEstornoCred.VIBSEstCred);
            Assert.NotNull(total.GMono); Assert.Equal(ExactDecimal.Zero, total.GMono.VCBSMono);
        }
    }
}
