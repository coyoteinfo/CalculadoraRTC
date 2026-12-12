using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.BaseCalculo;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular;
using Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception;

namespace Coyote.CalculadoraRTC.RegimeRegular.Tests
{
public class BaseCalculoServiceTests
{
    private static ExactDecimal D(string value) => ExactDecimal.Parse(value);

    [Fact]
    public void CibsSomaEDeduzSemArredondar()
    {
        var input = new BaseCalculoCibsInput { AnoFatoGerador = 2026, ValorBem = D("100.005"), Frete = D("10.01"), Pis = D("1.002") };
        Assert.Equal("109.013", new BaseCalculoService().CalcularCibs(input).ToString());
    }

    [Fact]
    public void IsConsideraBonificacaoEDevolucao()
    {
        var input = new BaseCalculoISMercadoriasInput { AnoFatoGerador = 2027, ValorBem = D("100.00"), Bonificacao = D("10.00"), DevolucaoVendas = D("5.00") };
        Assert.Equal("85.00", new BaseCalculoService().CalcularISMercadorias(input).ToString());
    }

    [Fact]
    public void ImpostosExtintosSaoIndicadosEmOrdem()
    {
        var input = new BaseCalculoCibsInput { AnoFatoGerador = 2027, Pis = D("1"), Cofins = D("1") };
        var error = Assert.Throws<CampoInvalidoException>(() => new BaseCalculoService().CalcularCibs(input));
        Assert.Equal("Os seguintes campos não podem ser informados a partir de 2027: COFINS, PIS", error.Message);
    }

    [Fact]
    public void BaseNegativaEFatoGeradorAnteriorSaoRejeitados()
    {
        var service = new BaseCalculoService();
        Assert.Throws<CampoInvalidoException>(() => service.CalcularISMercadorias(new BaseCalculoISMercadoriasInput { AnoFatoGerador = 2026 }));
        Assert.Throws<CampoInvalidoException>(() => service.CalcularISMercadorias(new BaseCalculoISMercadoriasInput { AnoFatoGerador = 2027, Ipi = D("1") }));
    }
}
}
