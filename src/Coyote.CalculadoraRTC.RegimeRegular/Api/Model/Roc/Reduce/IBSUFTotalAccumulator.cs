using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc.Reduce
{
    public class IBSUFTotalAccumulator
    {
        private readonly ExactDecimal _VDif;
        private readonly ExactDecimal _VDevTrib;
        private readonly ExactDecimal _VIBSUF;
        public IBSUFTotalAccumulator() : this(ExactDecimal.Zero, ExactDecimal.Zero, ExactDecimal.Zero) { }
        public IBSUFTotalAccumulator(ExactDecimal VDif, ExactDecimal VDevTrib, ExactDecimal VIBSUF)
        {
            _VDif = VDif ?? ExactDecimal.Zero;
            _VDevTrib = VDevTrib ?? ExactDecimal.Zero;
            _VIBSUF = VIBSUF ?? ExactDecimal.Zero;
        }
        public static IBSUFTotalAccumulator From(IBSUFDomain d)
        {
            return new IBSUFTotalAccumulator(d == null ? null : d.GetVDif(), d == null ? null : d.GetVDevTrib(), d == null ? null : d.VIBSUF);
        }
        public IBSUFTotalAccumulator Add(IBSUFTotalAccumulator other) { return other == null ? this : new IBSUFTotalAccumulator(_VDif.Add(other._VDif), _VDevTrib.Add(other._VDevTrib), _VIBSUF.Add(other._VIBSUF)); }
        public IBSUFTotalDomain ToIBSUFTotal() { return new IBSUFTotalDomain { VDif = _VDif, VDevTrib = _VDevTrib, VIBSUF = _VIBSUF }; }
    }
}
