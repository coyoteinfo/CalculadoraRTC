using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc.Reduce
{
    public class CBSTotalAccumulator
    {
        private readonly ExactDecimal _VDif;
        private readonly ExactDecimal _VDevTrib;
        private readonly ExactDecimal _VCBS;
        private readonly ExactDecimal _VCredPres;
        private readonly ExactDecimal _VCredPresCondSus;
        public CBSTotalAccumulator() : this(ExactDecimal.Zero, ExactDecimal.Zero, ExactDecimal.Zero, ExactDecimal.Zero, ExactDecimal.Zero) { }
        public CBSTotalAccumulator(ExactDecimal VDif, ExactDecimal VDevTrib, ExactDecimal VCBS, ExactDecimal VCredPres, ExactDecimal VCredPresCondSus)
        {
            _VDif = VDif ?? ExactDecimal.Zero;
            _VDevTrib = VDevTrib ?? ExactDecimal.Zero;
            _VCBS = VCBS ?? ExactDecimal.Zero;
            _VCredPres = VCredPres ?? ExactDecimal.Zero;
            _VCredPresCondSus = VCredPresCondSus ?? ExactDecimal.Zero;
        }
        public static CBSTotalAccumulator From(CBSDomain d, IBSCBSCreditoPresumidoDomain credito)
        {
            return new CBSTotalAccumulator(d == null ? null : d.GetVDif(), d == null ? null : d.GetVDevTrib(), d == null ? null : d.VCBS, credito == null ? null : credito.VCredPres, credito == null ? null : credito.VCredPresCondSus);
        }
        public CBSTotalAccumulator Add(CBSTotalAccumulator other) { return other == null ? this : new CBSTotalAccumulator(_VDif.Add(other._VDif), _VDevTrib.Add(other._VDevTrib), _VCBS.Add(other._VCBS), _VCredPres.Add(other._VCredPres), _VCredPresCondSus.Add(other._VCredPresCondSus)); }
        public CBSTotalDomain ToCBSTotal() { return new CBSTotalDomain { VDif = _VDif, VDevTrib = _VDevTrib, VCBS = _VCBS, VCredPres = _VCredPres, VCredPresCondSus = _VCredPresCondSus }; }
    }
}
