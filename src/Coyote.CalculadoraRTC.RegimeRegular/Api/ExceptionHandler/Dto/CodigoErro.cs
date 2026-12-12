using System;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Enumeration;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.ExceptionHandler.Dto
{
    [DataContract]
    public sealed class CodigoErro : IEquatable<CodigoErro>
    {
        [DataMember(Name = "codigo", EmitDefaultValue = false)]
        public string Codigo { get; private set; }
        [DataMember(Name = "campoDefault", EmitDefaultValue = false)]
        public string CampoDefault { get; private set; }
        [DataMember(Name = "estado", EmitDefaultValue = false)]
        public EstadoItemEnum? Estado { get; private set; }
        public CodigoErro(string codigo, string campoDefault, EstadoItemEnum? estado) { Codigo = codigo; CampoDefault = campoDefault; Estado = estado; }
        public bool Equals(CodigoErro other) { return other != null && object.Equals(Codigo, other.Codigo) && object.Equals(CampoDefault, other.CampoDefault) && object.Equals(Estado, other.Estado); }
        public override bool Equals(object obj) { return Equals(obj as CodigoErro); }
        public override int GetHashCode() { unchecked { int hash = 0;
            hash = hash * 31 + (object.Equals(Codigo, null) ? 0 : Codigo.GetHashCode());
            hash = hash * 31 + (object.Equals(CampoDefault, null) ? 0 : CampoDefault.GetHashCode());
            hash = hash * 31 + (object.Equals(Estado, null) ? 0 : Estado.GetHashCode());
            return hash; } }
        public override string ToString() { return "CodigoErro[" + "codigo=" + (object.Equals(Codigo, null) ? "null" : Codigo.ToString()) + ", " + "campoDefault=" + (object.Equals(CampoDefault, null) ? "null" : CampoDefault.ToString()) + ", " + "estado=" + (object.Equals(Estado, null) ? "null" : Estado.ToString()) + "]"; }
    }
}
