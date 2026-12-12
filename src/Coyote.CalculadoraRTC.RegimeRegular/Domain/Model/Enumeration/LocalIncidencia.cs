// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Enumeration
{
    public sealed class LocalIncidencia
    {
        public static readonly LocalIncidencia LOCAL_1 = new LocalIncidencia(1, "Endereço do Destinatário");
        public static readonly LocalIncidencia LOCAL_2 = new LocalIncidencia(2, "Endereço do Tomador/Adquirente");
        public static readonly LocalIncidencia LOCAL_3 = new LocalIncidencia(3, "Estabelecimento do Prestador/Fornecedor");
        public static readonly LocalIncidencia LOCAL_4 = new LocalIncidencia(4, "Local da Prestação");
        public static readonly LocalIncidencia LOCAL_5 = new LocalIncidencia(5, "Local do Evento");
        public static readonly LocalIncidencia LOCAL_6 = new LocalIncidencia(6, "Localidade do Imóvel");
        public static readonly LocalIncidencia LOCAL_7 = new LocalIncidencia(7, "Localização do Trecho");
        private static readonly LocalIncidencia[] TodosValores = { LOCAL_1, LOCAL_2, LOCAL_3, LOCAL_4, LOCAL_5, LOCAL_6, LOCAL_7 };
        private LocalIncidencia(int codigo, string descricao) { Codigo = codigo; Descricao = descricao; }
        public int Codigo { get; private set; }
        public string Descricao { get; private set; }
        public override string ToString()
        {
            if (this == LOCAL_1) return "LOCAL_1";
            if (this == LOCAL_2) return "LOCAL_2";
            if (this == LOCAL_3) return "LOCAL_3";
            if (this == LOCAL_4) return "LOCAL_4";
            if (this == LOCAL_5) return "LOCAL_5";
            if (this == LOCAL_6) return "LOCAL_6";
            if (this == LOCAL_7) return "LOCAL_7";
            return base.ToString();
        }
        public static LocalIncidencia[] Values() { return (LocalIncidencia[])TodosValores.Clone(); }
        public static LocalIncidencia FromCodigo(int codigo)
        {
            foreach (var item in TodosValores) if (item.Codigo == codigo) return item;
            throw new ArgumentException("Código inválido: " + codigo);
        }
        public static LocalIncidencia ValueOf(string nome)
        {
            if (nome == null) throw new System.ArgumentNullException("nome");
            if (nome == "LOCAL_1") return LOCAL_1;
            if (nome == "LOCAL_2") return LOCAL_2;
            if (nome == "LOCAL_3") return LOCAL_3;
            if (nome == "LOCAL_4") return LOCAL_4;
            if (nome == "LOCAL_5") return LOCAL_5;
            if (nome == "LOCAL_6") return LOCAL_6;
            if (nome == "LOCAL_7") return LOCAL_7;
            throw new System.ArgumentException("Enum desconhecido: " + nome);
        }
    }
}
