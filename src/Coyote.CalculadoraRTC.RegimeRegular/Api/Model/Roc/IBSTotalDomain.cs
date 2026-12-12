using System.Collections.Generic;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Roc
{
    [DataContract]
    public class IBSTotalDomain
    {
        [DataMember(Name = "gIBSUF", EmitDefaultValue = false)] public IBSUFTotalDomain GIBSUF { get; set; }
        [DataMember(Name = "gIBSMun", EmitDefaultValue = false)] public IBSMunTotalDomain GIBSMun { get; set; }
        [DataMember(Name = "vIBS", EmitDefaultValue = false)] public ExactDecimal VIBS { get; set; }
        [DataMember(Name = "vCredPres", EmitDefaultValue = false)] public ExactDecimal VCredPres { get; set; }
        [DataMember(Name = "vCredPresCondSus", EmitDefaultValue = false)] public ExactDecimal VCredPresCondSus { get; set; }
        public static IBSTotalDomain Create(IList<ObjetoDomain> detalhes)
        {
            if (detalhes == null || detalhes.Count == 0) return null;
            var resultado = new IBSTotalDomain { GIBSUF = IBSUFTotalDomain.Create(detalhes) ?? new IBSUFTotalDomain(), GIBSMun = IBSMunTotalDomain.Create(detalhes) ?? new IBSMunTotalDomain(), VIBS = ExactDecimal.Zero, VCredPres = ExactDecimal.Zero, VCredPresCondSus = ExactDecimal.Zero };
            foreach (var item in detalhes)
            {
                var grupo = item.GetGrupoIBSCBS();
                if (grupo != null && grupo.VIBS != null) resultado.VIBS = resultado.VIBS.Add(grupo.VIBS);
                if (item.PossuiCredPresIbs()) resultado.VCredPres = resultado.VCredPres.Add(item.GetVCredPresIbs());
                if (item.PossuiCredPresCondSusIbs()) resultado.VCredPresCondSus = resultado.VCredPresCondSus.Add(item.GetVCredPresCondSusIbs());
            }
            return resultado;
        }
    }
}
