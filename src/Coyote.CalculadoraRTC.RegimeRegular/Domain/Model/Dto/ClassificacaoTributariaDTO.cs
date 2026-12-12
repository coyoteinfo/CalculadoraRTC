// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Dto
{
    [DataContract]
    public sealed class ClassificacaoTributariaDTO : IEquatable<ClassificacaoTributariaDTO>
    {
        [DataMember(Name = "id")]
        public long? Id { get; private set; }
        [DataMember(Name = "codigo")]
        public string Codigo { get; private set; }
        [DataMember(Name = "nomenclatura")]
        public string Nomenclatura { get; private set; }
        [DataMember(Name = "cst")]
        public string Cst { get; private set; }
        public ClassificacaoTributariaDTO(long? id, string codigo, string nomenclatura, string cst)
        {
            Id = id;
            Codigo = codigo;
            Nomenclatura = nomenclatura;
            Cst = cst;
        }
        public bool Equals(ClassificacaoTributariaDTO other)
        {
            return other != null && object.Equals(Id, other.Id) && object.Equals(Codigo, other.Codigo) && object.Equals(Nomenclatura, other.Nomenclatura) && object.Equals(Cst, other.Cst);
        }
        public override bool Equals(object obj) { return Equals(obj as ClassificacaoTributariaDTO); }
        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 0;
                hash = hash * 31 + (object.Equals(Id, null) ? 0 : Id.GetHashCode());
                hash = hash * 31 + (object.Equals(Codigo, null) ? 0 : Codigo.GetHashCode());
                hash = hash * 31 + (object.Equals(Nomenclatura, null) ? 0 : Nomenclatura.GetHashCode());
                hash = hash * 31 + (object.Equals(Cst, null) ? 0 : Cst.GetHashCode());
                return hash;
            }
        }
        public override string ToString()
        {
            return "ClassificacaoTributariaDTO[" + "id=" + ((object.Equals(Id, null) ? "null" : Id.ToString())) + ", " + "codigo=" + ((object.Equals(Codigo, null) ? "null" : Codigo.ToString())) + ", " + "nomenclatura=" + ((object.Equals(Nomenclatura, null) ? "null" : Nomenclatura.ToString())) + ", " + "cst=" + ((object.Equals(Cst, null) ? "null" : Cst.ToString())) + "]";
        }
    }
}
