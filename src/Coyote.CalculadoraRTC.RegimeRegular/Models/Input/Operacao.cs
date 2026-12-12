using System;
using System.Collections.Generic;

namespace Coyote.CalculadoraRTC.RegimeRegular.Models.Input
{
    public class Operacao
    {
        public DateTime DataFatoGerador { get; set; }
        public int Municipio { get; set; }
        public string Uf { get; set; }
        public int? TipoDocumento { get; set; }
        public CompraGovernamental CompraGovernamental { get; set; }
        public List<ItemOperacao> Itens { get; set; } = new List<ItemOperacao>();
    }
}
