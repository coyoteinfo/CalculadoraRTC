// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Enumeration
{
    public sealed class NomenclaturaResultEnum
    {
        public static readonly NomenclaturaResultEnum SEM = new NomenclaturaResultEnum("SEM", "SEM");
        public static readonly NomenclaturaResultEnum NCM = new NomenclaturaResultEnum("NCM", "NCM");
        public static readonly NomenclaturaResultEnum NBS = new NomenclaturaResultEnum("NBS", "NBS");
        public static readonly NomenclaturaResultEnum MISTO = new NomenclaturaResultEnum("MISTO", "MISTO");
        public static readonly NomenclaturaResultEnum EXCECAO_NCM = new NomenclaturaResultEnum("EXCECAO_NCM", "EXCECAO_NCM");
        public static readonly NomenclaturaResultEnum EXCECAO_NBS = new NomenclaturaResultEnum("EXCECAO_NBS", "EXCECAO_NBS");
        private static readonly NomenclaturaResultEnum[] TodosValores = { SEM, NCM, NBS, MISTO, EXCECAO_NCM, EXCECAO_NBS };
        private readonly string nomeConstante;
        private NomenclaturaResultEnum(string nome, string valor) { nomeConstante = nome; Value = valor; }
        public string Value { get; private set; }
        public static NomenclaturaResultEnum[] Values() { return (NomenclaturaResultEnum[])TodosValores.Clone(); }
        public override string ToString() { return nomeConstante; }
        public static NomenclaturaResultEnum ValueOf(string nome)
        {
            if (nome == null) throw new System.ArgumentNullException("nome");
            if (nome == "SEM") return SEM;
            if (nome == "NCM") return NCM;
            if (nome == "NBS") return NBS;
            if (nome == "MISTO") return MISTO;
            if (nome == "EXCECAO_NCM") return EXCECAO_NCM;
            if (nome == "EXCECAO_NBS") return EXCECAO_NBS;
            throw new System.ArgumentException("Enum desconhecido: " + nome);
        }
    }
}
