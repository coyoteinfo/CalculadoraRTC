using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class CreditoPresumidoOperacaoDomain
    {
        [DataMember(Name = "vBCCredPres", EmitDefaultValue = false)] public ExactDecimal VBCCredPres { get; set; }
        [DataMember(Name = "cCredPres", EmitDefaultValue = false)] public int? CCredPres { get; set; }
        [DataMember(Name = "gIBSCredPres", EmitDefaultValue = false)] public IBSCBSCreditoPresumidoDomain GIBSCredPres { get; set; }
        [DataMember(Name = "gCBSCredPres", EmitDefaultValue = false)] public IBSCBSCreditoPresumidoDomain GCBSCredPres { get; set; }

        public bool PossuiCredPresCbs() { return GCBSCredPres != null; }
        public bool PossuiCredPresIbs() { return GIBSCredPres != null && GIBSCredPres.VCredPres != null; }
        public ExactDecimal GetVCredPresIbs() { return PossuiCredPresIbs() ? GIBSCredPres.VCredPres : ExactDecimal.Zero; }
        public bool PossuiCredPresCondSusIbs() { return GIBSCredPres != null && GIBSCredPres.VCredPresCondSus != null; }
        public ExactDecimal GetVCredPresCondSusIbs() { return PossuiCredPresCondSusIbs() ? GIBSCredPres.VCredPresCondSus : ExactDecimal.Zero; }
    }
}
