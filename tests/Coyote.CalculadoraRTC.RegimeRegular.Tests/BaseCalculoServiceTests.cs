using Coyote.CalculadoraRTC.RegimeRegular.Models.Input;
using Coyote.CalculadoraRTC.RegimeRegular.Services;

namespace Coyote.CalculadoraRTC.RegimeRegular.Tests
{
    public sealed class BaseCalculoServiceTests
    {
        [Theory]
        [InlineData(2026, "185", "185")]
        [InlineData(2027, "198", "195")]
        [InlineData(2028, "198", "195")]
        [InlineData(2029, "198", "195")]
        [InlineData(2030, "198", "195")]
        [InlineData(2031, "198", "195")]
        [InlineData(2032, "198", "195")]
        [InlineData(2033, "203", "200")]
        public void AplicaVigenciaDosComponentesSemArredondamento(int ano, string regular, string seletivo)
        {
            var item = new ItemOperacao
            {
                Ncm = "12345678",
                ComponentesBaseCalculo = new ComponentesBaseCalculo
                {
                    VProd = 200m,
                    VPIS = 10m,
                    VICMS = 5m,
                    VIS = 3m
                },
                ImpostoSeletivo = new ImpostoSeletivoInput()
            };
            var avisos = new List<string>();

            new BaseCalculoService().Calcular(item, 55, ano, avisos);

            decimal esperadoRegular = decimal.Parse(regular, System.Globalization.CultureInfo.InvariantCulture);
            decimal esperadoSeletivo = decimal.Parse(seletivo, System.Globalization.CultureInfo.InvariantCulture);
            decimal isNoComponente = ano >= 2027 ? 3m : 0m;
            Assert.Equal(esperadoRegular - isNoComponente, item.BaseCalculo);
            Assert.Equal(esperadoSeletivo, item.ImpostoSeletivo.BaseCalculo);
        }

        [Fact]
        public void PreservaNaturezaModeloEAvisos()
        {
            var item = new ItemOperacao
            {
                Nbs = "112233445",
                ComponentesBaseCalculo = new ComponentesBaseCalculo
                {
                    VProd = 100m,
                    VII = 10m,
                    VICMS = 5m,
                    VISSQN = 7m
                }
            };
            var avisos = new List<string>();

            new BaseCalculoService().Calcular(item, 65, 2026, avisos);

            Assert.Equal(93m, item.BaseCalculo);
            Assert.Equal(2, avisos.Count);
        }

        [Fact]
        public void ComparaBasesExatasERejeitaNegativas()
        {
            var service = new BaseCalculoService();
            var item = new ItemOperacao
            {
                BaseCalculo = 10.01m,
                ComponentesBaseCalculo = new ComponentesBaseCalculo { VProd = 10.005m }
            };

            Assert.Throws<ErroProcessamentoException>(() => service.Calcular(item, 55, 2026, new List<string>()));
            item.BaseCalculo = null;
            item.ComponentesBaseCalculo.VDesc = 20m;
            Assert.Throws<ErroProcessamentoException>(() => service.Calcular(item, 55, 2026, new List<string>()));
        }

        [Fact]
        public void ReconciliaIsInformadoSemInclusaoDuplicada()
        {
            var item = new ItemOperacao
            {
                ComponentesBaseCalculo = new ComponentesBaseCalculo { VProd = 200m, VIS = 10m },
                ImpostoSeletivo = new ImpostoSeletivoInput { ImpostoInformado = 10m }
            };
            var avisos = new List<string>();

            new BaseCalculoService().Calcular(item, 55, 2027, avisos);

            Assert.Equal(210m, item.BaseCalculo);
            Assert.Equal(200m, item.ImpostoSeletivo.BaseCalculo);
            Assert.Contains(avisos, aviso => aviso.Contains("duplicada"));
        }
    }
}
