// Adaptado da Receita Federal do Brasil, MIT (2026).
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.BaseCalculo;
using Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input.Calculadora.Enumeration;
using Coyote.CalculadoraRTC.RegimeRegular.Domain.Model.Entity;
using Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Input
{
    [DataContract]
    public sealed class OperacaoInput
    {
        [DataMember(Name = "id")]
        public string Id { get; set; }
        [DataMember(Name = "versao")]
        public string Versao { get; set; }
        [DataMember(Name = "dhFatoGerador")]
        public DateTimeOffset? DhFatoGerador { get; set; }
        [DataMember(Name = "dataHoraEmissao")]
        public DateTimeOffset? DataHoraEmissao { get; set; }
        [DataMember(Name = "municipio")]
        public long? Municipio { get; set; }
        [DataMember(Name = "uf")]
        public string Uf { get; set; }
        [DataMember(Name = "tpDoc")]
        public int? TpDoc { get; set; }
        [DataMember(Name = "gCompraGov")]
        public CompraGovernamentalInput GCompraGov { get; set; }
        [DataMember(Name = "itens")]
        public List<ItemOperacaoInput> Itens { get; set; }
        public TipoEnteGovernamental GetTpEnteGov() { return GCompraGov == null ? null : GCompraGov.TpEnteGov; }
        public DateTime GetFatoGeradorAplicavel()
        {
            if (DhFatoGerador.HasValue) return DhFatoGerador.Value.Date;
            if (DataHoraEmissao.HasValue) return DataHoraEmissao.Value.Date;
            throw new DataFatoGeradorNaoInformadaException();
        }
    }
}
