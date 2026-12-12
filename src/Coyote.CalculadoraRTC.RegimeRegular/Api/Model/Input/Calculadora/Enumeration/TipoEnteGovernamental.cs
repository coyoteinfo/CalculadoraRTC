// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.Calculadora.Enumeration
{
    public sealed class TipoEnteGovernamental
    {
        public static readonly TipoEnteGovernamental UNIAO = new TipoEnteGovernamental(1, "União");
        public static readonly TipoEnteGovernamental ESTADO = new TipoEnteGovernamental(2, "Estado");
        public static readonly TipoEnteGovernamental DISTRITO_FEDERAL = new TipoEnteGovernamental(3, "Distrito Federal");
        public static readonly TipoEnteGovernamental MUNICIPIO = new TipoEnteGovernamental(4, "Município");
        public static readonly TipoEnteGovernamental CONSORCIO_PUBLICO = new TipoEnteGovernamental(5, "Consórcio Público");
        public static readonly TipoEnteGovernamental COMITE_GESTOR_IBS = new TipoEnteGovernamental(6, "Comitê Gestor do IBS");
        private static readonly TipoEnteGovernamental[] TodosValores = { UNIAO, ESTADO, DISTRITO_FEDERAL, MUNICIPIO, CONSORCIO_PUBLICO, COMITE_GESTOR_IBS };
        private TipoEnteGovernamental(int codigo, string descricao) { Codigo = codigo; Descricao = descricao; }
        public int Codigo { get; private set; }
        public string Descricao { get; private set; }
        public override string ToString()
        {
            if (this == UNIAO) return "UNIAO";
            if (this == ESTADO) return "ESTADO";
            if (this == DISTRITO_FEDERAL) return "DISTRITO_FEDERAL";
            if (this == MUNICIPIO) return "MUNICIPIO";
            if (this == CONSORCIO_PUBLICO) return "CONSORCIO_PUBLICO";
            if (this == COMITE_GESTOR_IBS) return "COMITE_GESTOR_IBS";
            return base.ToString();
        }
        public static TipoEnteGovernamental[] Values() { return (TipoEnteGovernamental[])TodosValores.Clone(); }
        public static TipoEnteGovernamental FromCodigo(int? codigo)
        {
            foreach (var item in TodosValores) if (item.Codigo == codigo) return item;
            throw new InvalidOperationException("Tipo de ente governamental não mapeado");
        }
        public bool IsUniao() { return this == UNIAO; }
        public bool IsEstado() { return this == ESTADO || this == DISTRITO_FEDERAL; }
        public bool IsMunicipio() { return this == MUNICIPIO || this == CONSORCIO_PUBLICO || this == COMITE_GESTOR_IBS; }
        public static TipoEnteGovernamental ValueOf(string nome)
        {
            if (nome == null) throw new System.ArgumentNullException("nome");
            if (nome == "UNIAO") return UNIAO;
            if (nome == "ESTADO") return ESTADO;
            if (nome == "DISTRITO_FEDERAL") return DISTRITO_FEDERAL;
            if (nome == "MUNICIPIO") return MUNICIPIO;
            if (nome == "CONSORCIO_PUBLICO") return CONSORCIO_PUBLICO;
            if (nome == "COMITE_GESTOR_IBS") return COMITE_GESTOR_IBS;
            throw new System.ArgumentException("Enum desconhecido: " + nome);
        }
    }
}
