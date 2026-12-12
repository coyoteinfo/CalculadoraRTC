using System;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Entity
{
    public class TipoDfe : IEquatable<TipoDfe>
    {
        public long? Id { get; set; }
        public int? Tipo { get; set; }
        public string Sigla { get; set; }
        public string Descricao { get; set; }
        public DateTime? InicioVigencia { get; set; }
        public DateTime? FimVigencia { get; set; }
        public bool PermiteNcmZero { get; set; }
        public bool PossuiTratamento { get; set; }
        public bool Equals(TipoDfe other) { return other != null && Id == other.Id; }
        public override bool Equals(object obj) { return Equals(obj as TipoDfe); }
        public override int GetHashCode() { return Id.HasValue ? Id.Value.GetHashCode() : 0; }
    }
}
