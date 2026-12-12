using System.Collections.Generic;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.RegimeRegular.Api.ExceptionHandler.Dto;
using Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Enumeration;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public sealed class ObservabilidadeItemDomain
    {
        [DataMember(Name = "nObj", EmitDefaultValue = false)]
        public int? NObj { get; set; }
        [DataMember(Name = "estadoItem", EmitDefaultValue = false)]
        public EstadoItemEnum? EstadoItem { get; set; }
        [DataMember(Name = "tribCalc", EmitDefaultValue = false)]
        public TributosDomain TribCalc { get; set; }
        [DataMember(Name = "erros", EmitDefaultValue = false)]
        public List<ErroDetalhe> Erros { get; set; }
        public static BuilderImpl Builder() { return new BuilderImpl(); }
        public sealed class BuilderImpl
        {
            private int? _nObj;
            private EstadoItemEnum? _estadoItem;
            private TributosDomain _tribCalc;
            private List<ErroDetalhe> _erros;
            public BuilderImpl NObj(int? value) { _nObj = value; return this; }
            public BuilderImpl EstadoItem(EstadoItemEnum? value) { _estadoItem = value; return this; }
            public BuilderImpl TribCalc(TributosDomain value) { _tribCalc = value; return this; }
            public BuilderImpl Erros(List<ErroDetalhe> value) { _erros = value; return this; }
            public ObservabilidadeItemDomain Build() { return new ObservabilidadeItemDomain { NObj = _nObj, EstadoItem = _estadoItem, TribCalc = _tribCalc, Erros = _erros }; }
        }
    }
}
