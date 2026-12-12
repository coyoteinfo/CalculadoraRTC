using System;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class AliquotaNegativaException : ValidacaoException
    {
        public AliquotaNegativaException() : base("Alíquota não pode ter valor negativo") { }
        public AliquotaNegativaException(string tipoAliquota) : base(Mensagem(tipoAliquota)) { }
        private static string Mensagem(string tipo)
        {
            if (tipo == null) throw new ArgumentNullException("tipo");
            switch (tipo)
            {
                case "referencia": return "Alíquota de referência não pode ter valor negativo";
                case "padrao": return "Alíquota padrão não pode ter valor negativo";
                case "aplicavel": return "Alíquota aplicável resultante não pode ter valor negativo";
                default: return "Alíquota não pode ter valor negativo";
            }
        }
    }
}
