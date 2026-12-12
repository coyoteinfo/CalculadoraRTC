using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc.Reduce
{
    public class IBSMunTotalAccumulator
    {
        private readonly ExactDecimal _VDif;
        private readonly ExactDecimal _VDevTrib;
        private readonly ExactDecimal _VIBSMun;
        public IBSMunTotalAccumulator() : this(ExactDecimal.Zero, ExactDecimal.Zero, ExactDecimal.Zero) { }
        public IBSMunTotalAccumulator(ExactDecimal VDif, ExactDecimal VDevTrib, ExactDecimal VIBSMun)
        {
            _VDif = VDif ?? ExactDecimal.Zero;
            _VDevTrib = VDevTrib ?? ExactDecimal.Zero;
            _VIBSMun = VIBSMun ?? ExactDecimal.Zero;
        }
        public static IBSMunTotalAccumulator From(IBSMunDomain d)
        {
            return new IBSMunTotalAccumulator(d == null ? null : d.GetVDif(), d == null ? null : d.GetVDevTrib(), d == null ? null : d.VIBSMun);
        }
        public IBSMunTotalAccumulator Add(IBSMunTotalAccumulator other) { return other == null ? this : new IBSMunTotalAccumulator(_VDif.Add(other._VDif), _VDevTrib.Add(other._VDevTrib), _VIBSMun.Add(other._VIBSMun)); }
        public IBSMunTotalDomain ToIBSMunTotal() { return new IBSMunTotalDomain { VDif = _VDif, VDevTrib = _VDevTrib, VIBSMun = _VIBSMun }; }
    }
}
