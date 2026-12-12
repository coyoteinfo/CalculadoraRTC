using System.Collections.Generic;

namespace Coyote.CalculadoraRTC.RegimeRegular.Domain.Service.Exception
{
    public class PlataformaDownloadNaoEncontradaException : System.Exception
    {
        public PlataformaDownloadNaoEncontradaException(string plataforma, IEnumerable<string> plataformasDisponiveis)
            : base(FormatacaoMensagem.Formatar("Plataforma de download '%s' não encontrada. Plataformas disponíveis: %s", plataforma,
                plataformasDisponiveis == null ? "null" : "[" + string.Join(", ", plataformasDisponiveis) + "]")) { }
    }
}
