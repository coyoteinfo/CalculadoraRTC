using System;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Enumeration;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.ExceptionHandler.Dto
{
    [DataContract]
    public sealed class ErroDescricao : IEquatable<ErroDescricao>
    {
        [DataMember(Name = "codigo", EmitDefaultValue = false)]
        public string Codigo { get; private set; }
        [DataMember(Name = "titulo", EmitDefaultValue = false)]
        public string Titulo { get; private set; }
        [DataMember(Name = "descricao", EmitDefaultValue = false)]
        public string Descricao { get; private set; }
        public ErroDescricao(string codigo, string titulo, string descricao) { Codigo = codigo; Titulo = titulo; Descricao = descricao; }
        public bool Equals(ErroDescricao other) { return other != null && object.Equals(Codigo, other.Codigo) && object.Equals(Titulo, other.Titulo) && object.Equals(Descricao, other.Descricao); }
        public override bool Equals(object obj) { return Equals(obj as ErroDescricao); }
        public override int GetHashCode() { unchecked { int hash = 0;
            hash = hash * 31 + (object.Equals(Codigo, null) ? 0 : Codigo.GetHashCode());
            hash = hash * 31 + (object.Equals(Titulo, null) ? 0 : Titulo.GetHashCode());
            hash = hash * 31 + (object.Equals(Descricao, null) ? 0 : Descricao.GetHashCode());
            return hash; } }
        public override string ToString() { return "ErroDescricao[" + "codigo=" + (object.Equals(Codigo, null) ? "null" : Codigo.ToString()) + ", " + "titulo=" + (object.Equals(Titulo, null) ? "null" : Titulo.ToString()) + ", " + "descricao=" + (object.Equals(Descricao, null) ? "null" : Descricao.ToString()) + "]"; }
    }
}
