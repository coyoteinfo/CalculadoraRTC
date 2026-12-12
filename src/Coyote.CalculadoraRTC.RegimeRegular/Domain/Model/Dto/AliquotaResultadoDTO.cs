using System;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Enumeration;
using Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Dto
{
    [DataContract]
    public sealed class AliquotaResultadoDTO : IEquatable<AliquotaResultadoDTO>
    {
        [DataMember(Name = "valorReferencia")]
        public ExactDecimal ValorReferencia { get; private set; }
        [DataMember(Name = "valorPadrao")]
        public ExactDecimal ValorPadrao { get; private set; }
        [DataMember(Name = "formaAplicacao")]
        public FormaAplicacaoEnum FormaAplicacao { get; private set; }

        public AliquotaResultadoDTO(ExactDecimal valorReferencia, ExactDecimal valorPadrao, FormaAplicacaoEnum formaAplicacao)
        {
            if (valorReferencia == null) throw new AliquotaReferenciaNaoEncontradaException();
            if (valorReferencia.CompareTo(ExactDecimal.Zero) < 0) throw new AliquotaNegativaException("referencia");
            if (valorPadrao != null)
            {
                if (valorPadrao.CompareTo(ExactDecimal.Zero) < 0) throw new AliquotaNegativaException("padrao");
                if (formaAplicacao == null) throw new FormaAplicacaoNaoDefinidaException();
                if (formaAplicacao == FormaAplicacaoEnum.ACRESCIMO) valorPadrao = valorReferencia.Add(valorPadrao);
                else if (formaAplicacao == FormaAplicacaoEnum.DECRESCIMO) valorPadrao = valorReferencia.Subtract(valorPadrao);
                else if (formaAplicacao != FormaAplicacaoEnum.SUBSTITUICAO) throw new FormaAplicacaoNaoTratadaException();
                if (valorPadrao.CompareTo(ExactDecimal.Zero) < 0) throw new AliquotaNegativaException("aplicavel");
            }
            else if (formaAplicacao != null) throw new AliquotaPadraoNaoEncontradaException();
            ValorReferencia = valorReferencia; ValorPadrao = valorPadrao; FormaAplicacao = formaAplicacao;
        }

        public ExactDecimal ValorAplicavel() { return ValorPadrao ?? ValorReferencia; }
        public bool Equals(AliquotaResultadoDTO other)
        { return other != null && object.Equals(ValorReferencia, other.ValorReferencia) && object.Equals(ValorPadrao, other.ValorPadrao) && object.Equals(FormaAplicacao, other.FormaAplicacao); }
        public override bool Equals(object obj) { return Equals(obj as AliquotaResultadoDTO); }
        public override int GetHashCode()
        { unchecked { return (ValorReferencia.GetHashCode() * 31 + (ValorPadrao == null ? 0 : ValorPadrao.GetHashCode())) * 31 + (FormaAplicacao == null ? 0 : FormaAplicacao.GetHashCode()); } }
        public override string ToString()
        { return "AliquotaResultadoDTO[valorReferencia=" + Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception.FormatacaoMensagem.Formatar("%s", ValorReferencia) + ", valorPadrao=" + (ValorPadrao == null ? "null" : Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception.FormatacaoMensagem.Formatar("%s", ValorPadrao)) + ", formaAplicacao=" + (FormaAplicacao == null ? "null" : FormaAplicacao.ToString()) + "]"; }
    }
}
