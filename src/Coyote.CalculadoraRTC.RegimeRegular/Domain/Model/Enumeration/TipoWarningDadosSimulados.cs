namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Enumeration
{
    public sealed class TipoWarningDadosSimulados
    {
        public static readonly TipoWarningDadosSimulados CASO_GERAL = new TipoWarningDadosSimulados("CASO_GERAL", 1);
        public static readonly TipoWarningDadosSimulados CASO_COMPRAS_GOVERNAMENTAIS = new TipoWarningDadosSimulados("CASO_COMPRAS_GOVERNAMENTAIS", 2);
        public static readonly TipoWarningDadosSimulados CASO_IMPOSTO_SELETIVO = new TipoWarningDadosSimulados("CASO_IMPOSTO_SELETIVO", 3);
        public static readonly TipoWarningDadosSimulados CASO_COMPRAS_GOVERNAMENTAIS_IS = new TipoWarningDadosSimulados("CASO_COMPRAS_GOVERNAMENTAIS_IS", 4);
        public static readonly TipoWarningDadosSimulados CASO_ALIQUOTAS_FICTICIAS = new TipoWarningDadosSimulados("CASO_ALIQUOTAS_FICTICIAS", 5);
        public static readonly TipoWarningDadosSimulados CASO_CALCULOS_SIMULADOS = new TipoWarningDadosSimulados("CASO_CALCULOS_SIMULADOS", 6);
        private readonly string nome;
        private TipoWarningDadosSimulados(string nome, int valor) { this.nome = nome; Valor = valor; }
        public int Valor { get; private set; }
        public override string ToString() { return nome; }
        public static TipoWarningDadosSimulados[] Values() { return new[] { CASO_GERAL, CASO_COMPRAS_GOVERNAMENTAIS, CASO_IMPOSTO_SELETIVO, CASO_COMPRAS_GOVERNAMENTAIS_IS, CASO_ALIQUOTAS_FICTICIAS, CASO_CALCULOS_SIMULADOS }; }
        public static TipoWarningDadosSimulados ValueOf(string nome)
        {
            if (nome == null) throw new System.ArgumentNullException("nome");
            if (nome == "CASO_GERAL") return CASO_GERAL;
            if (nome == "CASO_COMPRAS_GOVERNAMENTAIS") return CASO_COMPRAS_GOVERNAMENTAIS;
            if (nome == "CASO_IMPOSTO_SELETIVO") return CASO_IMPOSTO_SELETIVO;
            if (nome == "CASO_COMPRAS_GOVERNAMENTAIS_IS") return CASO_COMPRAS_GOVERNAMENTAIS_IS;
            if (nome == "CASO_ALIQUOTAS_FICTICIAS") return CASO_ALIQUOTAS_FICTICIAS;
            if (nome == "CASO_CALCULOS_SIMULADOS") return CASO_CALCULOS_SIMULADOS;
            throw new System.ArgumentException("Enum desconhecido: " + nome);
        }
    }
}
