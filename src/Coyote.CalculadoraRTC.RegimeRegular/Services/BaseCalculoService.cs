using System;
using System.Collections.Generic;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Enums;
using Coyote.CalculadoraRTC.RegimeRegular.Models.Input;

namespace Coyote.CalculadoraRTC.RegimeRegular.Services
{
    internal sealed class BaseCalculoService
    {
        internal bool Calcular(ItemOperacao item, int? documento, int ano, List<string> avisos)
        {
            ComponentesBaseCalculo componentes = item.ComponentesBaseCalculo;

            if (!PossuiComponentes(componentes))
            {
                return false;
            }

            if (documento != 55 && documento != 65)
            {
                throw Erro("REG-024", "tpDoc", "Tipo de documento deve ser 55 (NF-e) ou 65 (NFC-e).");
            }

            bool bem = !string.IsNullOrWhiteSpace(item.Ncm) && string.IsNullOrWhiteSpace(item.Nbs);
            bool servico = !string.IsNullOrWhiteSpace(item.Nbs) && string.IsNullOrWhiteSpace(item.Ncm);
            ExactDecimal baseRegular = ExactDecimal.Zero;
            ExactDecimal baseIs = ExactDecimal.Zero;
            ExactDecimal isComponente = ExactDecimal.Zero;

            Aplicar(ref baseRegular, ref baseIs, componentes.VProd, "vProd", 1, true, true, ano, 2026, 2033, true, true, avisos);
            Aplicar(ref baseRegular, ref baseIs, componentes.VFrete, "vFrete", 1, true, true, ano, 2026, 2033, true, true, avisos);
            Aplicar(ref baseRegular, ref baseIs, componentes.VSeg, "vSeg", 1, true, true, ano, 2026, 2033, true, true, avisos);
            Aplicar(ref baseRegular, ref baseIs, componentes.VOutro, "vOutro", 1, true, true, ano, 2026, 2033, true, true, avisos);
            Aplicar(ref baseRegular, ref baseIs, componentes.VII, "vII", 1, true, true, ano, 2026, 2033, bem, documento == 55, avisos);
            Aplicar(ref baseRegular, ref baseIs, componentes.VIS, "vIS", 1, true, false, ano, 2027, 2033, true, true, avisos);
            Aplicar(ref baseRegular, ref baseIs, componentes.VDesc, "vDesc", -1, true, true, ano, 2026, 2033, true, true, avisos);
            Aplicar(ref baseRegular, ref baseIs, componentes.VPIS, "vPIS", -1, true, true, ano, 2026, 2026, true, true, avisos);
            Aplicar(ref baseRegular, ref baseIs, componentes.VCOFINS, "vCOFINS", -1, true, true, ano, 2026, 2026, true, true, avisos);
            Aplicar(ref baseRegular, ref baseIs, componentes.VICMS, "vICMS", -1, true, true, ano, 2026, 2032, bem, true, avisos);
            Aplicar(ref baseRegular, ref baseIs, componentes.VICMSUFDest, "vICMSUFDest", -1, true, true, ano, 2026, 2032, bem, documento == 55, avisos);
            Aplicar(ref baseRegular, ref baseIs, componentes.VFCP, "vFCP", -1, true, true, ano, 2026, 2032, bem, true, avisos);
            Aplicar(ref baseRegular, ref baseIs, componentes.VFCPUFDest, "vFCPUFDest", -1, true, true, ano, 2026, 2032, bem, documento == 55, avisos);
            Aplicar(ref baseRegular, ref baseIs, componentes.VICMSMono, "vICMSMono", -1, true, true, ano, 2026, 2032, bem, true, avisos);
            Aplicar(ref baseRegular, ref baseIs, componentes.VISSQN, "vISSQN", -1, true, true, ano, 2026, 2032, servico, true, avisos);

            if (baseRegular.CompareTo(ExactDecimal.Zero) < 0 || baseIs.CompareTo(ExactDecimal.Zero) < 0)
            {
                throw Erro("REG-023", "gComponentesBC", "Base calculada a partir dos componentes é negativa.");
            }

            if (item.BaseCalculo.HasValue && ConversaoDecimal.ParaExato(item.BaseCalculo).CompareTo(baseRegular) != 0)
            {
                throw Erro("REG-034", "baseCalculo", "Base declarada diverge da base calculada pelos componentes.");
            }

            if (item.ImpostoSeletivo != null)
            {
                if (item.ImpostoSeletivo.BaseCalculo.HasValue
                    && ConversaoDecimal.ParaExato(item.ImpostoSeletivo.BaseCalculo).CompareTo(baseIs) != 0)
                {
                    throw Erro("REG-034", "impostoSeletivo/baseCalculo", "Base de IS diverge dos componentes.");
                }

                item.ImpostoSeletivo.BaseCalculo = ConversaoDecimal.ParaDecimal(baseIs);

                if (ano >= 2027 && ano <= 2033 && componentes.VIS.HasValue)
                {
                    if (item.ImpostoSeletivo.ImpostoInformado.HasValue &&
                        componentes.VIS.Value != item.ImpostoSeletivo.ImpostoInformado.Value)
                    {
                        throw Erro(
                            "REG-023",
                            "gComponentesBC/vIS",
                            "O valor do Imposto Seletivo nos componentes diverge do imposto informado.");
                    }

                    isComponente = ConversaoDecimal.ParaExato(componentes.VIS);
                }

                ExactDecimal informado = ConversaoDecimal.ParaExato(item.ImpostoSeletivo.ImpostoInformado) ?? ExactDecimal.Zero;
                baseRegular = baseRegular.Subtract(isComponente).Add(informado);
                avisos.Add("A base de CBS/IBS com componentes e IS foi ajustada para evitar inclusão duplicada do imposto; o Java não a preenche nesse fluxo.");
            }

            item.BaseCalculo = ConversaoDecimal.ParaDecimal(baseRegular);
            return true;
        }

        internal static bool PossuiComponentes(ComponentesBaseCalculo valor)
        {
            return valor != null && (valor.VProd.HasValue || valor.VFrete.HasValue || valor.VSeg.HasValue
                || valor.VOutro.HasValue || valor.VII.HasValue || valor.VIS.HasValue || valor.VDesc.HasValue
                || valor.VPIS.HasValue || valor.VCOFINS.HasValue || valor.VICMS.HasValue || valor.VICMSUFDest.HasValue
                || valor.VFCP.HasValue || valor.VFCPUFDest.HasValue || valor.VICMSMono.HasValue || valor.VISSQN.HasValue);
        }

        private static void Aplicar(
            ref ExactDecimal baseRegular, ref ExactDecimal baseIs, decimal? valor, string campo,
            int sinal, bool regular, bool impostoSeletivo, int ano, int inicio, int fim,
            bool natureza, bool modelo, List<string> avisos)
        {
            if (!valor.HasValue)
            {
                return;
            }

            if (valor.Value < 0)
            {
                throw Erro("VAL-013", "gComponentesBC/" + campo, "Componente não pode ser negativo.");
            }

            if (ano < inicio || ano > fim || !natureza || !modelo)
            {
                if (valor.Value != 0m)
                {
                    avisos.Add("Campo " + campo + " não compõe as bases no contexto informado e foi ignorado.");
                }

                return;
            }

            ExactDecimal numero = ConversaoDecimal.ParaExato(valor);

            if (regular)
            {
                baseRegular = sinal > 0 ? baseRegular.Add(numero) : baseRegular.Subtract(numero);
            }

            if (impostoSeletivo)
            {
                baseIs = sinal > 0 ? baseIs.Add(numero) : baseIs.Subtract(numero);
            }
        }

        private static ErroProcessamentoException Erro(string codigo, string campo, string mensagem)
        {
            return new ErroProcessamentoException(codigo, campo, mensagem, EstadoItem.InconsistenciaEntrada);
        }
    }
}
