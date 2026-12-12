using System;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Data
{
    internal sealed class MunicipioTributario
    {
        internal long Codigo { get; set; }
        internal string Nome { get; set; }
        internal long CodigoUf { get; set; }
        internal string Uf { get; set; }
    }

    internal sealed class SituacaoTributaria
    {
        internal long Id { get; set; }
        internal string Codigo { get; set; }
        internal string Descricao { get; set; }
        internal bool? IbsCbs { get; set; }
        internal bool? Monofasia { get; set; }
        internal bool? Reducao { get; set; }
        internal bool? Diferimento { get; set; }
        internal bool? TransferenciaCredito { get; set; }
        internal bool? CreditoPresumidoZfm { get; set; }
        internal bool? AjusteCompetencia { get; set; }
    }

    internal sealed class ClassificacaoTributaria
    {
        internal long Id { get; set; }
        internal string Codigo { get; set; }
        internal string Nomenclatura { get; set; }
        internal string Cst { get; set; }
        internal string TipoAliquota { get; set; }
        internal bool? MonofasiaPadrao { get; set; }
        internal bool? MonofasiaRetencao { get; set; }
        internal bool? MonofasiaRetida { get; set; }
        internal bool? MonofasiaDiferimento { get; set; }
        internal bool? Reducao { get; set; }
    }

    internal sealed class VinculoTratamento
    {
        internal long IdTratamento { get; set; }
        internal long IdClassificacao { get; set; }
        internal bool? IncompativelSuspensao { get; set; }
        internal bool? ExigeDesoneracao { get; set; }
    }

    internal sealed class TratamentoTributario
    {
        internal long Id { get; set; }
        internal string Descricao { get; set; }
        internal string ExpressaoAliquota { get; set; }
        internal string ExpressaoAliquotaEfetiva { get; set; }
        internal string ExpressaoBaseCalculo { get; set; }
        internal string ExpressaoTributoCalculado { get; set; }
        internal string ExpressaoTributoDevido { get; set; }
        internal string ExpressaoPercentualDiferimento { get; set; }
        internal string ExpressaoValorDiferimento { get; set; }
        internal bool? IncompativelSuspensao { get; set; }
        internal bool? ExigeDesoneracao { get; set; }
        internal bool? PossuiReducao { get; set; }
        internal bool? PossuiAjuste { get; set; }
        internal bool? PossuiRedutor { get; set; }
        internal bool? PossuiMonofasia { get; set; }
        internal DateTime? InicioVigencia { get; set; }
        internal DateTime? FimVigencia { get; set; }
    }

    internal sealed class TipoDocumentoFiscal
    {
        internal long Id { get; set; }
        internal long? Tipo { get; set; }
        internal string Sigla { get; set; }
        internal string Descricao { get; set; }
        internal bool? PermiteNcmZero { get; set; }
        internal bool? PossuiTratamento { get; set; }
    }

    internal sealed class AliquotaAdRem
    {
        internal ExactDecimal Valor { get; set; }
        internal string Unidade { get; set; }
    }

    internal sealed class AliquotaPadrao
    {
        internal ExactDecimal Referencia { get; set; }
        internal long? IdPadrao { get; set; }
        internal ExactDecimal Padrao { get; set; }
        internal string FormaAplicacao { get; set; }
    }
}
