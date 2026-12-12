using System.Collections.Generic;

namespace Coyote.CalculadoraRTC.RegimeRegular.Models.Output
{
    public class ResultadoOperacao
    {
        public List<ResultadoItem> Itens { get; set; } = new List<ResultadoItem>();
        public ResultadoTotais Totais { get; set; }
        public List<ErroCalculo> ErrosGlobais { get; set; } = new List<ErroCalculo>();
        public List<string> Avisos { get; set; } = new List<string>();
    }
}
