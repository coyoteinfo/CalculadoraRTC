using System;
using Coyote.CalculadoraRTC.RegimeRegular.Enums;

namespace Coyote.CalculadoraRTC.RegimeRegular.Services
{
    internal sealed class ErroProcessamentoException : Exception
    {
        internal ErroProcessamentoException(string codigo, string campo, string mensagem, EstadoItem estado)
            : base(mensagem)
        {
            Codigo = codigo;
            Campo = campo;
            Estado = estado;
        }

        internal string Codigo { get; private set; }
        internal string Campo { get; private set; }
        internal EstadoItem Estado { get; private set; }
    }
}
