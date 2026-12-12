using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc.Reduce
{
    public class MonofasiaTotalAccumulator
    {
        private readonly ExactDecimal _VIBSMono;
        private readonly ExactDecimal _VCBSMono;
        private readonly ExactDecimal _VIBSMonoReten;
        private readonly ExactDecimal _VCBSMonoReten;
        private readonly ExactDecimal _VIBSMonoRet;
        private readonly ExactDecimal _VCBSMonoRet;
        public MonofasiaTotalAccumulator() : this(ExactDecimal.Zero, ExactDecimal.Zero, ExactDecimal.Zero, ExactDecimal.Zero, ExactDecimal.Zero, ExactDecimal.Zero) { }
        public MonofasiaTotalAccumulator(ExactDecimal VIBSMono, ExactDecimal VCBSMono, ExactDecimal VIBSMonoReten, ExactDecimal VCBSMonoReten, ExactDecimal VIBSMonoRet, ExactDecimal VCBSMonoRet)
        {
            _VIBSMono = VIBSMono ?? ExactDecimal.Zero;
            _VCBSMono = VCBSMono ?? ExactDecimal.Zero;
            _VIBSMonoReten = VIBSMonoReten ?? ExactDecimal.Zero;
            _VCBSMonoReten = VCBSMonoReten ?? ExactDecimal.Zero;
            _VIBSMonoRet = VIBSMonoRet ?? ExactDecimal.Zero;
            _VCBSMonoRet = VCBSMonoRet ?? ExactDecimal.Zero;
        }
        public static MonofasiaTotalAccumulator From(MonofasiaDomain m)
        {
            if (m == null) return new MonofasiaTotalAccumulator();
            return new MonofasiaTotalAccumulator(m.GetVIBSMono(), m.GetVCBSMono(), m.GetVIBSMonoReten(), m.GetVCBSMonoReten(), m.GetVIBSMonoRet(), m.GetVCBSMonoRet());
        }
        public MonofasiaTotalAccumulator Add(MonofasiaTotalAccumulator other)
        {
            return other == null ? this : new MonofasiaTotalAccumulator(_VIBSMono.Add(other._VIBSMono), _VCBSMono.Add(other._VCBSMono), _VIBSMonoReten.Add(other._VIBSMonoReten), _VCBSMonoReten.Add(other._VCBSMonoReten), _VIBSMonoRet.Add(other._VIBSMonoRet), _VCBSMonoRet.Add(other._VCBSMonoRet));
        }
        public MonofasiaTotalDomain ToMonofasiaTotal() { return new MonofasiaTotalDomain { VIBSMono = _VIBSMono, VCBSMono = _VCBSMono, VIBSMonoReten = _VIBSMonoReten, VCBSMonoReten = _VCBSMonoReten, VIBSMonoRet = _VIBSMonoRet, VCBSMonoRet = _VCBSMonoRet }; }
    }
}
