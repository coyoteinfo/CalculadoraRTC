// Adaptado da Receita Federal do Brasil, MIT (2026).
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.Calculadora.Enumeration;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class MemoriaCalculoDomain
    {
        [DataMember(Name = "cbs", EmitDefaultValue = false)]
        public string Cbs { get; set; }
        [DataMember(Name = "ibsUF", EmitDefaultValue = false)]
        public string IbsUF { get; set; }
        [DataMember(Name = "ibsMun", EmitDefaultValue = false)]
        public string IbsMun { get; set; }
        public MemoriaCalculoDomain() { }
        public MemoriaCalculoDomain(string cbs, string ibsUF, string ibsMun)
        {
            Cbs = cbs;
            IbsUF = ibsUF;
            IbsMun = ibsMun;
        }
        public static BuilderImpl Builder() { return new BuilderImpl(); }
        public sealed class BuilderImpl
        {
            private string _cbs;
            private string _ibsUF;
            private string _ibsMun;
            public BuilderImpl Cbs(string value) { _cbs = value; return this; }
            public BuilderImpl IbsUF(string value) { _ibsUF = value; return this; }
            public BuilderImpl IbsMun(string value) { _ibsMun = value; return this; }
            public MemoriaCalculoDomain Build() { return new MemoriaCalculoDomain { Cbs = _cbs, IbsUF = _ibsUF, IbsMun = _ibsMun }; }
        }
    }
}
