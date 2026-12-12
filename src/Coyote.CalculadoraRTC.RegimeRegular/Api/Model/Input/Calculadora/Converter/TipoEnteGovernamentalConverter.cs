using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.Calculadora.Enumeration;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.Calculadora.Converter
{
    public sealed class TipoEnteGovernamentalConverter
    {
        public TipoEnteGovernamental Convert(int? codigo) { return TipoEnteGovernamental.FromCodigo(codigo); }
    }
}
