using System;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Output.BaseCalculo
{
    [DataContract]
    public sealed class BaseCalculoCibsModel : IEquatable<BaseCalculoCibsModel>
    {
        [DataMember(Name = "baseCalculo", EmitDefaultValue = false)] public ExactDecimal BaseCalculo { get; private set; }
        public BaseCalculoCibsModel(ExactDecimal baseCalculo) { BaseCalculo = baseCalculo; }
        public bool Equals(BaseCalculoCibsModel other) { return other != null && object.Equals(BaseCalculo, other.BaseCalculo); }
        public override bool Equals(object obj) { return Equals(obj as BaseCalculoCibsModel); }
        public override int GetHashCode() { return BaseCalculo == null ? 0 : BaseCalculo.GetHashCode(); }
        public override string ToString() { return "BaseCalculoCibsModel(baseCalculo=" + (BaseCalculo == null ? "null" : Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception.FormatacaoMensagem.Formatar("%s", BaseCalculo)) + ")"; }
        public static BuilderImpl Builder() { return new BuilderImpl(); }
        public sealed class BuilderImpl
        {
            private ExactDecimal _BaseCalculo;
            public BuilderImpl BaseCalculo(ExactDecimal value) { _BaseCalculo = value; return this; }
            public BaseCalculoCibsModel Build() { return new BaseCalculoCibsModel(_BaseCalculo); }
        }
    }
}
