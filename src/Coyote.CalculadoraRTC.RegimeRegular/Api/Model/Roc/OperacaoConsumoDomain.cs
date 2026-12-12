// Adaptado da Receita Federal do Brasil, MIT (2026).
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.Calculadora.Enumeration;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class OperacaoConsumoDomain
    {
        [DataMember(Name = "gCompraGov", EmitDefaultValue = false)]
        public CompraGovernamentalDomain GCompraGov { get; set; }
        public static BuilderImpl Builder() { return new BuilderImpl(); }
        public sealed class BuilderImpl
        {
            private CompraGovernamentalDomain _gCompraGov;
            public BuilderImpl GCompraGov(CompraGovernamentalDomain value) { _gCompraGov = value; return this; }
            public OperacaoConsumoDomain Build() { return new OperacaoConsumoDomain { GCompraGov = _gCompraGov }; }
        }
    }
}
