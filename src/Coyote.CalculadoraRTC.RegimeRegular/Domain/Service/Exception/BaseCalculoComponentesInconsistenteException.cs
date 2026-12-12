using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class BaseCalculoComponentesInconsistenteException : ValidacaoException
    {
        public const string CODIGO_ERRO = "REG-034";
        public BaseCalculoComponentesInconsistenteException(ExactDecimal declarada, ExactDecimal calculada)
            : base(FormatacaoMensagem.Formatar("A base de cálculo declarada (%s) diverge da base calculada a partir dos componentes informados (%s)", Texto(declarada), Texto(calculada))) { }

        private static string Texto(ExactDecimal valor)
        {
            var arredondado = TaxMath.RoundFiscalValue(valor);
            return valor.CompareTo(arredondado) == 0 ? TaxMath.FormatCurrency(valor) : valor.ToString();
        }
    }
}
