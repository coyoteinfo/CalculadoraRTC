using System;
using System.Runtime.Serialization;

namespace Coyote.CalculadoraRTC.RegimeRegular.Api.Model.Output
{
    [DataContract]
    public class DownloadUrlOutput : IEquatable<DownloadUrlOutput>
    {
        [DataMember(Name = "downloadUrl", EmitDefaultValue = false)] public string DownloadUrl { get; set; }
        public DownloadUrlOutput() { }
        public DownloadUrlOutput(string downloadUrl) { DownloadUrl = downloadUrl; }
        public bool Equals(DownloadUrlOutput other) { return other != null && DownloadUrl == other.DownloadUrl; }
        public override bool Equals(object obj) { return Equals(obj as DownloadUrlOutput); }
        public override int GetHashCode() { return DownloadUrl == null ? 0 : DownloadUrl.GetHashCode(); }
        public override string ToString() { return "DownloadUrlOutput(downloadUrl=" + (DownloadUrl ?? "null") + ")"; }
    }
}
