// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Enumeration
{
    public sealed class LocalFornecimento
    {
        public static readonly LocalFornecimento LOCAL_1 = new LocalFornecimento(1, "Endereço diverso do fornecedor, adquirente ou destinatário");
        public static readonly LocalFornecimento LOCAL_2 = new LocalFornecimento(2, "Local da prestação do serviço diverso do estabelecimento do fornecedor");
        public static readonly LocalFornecimento LOCAL_3 = new LocalFornecimento(3, "Endereço do destinatário");
        public static readonly LocalFornecimento LOCAL_4 = new LocalFornecimento(4, "Endereço fornecido para entrega do bem");
        public static readonly LocalFornecimento LOCAL_5 = new LocalFornecimento(5, "Estabelecimento do fornecedor como local da prestação");
        public static readonly LocalFornecimento LOCAL_6 = new LocalFornecimento(6, "Local do porto como local da prestação");
        public static readonly LocalFornecimento LOCAL_7 = new LocalFornecimento(7, "Local da prestação correspondente à extensão da via explorada, proporcionalmente ao território dos entes tributantes");
        public static readonly LocalFornecimento LOCAL_8 = new LocalFornecimento(8, "Local da retirada do bem");
        public static readonly LocalFornecimento LOCAL_9 = new LocalFornecimento(9, "Local de início do transporte");
        public static readonly LocalFornecimento LOCAL_10 = new LocalFornecimento(10, "Local do domicílio principal do destinatário residente ou domiciliado no País, caso o adquirente não seja residente ou domiciliado no País");
        public static readonly LocalFornecimento LOCAL_11 = new LocalFornecimento(11, "Local do domicílio principal do adquirente residente ou domiciliado no País. Nas aquisições indicadas no art. 11, §4º, II, considera-se domicílio principal do adquirente o estabelecimento matriz");
        public static readonly LocalFornecimento LOCAL_12 = new LocalFornecimento(12, "local do domicílio principal do destinatário residente ou domiciliado no País");
        public static readonly LocalFornecimento LOCAL_13 = new LocalFornecimento(13, "Local do evento a que se refere o serviço");
        public static readonly LocalFornecimento LOCAL_14 = new LocalFornecimento(14, "Localidade do imóvel");
        public static readonly LocalFornecimento LOCAL_15 = new LocalFornecimento(15, "Estabelecimento do fornecedor como o local da entrega ou disponibilização do bem ao destinatário");
        public static readonly LocalFornecimento LOCAL_16 = new LocalFornecimento(16, "Local da realização da operação e sua retirada");
        public static readonly LocalFornecimento LOCAL_17 = new LocalFornecimento(17, "Endereço do destinatário fornecido para entrega ou disponibilização (assim considerado o destino final indicado pelo adquirente)");
        public static readonly LocalFornecimento LOCAL_18 = new LocalFornecimento(18, "Local onde se encontra o bem móvel material");
        public static readonly LocalFornecimento LOCAL_19 = new LocalFornecimento(19, "Local onde se encontra o bem móvel material (Local da retirada)");
        public static readonly LocalFornecimento LOCAL_20 = new LocalFornecimento(20, "Local do domicílio principal do adquirente (estabelecimento matriz)");
        public static readonly LocalFornecimento LOCAL_21 = new LocalFornecimento(21, "Domicílio principal do destinatário");
        public static readonly LocalFornecimento LOCAL_22 = new LocalFornecimento(22, "Local de instalação do terminal");
        public static readonly LocalFornecimento LOCAL_23 = new LocalFornecimento(23, "Local do domicílio principal do adquirente (assim considerada a matriz), nas aquisições realizadas de forma centralizada por contribuinte sujeito ao regime regular do IBS e da CBS que possui mais de um estabelecimento e que não estejam sujeitas a vedação à apropriação de créditos");
        public static readonly LocalFornecimento LOCAL_24 = new LocalFornecimento(24, "Local da entrega ou disponibilização");
        public static readonly LocalFornecimento LOCAL_25 = new LocalFornecimento(25, "Local do estabelecimento principal do adquirente (assim considerada a matriz), conforme §4º do art. 11");
        public static readonly LocalFornecimento LOCAL_26 = new LocalFornecimento(26, "Local do estabelecimento do agente ou de seus representados que figurem na posição devedora da liquidação financeira apurada pela Câmara de Comercialização de Energia Elétrica");
        public static readonly LocalFornecimento LOCAL_27 = new LocalFornecimento(27, "Local do estabelecimento principal do fornecedor");
        public static readonly LocalFornecimento LOCAL_28 = new LocalFornecimento(28, "Local do estabelecimento principal do adquirente");
        public static readonly LocalFornecimento LOCAL_29 = new LocalFornecimento(29, "Localidade do Imóvel (BICE)");
        private static readonly LocalFornecimento[] TodosValores = { LOCAL_1, LOCAL_2, LOCAL_3, LOCAL_4, LOCAL_5, LOCAL_6, LOCAL_7, LOCAL_8, LOCAL_9, LOCAL_10, LOCAL_11, LOCAL_12, LOCAL_13, LOCAL_14, LOCAL_15, LOCAL_16, LOCAL_17, LOCAL_18, LOCAL_19, LOCAL_20, LOCAL_21, LOCAL_22, LOCAL_23, LOCAL_24, LOCAL_25, LOCAL_26, LOCAL_27, LOCAL_28, LOCAL_29 };
        private LocalFornecimento(int codigo, string descricao) { Codigo = codigo; Descricao = descricao; }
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
            if (this == LOCAL_8) return "LOCAL_8";
            if (this == LOCAL_9) return "LOCAL_9";
            if (this == LOCAL_10) return "LOCAL_10";
            if (this == LOCAL_11) return "LOCAL_11";
            if (this == LOCAL_12) return "LOCAL_12";
            if (this == LOCAL_13) return "LOCAL_13";
            if (this == LOCAL_14) return "LOCAL_14";
            if (this == LOCAL_15) return "LOCAL_15";
            if (this == LOCAL_16) return "LOCAL_16";
            if (this == LOCAL_17) return "LOCAL_17";
            if (this == LOCAL_18) return "LOCAL_18";
            if (this == LOCAL_19) return "LOCAL_19";
            if (this == LOCAL_20) return "LOCAL_20";
            if (this == LOCAL_21) return "LOCAL_21";
            if (this == LOCAL_22) return "LOCAL_22";
            if (this == LOCAL_23) return "LOCAL_23";
            if (this == LOCAL_24) return "LOCAL_24";
            if (this == LOCAL_25) return "LOCAL_25";
            if (this == LOCAL_26) return "LOCAL_26";
            if (this == LOCAL_27) return "LOCAL_27";
            if (this == LOCAL_28) return "LOCAL_28";
            if (this == LOCAL_29) return "LOCAL_29";
            return base.ToString();
        }
        public static LocalFornecimento[] Values() { return (LocalFornecimento[])TodosValores.Clone(); }
        public static LocalFornecimento FromCodigo(int codigo)
        {
            foreach (var item in TodosValores) if (item.Codigo == codigo) return item;
            throw new ArgumentException("Código inválido: " + codigo);
        }
        public static LocalFornecimento ValueOf(string nome)
        {
            if (nome == null) throw new System.ArgumentNullException("nome");
            if (nome == "LOCAL_1") return LOCAL_1;
            if (nome == "LOCAL_2") return LOCAL_2;
            if (nome == "LOCAL_3") return LOCAL_3;
            if (nome == "LOCAL_4") return LOCAL_4;
            if (nome == "LOCAL_5") return LOCAL_5;
            if (nome == "LOCAL_6") return LOCAL_6;
            if (nome == "LOCAL_7") return LOCAL_7;
            if (nome == "LOCAL_8") return LOCAL_8;
            if (nome == "LOCAL_9") return LOCAL_9;
            if (nome == "LOCAL_10") return LOCAL_10;
            if (nome == "LOCAL_11") return LOCAL_11;
            if (nome == "LOCAL_12") return LOCAL_12;
            if (nome == "LOCAL_13") return LOCAL_13;
            if (nome == "LOCAL_14") return LOCAL_14;
            if (nome == "LOCAL_15") return LOCAL_15;
            if (nome == "LOCAL_16") return LOCAL_16;
            if (nome == "LOCAL_17") return LOCAL_17;
            if (nome == "LOCAL_18") return LOCAL_18;
            if (nome == "LOCAL_19") return LOCAL_19;
            if (nome == "LOCAL_20") return LOCAL_20;
            if (nome == "LOCAL_21") return LOCAL_21;
            if (nome == "LOCAL_22") return LOCAL_22;
            if (nome == "LOCAL_23") return LOCAL_23;
            if (nome == "LOCAL_24") return LOCAL_24;
            if (nome == "LOCAL_25") return LOCAL_25;
            if (nome == "LOCAL_26") return LOCAL_26;
            if (nome == "LOCAL_27") return LOCAL_27;
            if (nome == "LOCAL_28") return LOCAL_28;
            if (nome == "LOCAL_29") return LOCAL_29;
            throw new System.ArgumentException("Enum desconhecido: " + nome);
        }
    }
}
