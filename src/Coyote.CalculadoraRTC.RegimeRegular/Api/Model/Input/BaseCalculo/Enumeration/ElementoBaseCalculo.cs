// Adaptado da Receita Federal do Brasil, MIT (2026).
using System.Collections.Generic;
using System.Globalization;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.BaseCalculo.Enumeration
{
    public sealed class ElementoBaseCalculo
    {
        public static readonly ElementoBaseCalculo V_PROD = new ElementoBaseCalculo("V_PROD", "vProd", BaseCalculoOperacao.SOMA, new[] { BaseCalculoBase.RG, BaseCalculoBase.IS, BaseCalculoBase.SN }, null, 2026, 2033, new[] { 55, 65 });
        public static readonly ElementoBaseCalculo V_FRETE = new ElementoBaseCalculo("V_FRETE", "vFrete", BaseCalculoOperacao.SOMA, new[] { BaseCalculoBase.RG, BaseCalculoBase.IS, BaseCalculoBase.SN }, null, 2026, 2033, new[] { 55, 65 });
        public static readonly ElementoBaseCalculo V_SEG = new ElementoBaseCalculo("V_SEG", "vSeg", BaseCalculoOperacao.SOMA, new[] { BaseCalculoBase.RG, BaseCalculoBase.IS, BaseCalculoBase.SN }, null, 2026, 2033, new[] { 55, 65 });
        public static readonly ElementoBaseCalculo V_OUTRO = new ElementoBaseCalculo("V_OUTRO", "vOutro", BaseCalculoOperacao.SOMA, new[] { BaseCalculoBase.RG, BaseCalculoBase.IS, BaseCalculoBase.SN }, null, 2026, 2033, new[] { 55, 65 });
        public static readonly ElementoBaseCalculo V_II = new ElementoBaseCalculo("V_II", "vII", BaseCalculoOperacao.SOMA, new[] { BaseCalculoBase.RG, BaseCalculoBase.IS }, BaseCalculoNatureza.BEM, 2026, 2033, new[] { 55 });
        public static readonly ElementoBaseCalculo V_IS = new ElementoBaseCalculo("V_IS", "vIS", BaseCalculoOperacao.SOMA, new[] { BaseCalculoBase.RG, BaseCalculoBase.SN }, null, 2027, 2033, new[] { 55, 65 });
        public static readonly ElementoBaseCalculo V_DESC = new ElementoBaseCalculo("V_DESC", "vDesc", BaseCalculoOperacao.SUBTRAI, new[] { BaseCalculoBase.RG, BaseCalculoBase.IS, BaseCalculoBase.SN }, null, 2026, 2033, new[] { 55, 65 });
        public static readonly ElementoBaseCalculo V_PIS = new ElementoBaseCalculo("V_PIS", "vPIS", BaseCalculoOperacao.SUBTRAI, new[] { BaseCalculoBase.RG, BaseCalculoBase.IS }, null, 2026, 2026, new[] { 55, 65 });
        public static readonly ElementoBaseCalculo V_COFINS = new ElementoBaseCalculo("V_COFINS", "vCOFINS", BaseCalculoOperacao.SUBTRAI, new[] { BaseCalculoBase.RG, BaseCalculoBase.IS }, null, 2026, 2026, new[] { 55, 65 });
        public static readonly ElementoBaseCalculo V_ICMS = new ElementoBaseCalculo("V_ICMS", "vICMS", BaseCalculoOperacao.SUBTRAI, new[] { BaseCalculoBase.RG, BaseCalculoBase.IS }, BaseCalculoNatureza.BEM, 2026, 2032, new[] { 55, 65 });
        public static readonly ElementoBaseCalculo V_ICMS_UF_DEST = new ElementoBaseCalculo("V_ICMS_UF_DEST", "vICMSUFDest", BaseCalculoOperacao.SUBTRAI, new[] { BaseCalculoBase.RG, BaseCalculoBase.IS }, BaseCalculoNatureza.BEM, 2026, 2032, new[] { 55 });
        public static readonly ElementoBaseCalculo V_FCP = new ElementoBaseCalculo("V_FCP", "vFCP", BaseCalculoOperacao.SUBTRAI, new[] { BaseCalculoBase.RG, BaseCalculoBase.IS }, BaseCalculoNatureza.BEM, 2026, 2032, new[] { 55, 65 });
        public static readonly ElementoBaseCalculo V_FCP_UF_DEST = new ElementoBaseCalculo("V_FCP_UF_DEST", "vFCPUFDest", BaseCalculoOperacao.SUBTRAI, new[] { BaseCalculoBase.RG, BaseCalculoBase.IS }, BaseCalculoNatureza.BEM, 2026, 2032, new[] { 55 });
        public static readonly ElementoBaseCalculo V_ICMS_MONO = new ElementoBaseCalculo("V_ICMS_MONO", "vICMSMono", BaseCalculoOperacao.SUBTRAI, new[] { BaseCalculoBase.RG, BaseCalculoBase.IS }, BaseCalculoNatureza.BEM, 2026, 2032, new[] { 55, 65 });
        public static readonly ElementoBaseCalculo V_ISSQN = new ElementoBaseCalculo("V_ISSQN", "vISSQN", BaseCalculoOperacao.SUBTRAI, new[] { BaseCalculoBase.RG, BaseCalculoBase.IS }, BaseCalculoNatureza.SERVICO, 2026, 2032, new[] { 55, 65 });
        private static readonly ElementoBaseCalculo[] itens = { V_PROD, V_FRETE, V_SEG, V_OUTRO, V_II, V_IS, V_DESC, V_PIS, V_COFINS, V_ICMS, V_ICMS_UF_DEST, V_FCP, V_FCP_UF_DEST, V_ICMS_MONO, V_ISSQN };
        private readonly string nome;
        private readonly HashSet<BaseCalculoBase> bases;
        private readonly HashSet<int> tiposDocumentoValidos;
        private ElementoBaseCalculo(string nome, string tag, BaseCalculoOperacao operacao, BaseCalculoBase[] bases, BaseCalculoNatureza natureza, int inicio, int fim, int[] documentos)
        {
            this.nome = nome; Tag = tag; Operacao = operacao; this.bases = new HashSet<BaseCalculoBase>(bases);
            Natureza = natureza; AnoInicioVigencia = inicio; AnoFimVigencia = fim; tiposDocumentoValidos = new HashSet<int>(documentos);
        }
        public string Tag { get; private set; }
        public BaseCalculoOperacao Operacao { get; private set; }
        public ISet<BaseCalculoBase> Bases { get { return new HashSet<BaseCalculoBase>(bases); } }
        public BaseCalculoNatureza Natureza { get; private set; }
        public int AnoInicioVigencia { get; private set; }
        public int AnoFimVigencia { get; private set; }
        public ISet<int> TiposDocumentoValidos { get { return new HashSet<int>(tiposDocumentoValidos); } }
        public bool IsValidoParaTipoDocumento(int documento) { return tiposDocumentoValidos.Contains(documento); }
        public bool CampoCompoeBase(int ano, BaseCalculoNatureza natureza, int documento)
        { return ano >= AnoInicioVigencia && ano <= AnoFimVigencia && (Natureza == null || Natureza == natureza) && tiposDocumentoValidos.Contains(documento); }
        public string MotivoNaoComposicao(int ano, BaseCalculoNatureza natureza, int documento)
        {
            if (ano < AnoInicioVigencia || ano > AnoFimVigencia)
                return string.Format(CultureInfo.InvariantCulture, "Campo {0} não compõe as bases para o ano {1} (vigência {2}–{3}) e foi ignorado no cálculo", Tag, ano, AnoInicioVigencia, AnoFimVigencia);
            if (Natureza != null && Natureza != natureza)
                return string.Format(CultureInfo.InvariantCulture, "Campo {0} não compõe as bases para a natureza {1} (aplicável apenas a {2}) e foi ignorado no cálculo", Tag, natureza == null ? "null" : natureza.ToString(), Natureza);
            if (!tiposDocumentoValidos.Contains(documento))
                return string.Format(CultureInfo.InvariantCulture, "Campo {0} não compõe as bases para o documento modelo {1} e foi ignorado no cálculo", Tag, documento);
            return null;
        }
        public bool AplicaBase(BaseCalculoBase valor) { return bases.Contains(valor); }
        public override string ToString() { return nome; }
        public static ElementoBaseCalculo[] Values() { return (ElementoBaseCalculo[])itens.Clone(); }
        public static ISet<ElementoBaseCalculo> Todos() { return new HashSet<ElementoBaseCalculo>(itens); }
        public static ElementoBaseCalculo ValueOf(string nome)
        {
            if (nome == null) throw new System.ArgumentNullException("nome");
            if (nome == "V_PROD") return V_PROD;
            if (nome == "V_FRETE") return V_FRETE;
            if (nome == "V_SEG") return V_SEG;
            if (nome == "V_OUTRO") return V_OUTRO;
            if (nome == "V_II") return V_II;
            if (nome == "V_IS") return V_IS;
            if (nome == "V_DESC") return V_DESC;
            if (nome == "V_PIS") return V_PIS;
            if (nome == "V_COFINS") return V_COFINS;
            if (nome == "V_ICMS") return V_ICMS;
            if (nome == "V_ICMS_UF_DEST") return V_ICMS_UF_DEST;
            if (nome == "V_FCP") return V_FCP;
            if (nome == "V_FCP_UF_DEST") return V_FCP_UF_DEST;
            if (nome == "V_ICMS_MONO") return V_ICMS_MONO;
            if (nome == "V_ISSQN") return V_ISSQN;
            throw new System.ArgumentException("Enum desconhecido: " + nome);
        }
    }
}
