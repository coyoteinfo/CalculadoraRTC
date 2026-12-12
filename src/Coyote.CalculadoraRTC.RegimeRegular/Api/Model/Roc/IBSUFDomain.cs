// Adaptado da Receita Federal do Brasil, MIT (2026).
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class IBSUFDomain
    {
        [DataMember(Name = "pIBSUF", EmitDefaultValue = false)]
        public ExactDecimal PIBSUF { get; set; } = ExactDecimal.Zero;
        [DataMember(Name = "gDif", EmitDefaultValue = false)]
        public DiferimentoDomain GDif { get; set; }
        [DataMember(Name = "gDevTrib", EmitDefaultValue = false)]
        public DevolucaoTributosDomain GDevTrib { get; set; }
        [DataMember(Name = "gRed", EmitDefaultValue = false)]
        public ReducaoAliquotaDomain GRed { get; set; }
        [DataMember(Name = "vIBSUF", EmitDefaultValue = false)]
        public ExactDecimal VIBSUF { get; set; } = ExactDecimal.Zero;
        public ExactDecimal GetVDif() { return GDif != null ? GDif.VDif : ExactDecimal.Zero; }
        public ExactDecimal GetVDevTrib() { return GDevTrib != null ? GDevTrib.VDevTrib : ExactDecimal.Zero; }
    }
}
