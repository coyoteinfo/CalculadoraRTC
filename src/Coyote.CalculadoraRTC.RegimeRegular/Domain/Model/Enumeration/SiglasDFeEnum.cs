// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Enumeration
{
    public sealed class SiglasDFeEnum
    {
        public static readonly SiglasDFeEnum NFEABI = new SiglasDFeEnum("NFEABI", "NFe ABI");
        public static readonly SiglasDFeEnum NFE = new SiglasDFeEnum("NFE", "NFe");
        public static readonly SiglasDFeEnum NFCE = new SiglasDFeEnum("NFCE", "NFCe");
        public static readonly SiglasDFeEnum CTE = new SiglasDFeEnum("CTE", "CTe");
        public static readonly SiglasDFeEnum CTEOS = new SiglasDFeEnum("CTEOS", "CTe OS");
        public static readonly SiglasDFeEnum CTESIMPLIFICADO = new SiglasDFeEnum("CTESIMPLIFICADO", "CT-e Simplificado");
        public static readonly SiglasDFeEnum BPE = new SiglasDFeEnum("BPE", "BPe");
        public static readonly SiglasDFeEnum BPETA = new SiglasDFeEnum("BPETA", "BPe TA");
        public static readonly SiglasDFeEnum BPETM = new SiglasDFeEnum("BPETM", "BPe TM");
        public static readonly SiglasDFeEnum NF3E = new SiglasDFeEnum("NF3E", "NF3e");
        public static readonly SiglasDFeEnum NFSE = new SiglasDFeEnum("NFSE", "NFSe");
        public static readonly SiglasDFeEnum NFSEVIA = new SiglasDFeEnum("NFSEVIA", "NFSe Via");
        public static readonly SiglasDFeEnum NFCOM = new SiglasDFeEnum("NFCOM", "NFCom");
        public static readonly SiglasDFeEnum DERE = new SiglasDFeEnum("DERE", "DERE");
        public static readonly SiglasDFeEnum DIR = new SiglasDFeEnum("DIR", "DIR");
        public static readonly SiglasDFeEnum DUIMP = new SiglasDFeEnum("DUIMP", "Duimp");
        public static readonly SiglasDFeEnum NFAG = new SiglasDFeEnum("NFAG", "NFAg");
        public static readonly SiglasDFeEnum NFGAS = new SiglasDFeEnum("NFGAS", "NFGas");
        private static readonly SiglasDFeEnum[] TodosValores = { NFEABI, NFE, NFCE, CTE, CTEOS, CTESIMPLIFICADO, BPE, BPETA, BPETM, NF3E, NFSE, NFSEVIA, NFCOM, DERE, DIR, DUIMP, NFAG, NFGAS };
        private readonly string nomeConstante;
        private SiglasDFeEnum(string nome, string valor) { nomeConstante = nome; Sigla = valor; }
        public string Sigla { get; private set; }
        public static SiglasDFeEnum[] Values() { return (SiglasDFeEnum[])TodosValores.Clone(); }
        public override string ToString() { return nomeConstante; }
        public string ChaveNormalizada { get { return nomeConstante; } }
        public static string NormalizarSigla(string sigla) { return sigla == null ? "" : System.Text.RegularExpressions.Regex.Replace(sigla.ToUpperInvariant(), @"[\s\-_]", ""); }
        public bool Corresponde(string sigla) { return nomeConstante == NormalizarSigla(sigla); }
        public static bool ContemSiglaNormalizada(string sigla) { string s = NormalizarSigla(sigla); foreach (var item in TodosValores) if (item.nomeConstante == s) return true; return false; }
        public static SiglasDFeEnum GetPorSiglaNormalizada(string sigla) { string s = NormalizarSigla(sigla); foreach (var item in TodosValores) if (item.nomeConstante == s) return item; throw new Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception.SiglaDFeNaoEncontradaException(sigla); }
        public static bool NcmAplicavel(string sigla) { string s = NormalizarSigla(sigla); return s == "NFSE" || s == "NFE" || s == "NFCE"; }
        public static bool NbsAplicavel(string sigla) { return NormalizarSigla(sigla) == "NFSE"; }
        public static bool ImpostoSeletivoAplicavel(string sigla) { string s = NormalizarSigla(sigla); return s == "NFE" || s == "NFCE"; }
        public static SiglasDFeEnum ValueOf(string nome)
        {
            if (nome == null) throw new System.ArgumentNullException("nome");
            if (nome == "NFEABI") return NFEABI;
            if (nome == "NFE") return NFE;
            if (nome == "NFCE") return NFCE;
            if (nome == "CTE") return CTE;
            if (nome == "CTEOS") return CTEOS;
            if (nome == "CTESIMPLIFICADO") return CTESIMPLIFICADO;
            if (nome == "BPE") return BPE;
            if (nome == "BPETA") return BPETA;
            if (nome == "BPETM") return BPETM;
            if (nome == "NF3E") return NF3E;
            if (nome == "NFSE") return NFSE;
            if (nome == "NFSEVIA") return NFSEVIA;
            if (nome == "NFCOM") return NFCOM;
            if (nome == "DERE") return DERE;
            if (nome == "DIR") return DIR;
            if (nome == "DUIMP") return DUIMP;
            if (nome == "NFAG") return NFAG;
            if (nome == "NFGAS") return NFGAS;
            throw new System.ArgumentException("Enum desconhecido: " + nome);
        }
    }
}
