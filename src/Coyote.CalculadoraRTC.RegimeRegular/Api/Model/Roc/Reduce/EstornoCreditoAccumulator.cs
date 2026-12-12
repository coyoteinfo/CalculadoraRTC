using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc.Reduce
{
    public class EstornoCreditoAccumulator
    {
        private readonly ExactDecimal ibs, cbs;
        public EstornoCreditoAccumulator() : this(ExactDecimal.Zero, ExactDecimal.Zero) { }
        public EstornoCreditoAccumulator(ExactDecimal ibs, ExactDecimal cbs) { this.ibs = ibs ?? ExactDecimal.Zero; this.cbs = cbs ?? ExactDecimal.Zero; }
        public static EstornoCreditoAccumulator From(EstornoCreditoDomain e) { return e == null ? new EstornoCreditoAccumulator() : new EstornoCreditoAccumulator(e.VIBSEstCred, e.VCBSEstCred); }
        public EstornoCreditoAccumulator Add(EstornoCreditoAccumulator other) { return other == null ? this : new EstornoCreditoAccumulator(ibs.Add(other.ibs), cbs.Add(other.cbs)); }
        public EstornoCreditoDomain ToEstornoCreditoDomainTotal() { return new EstornoCreditoDomain { VIBSEstCred = ibs, VCBSEstCred = cbs }; }
    }
}
