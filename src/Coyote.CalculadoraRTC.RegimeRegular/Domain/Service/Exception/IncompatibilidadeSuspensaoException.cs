// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class IncompatibilidadeSuspensaoException : ValidacaoException
    {
        public IncompatibilidadeSuspensaoException(string cClassTrib, string cst) : base(FormatacaoMensagem.Formatar("Classificação tributária (cClassTrib) %s e situação tributária (CST) %s incompatíveis com suspensão", cClassTrib, cst)) { }
    }
}
