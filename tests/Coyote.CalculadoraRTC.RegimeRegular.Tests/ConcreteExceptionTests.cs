using System;
using Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception;
using Xunit;

namespace Coyote.CalculadoraRTC.RegimeRegular.Tests
{
    public class ConcreteExceptionTests
    {
        [Fact]
        public void Teste_NcmNaoVinculadaException()
        {
            string ncm = "24021000";
            string cClassTrib = "200003";
            string tributo = "CBS e IBS";
            var ex = Assert.Throws<NcmNaoVinculadaException>((Action)(() => { throw new NcmNaoVinculadaException(ncm, cClassTrib, tributo); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_ClassificacaoTributariaNaoEncontradaException()
        {
            string cClassTrib = "200003";
            string tributo = "CBS e IBS";
            DateTime data = new DateTime(2026, 1, 1);
            var ex = Assert.Throws<ClassificacaoTributariaNaoEncontradaException>((Action)(() => { throw new ClassificacaoTributariaNaoEncontradaException(cClassTrib, tributo, data); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_TipoAliquotaDesconhecidoException()
        {
            string cClassTrib = "000001";
            string tipoAliquota = "Padrão";
            string cst = "000";
            var ex = Assert.Throws<TipoAliquotaDesconhecidoException>((Action)(() => { throw new TipoAliquotaDesconhecidoException(tipoAliquota, cClassTrib, cst); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_AliquotaAdRemNaoEncontradaException()
        {
            string ncm = "24021000";
            long idTributo = 2L;
            DateTime data = new DateTime(2026, 1, 1);
            var ex = Assert.Throws<AliquotaAdRemNaoEncontradaException>((Action)(() => { throw new AliquotaAdRemNaoEncontradaException(ncm, idTributo, data); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_SituacaoTributariaNaoEncontradaException()
        {
            string codigo = "555";
            string tributo = "CBS e IBS";
            DateTime data = new DateTime(2026, 1, 1);
            var ex = Assert.Throws<SituacaoTributariaNaoEncontradaException>((Action)(() => { throw new SituacaoTributariaNaoEncontradaException(codigo, tributo, data); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_NomenclaturaException()
        {
            var ex = Assert.Throws<NomenclaturaException>((Action)(() => { throw new NomenclaturaException("Só se aplica a IBS..."); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_NbsNaoVinculadaException()
        {
            string nbs = "114052200";
            string cClassTrib = "000001";
            string tributo = "CBS e IBS";
            var ex = Assert.Throws<NbsNaoVinculadaException>((Action)(() => { throw new NbsNaoVinculadaException(nbs, cClassTrib, tributo); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_PercentualReducaoNaoEncontradoException()
        {
            long id = 1L;
            DateTime data = new DateTime(2026, 1, 1);
            var ex = Assert.Throws<PercentualReducaoNaoEncontradoException>((Action)(() => { throw new PercentualReducaoNaoEncontradoException(id, data); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_IncompatibilidadeSuspensaoException()
        {
            string cClassTrib = "550001";
            string cst = "550";
            var ex = Assert.Throws<IncompatibilidadeSuspensaoException>((Action)(() => { throw new IncompatibilidadeSuspensaoException(cClassTrib, cst); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_TratamentoClassificacaoNaoEncontradoException()
        {
            long id = 1L;
            DateTime data = new DateTime(2026, 1, 1);
            var ex = Assert.Throws<TratamentoClassificacaoNaoEncontradoException>((Action)(() => { throw new TratamentoClassificacaoNaoEncontradoException(id, data); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_ImpostoSeletivoNaoInformadoException()
        {
            string ncm = "24021000";
            DateTime data = new DateTime(2026, 1, 1);
            var ex = Assert.Throws<ImpostoSeletivoNaoInformadoException>((Action)(() => { throw new ImpostoSeletivoNaoInformadoException("NCM", ncm, data); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_NcmNaoEncontradaException()
        {
            string ncm = "24021000";
            DateTime data = new DateTime(2026, 1, 1);
            var ex = Assert.Throws<NcmNaoEncontradaException>((Action)(() => { throw new NcmNaoEncontradaException(ncm, data); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_AliquotaReferenciaNaoEncontradaException()
        {
            long idTributo = 2L;
            DateTime data = new DateTime(2026, 1, 1);
            var ex = Assert.Throws<AliquotaReferenciaNaoEncontradaException>((Action)(() => { throw new AliquotaReferenciaNaoEncontradaException(idTributo, data); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_DesoneracaoNaoInformadaException()
        {
            string cClassTrib = "550001";
            string cst = "550";
            var ex = Assert.Throws<TributacaoRegularNaoInformadaException>((Action)(() => { throw new TributacaoRegularNaoInformadaException(cClassTrib, cst); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_DesoneracaoInformadaIndevidamenteException()
        {
            string cClassTrib = "000001";
            string cst = "000";
            var ex = Assert.Throws<TributacaoRegularInformadaIndevidamenteException>((Action)(() => { throw new TributacaoRegularInformadaIndevidamenteException(cClassTrib, cst); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_FundamentacaoClassificacaoNaoEncontradaException()
        {
            long id = 1L;
            DateTime data = new DateTime(2026, 1, 1);
            var ex = Assert.Throws<FundamentacaoClassificacaoNaoEncontradaException>((Action)(() => { throw new FundamentacaoClassificacaoNaoEncontradaException(id, data); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_ImpostoSeletivoInformadoIndevidamenteException()
        {
            string ncm = "09024000";
            DateTime data = new DateTime(2026, 1, 1);
            var ex = Assert.Throws<ImpostoSeletivoInformadoIndevidamenteException>((Action)(() => { throw new ImpostoSeletivoInformadoIndevidamenteException(ncm, data); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_NbsNaoEncontradaException()
        {
            string nbs = "999999999";
            DateTime data = new DateTime(2026, 1, 1);
            var ex = Assert.Throws<NbsNaoEncontradaException>((Action)(() => { throw new NbsNaoEncontradaException(nbs, data); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_MunicipioNaoPertencenteException()
        {
            long idMunicipio = 430192L;
            string siglaUf = "RJ";
            var ex = Assert.Throws<MunicipioNaoPertencenteException>((Action)(() => { throw new MunicipioNaoPertencenteException(idMunicipio, siglaUf); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_UfNaoEncontradaException()
        {
            string siglaUf = "RJ";
            var ex = Assert.Throws<UfNaoEncontradaException>((Action)(() => { throw new UfNaoEncontradaException(siglaUf); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_ErroAvaliadorExpressaoAritmeticaException()
        {
            string erro = "Operador inválido";
            var ex = Assert.Throws<ErroAvaliadorExpressaoAritmeticaException>((Action)(() => { throw new ErroAvaliadorExpressaoAritmeticaException(erro); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_MunicipioNaoEncontradoException()
        {
            long id = 9999999L;
            var ex = Assert.Throws<MunicipioNaoEncontradoException>((Action)(() => { throw new MunicipioNaoEncontradoException(id); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_ErroInternoSistemaException()
        {
            string mensagem = "Erro interno no sistema";
            var ex = Assert.Throws<ErroInternoSistemaException>((Action)(() => { throw new ErroInternoSistemaException(mensagem); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_FormaAplicacaoNaoDefinidaException()
        {
            var ex = Assert.Throws<FormaAplicacaoNaoDefinidaException>((Action)(() => { throw new FormaAplicacaoNaoDefinidaException(); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_NcmNbsSimultaneasException()
        {
            var ex = Assert.Throws<NcmNbsSimultaneasException>((Action)(() => { throw new NcmNbsSimultaneasException(); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_NcmCompletoNaoInformadoException()
        {
            var ex = Assert.Throws<NcmCompletoNaoInformadoException>((Action)(() => { throw new NcmCompletoNaoInformadoException(); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_NbsCompletoNaoInformadoException()
        {
            var ex = Assert.Throws<NbsCompletoNaoInformadoException>((Action)(() => { throw new NbsCompletoNaoInformadoException(); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_CampoInvalidoException()
        {
            string msg = "Campo inválido";
            var ex = Assert.Throws<CampoInvalidoException>((Action)(() => { throw new CampoInvalidoException(msg); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_TipoDfeNaoEncontradoException()
        {
            int tpDoc = 99;
            DateTime data = new DateTime(2026, 1, 1);
            var ex = Assert.Throws<TipoDfeNaoEncontradoException>((Action)(() => { throw new TipoDfeNaoEncontradoException(tpDoc, data); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_ClassificacaoTributariaNaoVinculadaTipoDfeException()
        {
            string cClassTrib = "200044";
            int tpDoc = 55;
            string tributos = "CBS e IBS";
            var ex = Assert.Throws<ClassificacaoTributariaNaoVinculadaTipoDfeException>((Action)(() => { throw new ClassificacaoTributariaNaoVinculadaTipoDfeException(cClassTrib, tpDoc, tributos); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_NomenclaturaIncompativelTipoDfeException()
        {
            var ex = Assert.Throws<NomenclaturaIncompativelTipoDfeException>((Action)(() => { throw new NomenclaturaIncompativelTipoDfeException("NBS", "200043", "NFe"); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_NomenclaturaNaoPermitidaTipoDfeException()
        {
            var ex = Assert.Throws<NomenclaturaNaoPermitidaTipoDfeException>((Action)(() => { throw new NomenclaturaNaoPermitidaTipoDfeException("200044", "NFCom"); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_ImpostoSeletivoNaoAdmitidoTipoDfeException()
        {
            var ex = Assert.Throws<ImpostoSeletivoNaoAdmitidoTipoDfeException>((Action)(() => { throw new ImpostoSeletivoNaoAdmitidoTipoDfeException(62, "NCM", "24021000"); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_NomenclaturaObrigatoriaNaoInformadaException()
        {
            var ex = Assert.Throws<NomenclaturaObrigatoriaNaoInformadaException>((Action)(() => { throw new NomenclaturaObrigatoriaNaoInformadaException("200043", "NFSe"); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
        [Fact]
        public void Teste_ClassificacaoTributariaNaoVinculadaSituacaoTributariaException()
        {
            string cClassTrib = "000020";
            string cst = "000";
            string tributo = "Imposto Seletivo";
            var ex = Assert.Throws<ClassificacaoTributariaNaoVinculadaSituacaoTributariaException>((Action)(() => { throw new ClassificacaoTributariaNaoVinculadaSituacaoTributariaException(cClassTrib, cst, tributo); }));
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }
    }
}
