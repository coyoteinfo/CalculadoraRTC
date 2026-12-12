// Adaptado da Receita Federal do Brasil, MIT (2026).
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Output
{
    [DataContract]
    public class TributacaoRegularOutput
    {
        [DataMember(Name = "cst", EmitDefaultValue = false)]
        public string Cst { get; set; }
        [DataMember(Name = "cClassTrib", EmitDefaultValue = false)]
        public string CClassTrib { get; set; }
        [DataMember(Name = "baseCalculo", EmitDefaultValue = false)]
        public ExactDecimal BaseCalculo { get; set; }
        [DataMember(Name = "aliquotaEfetiva", EmitDefaultValue = false)]
        public ExactDecimal AliquotaEfetiva { get; set; }
        [DataMember(Name = "tributoDevido", EmitDefaultValue = false)]
        public ExactDecimal TributoDevido { get; set; }
        public override string ToString() { return "TributacaoRegularOutput(" + "cst=" + (Cst == null ? "null" : Cst.ToString()) + ", " + "cClassTrib=" + (CClassTrib == null ? "null" : CClassTrib.ToString()) + ", " + "baseCalculo=" + (BaseCalculo == null ? "null" : Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception.FormatacaoMensagem.Formatar("%s", BaseCalculo)) + ", " + "aliquotaEfetiva=" + (AliquotaEfetiva == null ? "null" : Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception.FormatacaoMensagem.Formatar("%s", AliquotaEfetiva)) + ", " + "tributoDevido=" + (TributoDevido == null ? "null" : Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception.FormatacaoMensagem.Formatar("%s", TributoDevido)) + ")"; }
        public static BuilderImpl Builder() { return new BuilderImpl(); }
        public sealed class BuilderImpl
        {
            private string _Cst;
            private string _CClassTrib;
            private ExactDecimal _BaseCalculo;
            private ExactDecimal _AliquotaEfetiva;
            private ExactDecimal _TributoDevido;
            public BuilderImpl Cst(string value) { _Cst = value; return this; }
            public BuilderImpl CClassTrib(string value) { _CClassTrib = value; return this; }
            public BuilderImpl BaseCalculo(ExactDecimal value) { _BaseCalculo = value; return this; }
            public BuilderImpl AliquotaEfetiva(ExactDecimal value) { _AliquotaEfetiva = value; return this; }
            public BuilderImpl TributoDevido(ExactDecimal value) { _TributoDevido = value; return this; }
            public TributacaoRegularOutput Build() { return new TributacaoRegularOutput { Cst = _Cst, CClassTrib = _CClassTrib, BaseCalculo = _BaseCalculo, AliquotaEfetiva = _AliquotaEfetiva, TributoDevido = _TributoDevido }; }
        }
    }
}
