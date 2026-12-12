using System;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Enumeration;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.ExceptionHandler.Dto
{
    [DataContract]
    public sealed class ErroDetalhe : IEquatable<ErroDetalhe>
    {
        [DataMember(Name = "type", EmitDefaultValue = false)]
        public string Type { get; private set; }
        [DataMember(Name = "title", EmitDefaultValue = false)]
        public string Title { get; private set; }
        [DataMember(Name = "code", EmitDefaultValue = false)]
        public string Code { get; private set; }
        [DataMember(Name = "pointer", EmitDefaultValue = false)]
        public string Pointer { get; private set; }
        [DataMember(Name = "detail", EmitDefaultValue = false)]
        public string Detail { get; private set; }
        public ErroDetalhe(string type, string title, string code, string pointer, string detail) { Type = type; Title = title; Code = code; Pointer = pointer; Detail = detail; }
        public bool Equals(ErroDetalhe other) { return other != null && object.Equals(Type, other.Type) && object.Equals(Title, other.Title) && object.Equals(Code, other.Code) && object.Equals(Pointer, other.Pointer) && object.Equals(Detail, other.Detail); }
        public override bool Equals(object obj) { return Equals(obj as ErroDetalhe); }
        public override int GetHashCode() { unchecked { int hash = 0;
            hash = hash * 31 + (object.Equals(Type, null) ? 0 : Type.GetHashCode());
            hash = hash * 31 + (object.Equals(Title, null) ? 0 : Title.GetHashCode());
            hash = hash * 31 + (object.Equals(Code, null) ? 0 : Code.GetHashCode());
            hash = hash * 31 + (object.Equals(Pointer, null) ? 0 : Pointer.GetHashCode());
            hash = hash * 31 + (object.Equals(Detail, null) ? 0 : Detail.GetHashCode());
            return hash; } }
        public override string ToString() { return "ErroDetalhe[" + "type=" + (object.Equals(Type, null) ? "null" : Type.ToString()) + ", " + "title=" + (object.Equals(Title, null) ? "null" : Title.ToString()) + ", " + "code=" + (object.Equals(Code, null) ? "null" : Code.ToString()) + ", " + "pointer=" + (object.Equals(Pointer, null) ? "null" : Pointer.ToString()) + ", " + "detail=" + (object.Equals(Detail, null) ? "null" : Detail.ToString()) + "]"; }
    }
}
