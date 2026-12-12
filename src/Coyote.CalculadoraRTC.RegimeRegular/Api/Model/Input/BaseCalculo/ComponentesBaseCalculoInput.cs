// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.BaseCalculo.Enumeration;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.BaseCalculo
{
    [DataContract]
    public class ComponentesBaseCalculoInput
    {
        [DataMember(Name = "vProd")]
        public ExactDecimal VProd { get; set; }
        [DataMember(Name = "vFrete")]
        public ExactDecimal VFrete { get; set; }
        [DataMember(Name = "vSeg")]
        public ExactDecimal VSeg { get; set; }
        [DataMember(Name = "vOutro")]
        public ExactDecimal VOutro { get; set; }
        [DataMember(Name = "vII")]
        public ExactDecimal VII { get; set; }
        [DataMember(Name = "vIS")]
        public ExactDecimal VIS { get; set; }
        [DataMember(Name = "vDesc")]
        public ExactDecimal VDesc { get; set; }
        [DataMember(Name = "vPIS")]
        public ExactDecimal VPIS { get; set; }
        [DataMember(Name = "vCOFINS")]
        public ExactDecimal VCOFINS { get; set; }
        [DataMember(Name = "vICMS")]
        public ExactDecimal VICMS { get; set; }
        [DataMember(Name = "vICMSUFDest")]
        public ExactDecimal VICMSUFDest { get; set; }
        [DataMember(Name = "vFCP")]
        public ExactDecimal VFCP { get; set; }
        [DataMember(Name = "vFCPUFDest")]
        public ExactDecimal VFCPUFDest { get; set; }
        [DataMember(Name = "vICMSMono")]
        public ExactDecimal VICMSMono { get; set; }
        [DataMember(Name = "vISSQN")]
        public ExactDecimal VISSQN { get; set; }
        public bool PossuiComponentes()
        {
            return VProd != null || VFrete != null || VSeg != null || VOutro != null || VII != null || VIS != null || VDesc != null || VPIS != null || VCOFINS != null || VICMS != null || VICMSUFDest != null || VFCP != null || VFCPUFDest != null || VICMSMono != null || VISSQN != null;
        }
        public ExactDecimal GetValor(ElementoBaseCalculo elemento)
        {
            if (elemento == null) throw new ArgumentNullException("elemento");
            if (elemento == ElementoBaseCalculo.V_PROD) return VProd;
            if (elemento == ElementoBaseCalculo.V_FRETE) return VFrete;
            if (elemento == ElementoBaseCalculo.V_SEG) return VSeg;
            if (elemento == ElementoBaseCalculo.V_OUTRO) return VOutro;
            if (elemento == ElementoBaseCalculo.V_II) return VII;
            if (elemento == ElementoBaseCalculo.V_IS) return VIS;
            if (elemento == ElementoBaseCalculo.V_DESC) return VDesc;
            if (elemento == ElementoBaseCalculo.V_PIS) return VPIS;
            if (elemento == ElementoBaseCalculo.V_COFINS) return VCOFINS;
            if (elemento == ElementoBaseCalculo.V_ICMS) return VICMS;
            if (elemento == ElementoBaseCalculo.V_ICMS_UF_DEST) return VICMSUFDest;
            if (elemento == ElementoBaseCalculo.V_FCP) return VFCP;
            if (elemento == ElementoBaseCalculo.V_FCP_UF_DEST) return VFCPUFDest;
            if (elemento == ElementoBaseCalculo.V_ICMS_MONO) return VICMSMono;
            if (elemento == ElementoBaseCalculo.V_ISSQN) return VISSQN;
            throw new ArgumentException("Elemento desconhecido", "elemento");
        }
    }
}
