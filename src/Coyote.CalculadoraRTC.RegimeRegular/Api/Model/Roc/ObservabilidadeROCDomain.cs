using System.Collections.Generic;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.RegimeRegular.Api.ExceptionHandler.Dto;
using Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Enumeration;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public sealed class ObservabilidadeROCDomain
    {
        [DataMember(Name = "oper", EmitDefaultValue = false)]
        public OperacaoConsumoDomain Oper { get; set; }
        [DataMember(Name = "objetos", EmitDefaultValue = false)]
        public List<ObservabilidadeItemDomain> Objetos { get; set; }
        [DataMember(Name = "total", EmitDefaultValue = false)]
        public ValoresTotaisDomain Total { get; set; }
        public static BuilderImpl Builder() { return new BuilderImpl(); }
        public sealed class BuilderImpl
        {
            private OperacaoConsumoDomain _oper;
            private List<ObservabilidadeItemDomain> _objetos;
            private ValoresTotaisDomain _total;
            public BuilderImpl Oper(OperacaoConsumoDomain value) { _oper = value; return this; }
            public BuilderImpl Objetos(List<ObservabilidadeItemDomain> value) { _objetos = value; return this; }
            public BuilderImpl Total(ValoresTotaisDomain value) { _total = value; return this; }
            public ObservabilidadeROCDomain Build() { return new ObservabilidadeROCDomain { Oper = _oper, Objetos = _objetos, Total = _total }; }
        }
    }
}
