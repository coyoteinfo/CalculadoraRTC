using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.Calculadora.Enumeration;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.Calculadora.Converter
{
    public sealed class TipoOperacaoGovernamentalConverter
    {
        public TipoOperacaoGovernamental Convert(int? codigo) { return TipoOperacaoGovernamental.FromCodigo(codigo); }
    }
}
