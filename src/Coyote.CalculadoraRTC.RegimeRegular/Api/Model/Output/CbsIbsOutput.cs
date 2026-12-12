// Adaptado da Receita Federal do Brasil, MIT (2026).
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Output
{
    [DataContract]
    public sealed class CbsIbsOutput
    {
        [DataMember(Name = "aliquota", EmitDefaultValue = false)]
        public ExactDecimal Aliquota { get; set; }
        [DataMember(Name = "baseCalculo", EmitDefaultValue = false)]
        public ExactDecimal BaseCalculo { get; set; }
        [DataMember(Name = "quantidade", EmitDefaultValue = false)]
        public ExactDecimal Quantidade { get; set; }
        [DataMember(Name = "tributoCalculado", EmitDefaultValue = false)]
        public ExactDecimal TributoCalculado { get; set; }
        [DataMember(Name = "tributoDevido", EmitDefaultValue = false)]
        public ExactDecimal TributoDevido { get; set; }
        [DataMember(Name = "grupoReducao", EmitDefaultValue = false)]
        public ReducaoAliquotaDomain GrupoReducao { get; set; }
        [DataMember(Name = "tributacaoRegular", EmitDefaultValue = false)]
        public TributacaoRegularOutput TributacaoRegular { get; set; }
        [DataMember(Name = "compraGovernamental", EmitDefaultValue = false)]
        public TributacaoCompraGovernamentalDomain CompraGovernamental { get; set; }
        [DataMember(Name = "grupoDiferimento", EmitDefaultValue = false)]
        public DiferimentoDomain GrupoDiferimento { get; set; }
        [DataMember(Name = "grupoMonofasia", EmitDefaultValue = false)]
        public GrupoMonofasiaOutput GrupoMonofasia { get; set; }
        public bool PossuiCompraGov() { return CompraGovernamental != null; }
        public override string ToString() { return "CbsIbsOutput(" + "aliquota=" + (Aliquota == null ? "null" : Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception.FormatacaoMensagem.Formatar("%s", Aliquota)) + ", " + "baseCalculo=" + (BaseCalculo == null ? "null" : Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception.FormatacaoMensagem.Formatar("%s", BaseCalculo)) + ", " + "quantidade=" + (Quantidade == null ? "null" : Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception.FormatacaoMensagem.Formatar("%s", Quantidade)) + ", " + "tributoCalculado=" + (TributoCalculado == null ? "null" : Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception.FormatacaoMensagem.Formatar("%s", TributoCalculado)) + ", " + "tributoDevido=" + (TributoDevido == null ? "null" : Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception.FormatacaoMensagem.Formatar("%s", TributoDevido)) + ", " + "grupoReducao=" + (GrupoReducao == null ? "null" : GrupoReducao.ToString()) + ", " + "tributacaoRegular=" + (TributacaoRegular == null ? "null" : TributacaoRegular.ToString()) + ", " + "compraGovernamental=" + (CompraGovernamental == null ? "null" : CompraGovernamental.ToString()) + ", " + "grupoDiferimento=" + (GrupoDiferimento == null ? "null" : GrupoDiferimento.ToString()) + ", " + "grupoMonofasia=" + (GrupoMonofasia == null ? "null" : GrupoMonofasia.ToString()) + ")"; }
        public static BuilderImpl Builder() { return new BuilderImpl(); }
        public sealed class BuilderImpl
        {
            private ExactDecimal _Aliquota;
            private ExactDecimal _BaseCalculo;
            private ExactDecimal _Quantidade;
            private ExactDecimal _TributoCalculado;
            private ExactDecimal _TributoDevido;
            private ReducaoAliquotaDomain _GrupoReducao;
            private TributacaoRegularOutput _TributacaoRegular;
            private TributacaoCompraGovernamentalDomain _CompraGovernamental;
            private DiferimentoDomain _GrupoDiferimento;
            private GrupoMonofasiaOutput _GrupoMonofasia;
            public BuilderImpl Aliquota(ExactDecimal value) { _Aliquota = value; return this; }
            public BuilderImpl BaseCalculo(ExactDecimal value) { _BaseCalculo = value; return this; }
            public BuilderImpl Quantidade(ExactDecimal value) { _Quantidade = value; return this; }
            public BuilderImpl TributoCalculado(ExactDecimal value) { _TributoCalculado = value; return this; }
            public BuilderImpl TributoDevido(ExactDecimal value) { _TributoDevido = value; return this; }
            public BuilderImpl GrupoReducao(ReducaoAliquotaDomain value) { _GrupoReducao = value; return this; }
            public BuilderImpl TributacaoRegular(TributacaoRegularOutput value) { _TributacaoRegular = value; return this; }
            public BuilderImpl CompraGovernamental(TributacaoCompraGovernamentalDomain value) { _CompraGovernamental = value; return this; }
            public BuilderImpl GrupoDiferimento(DiferimentoDomain value) { _GrupoDiferimento = value; return this; }
            public BuilderImpl GrupoMonofasia(GrupoMonofasiaOutput value) { _GrupoMonofasia = value; return this; }
            public CbsIbsOutput Build() { return new CbsIbsOutput { Aliquota = _Aliquota, BaseCalculo = _BaseCalculo, Quantidade = _Quantidade, TributoCalculado = _TributoCalculado, TributoDevido = _TributoDevido, GrupoReducao = _GrupoReducao, TributacaoRegular = _TributacaoRegular, CompraGovernamental = _CompraGovernamental, GrupoDiferimento = _GrupoDiferimento, GrupoMonofasia = _GrupoMonofasia }; }
        }
    }
}
