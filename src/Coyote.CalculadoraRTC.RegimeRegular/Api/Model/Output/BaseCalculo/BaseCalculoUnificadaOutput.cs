using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Output.BaseCalculo
{
    [DataContract]
    public class BaseCalculoUnificadaOutput
    {
        [DataMember(Name = "baseRG", EmitDefaultValue = false)] public ExactDecimal BaseRG { get; private set; }
        [DataMember(Name = "baseIS", EmitDefaultValue = false)] public ExactDecimal BaseIS { get; private set; }
        [DataMember(Name = "baseSN", EmitDefaultValue = false)] public ExactDecimal BaseSN { get; private set; }
        [DataMember(Name = "avisos", EmitDefaultValue = false)] public IList<string> Avisos { get; private set; }
        public BaseCalculoUnificadaOutput() { }
        public BaseCalculoUnificadaOutput(ExactDecimal baseRG, ExactDecimal baseIS, ExactDecimal baseSN)
        { BaseRG = baseRG; BaseIS = baseIS; BaseSN = baseSN; Avisos = Array.AsReadOnly(new string[0]); }
        public BaseCalculoUnificadaOutput(ExactDecimal baseRG, ExactDecimal baseIS, ExactDecimal baseSN, IList<string> avisos)
        { BaseRG = baseRG; BaseIS = baseIS; BaseSN = baseSN; Avisos = avisos ?? new List<string>(); }
        public static BuilderImpl Builder() { return new BuilderImpl(); }
        public sealed class BuilderImpl
        {
            private ExactDecimal _BaseRG;
            private ExactDecimal _BaseIS;
            private ExactDecimal _BaseSN;
            private IList<string> _Avisos;
            public BuilderImpl BaseRG(ExactDecimal value) { _BaseRG = value; return this; }
            public BuilderImpl BaseIS(ExactDecimal value) { _BaseIS = value; return this; }
            public BuilderImpl BaseSN(ExactDecimal value) { _BaseSN = value; return this; }
            public BuilderImpl Avisos(IList<string> value) { _Avisos = value; return this; }
            public BaseCalculoUnificadaOutput Build() { return new BaseCalculoUnificadaOutput(_BaseRG, _BaseIS, _BaseSN, _Avisos); }
        }
    }
}
