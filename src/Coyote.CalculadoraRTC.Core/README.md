# Coyote.CalculadoraRTC.Core

Infraestrutura compartilhada das calculadoras RTC, compatível com `net45` e
`netstandard2.0`. Esta biblioteca ainda não implementa os motores tributários.

## Aritmética

```csharp
using Coyote.CalculadoraRTC.Core.Numerics;

var value = ExactDecimal.Parse("987654.32");
var rate = ExactDecimal.Parse("1.6839379378389463610262954");
var tax = TaxMath.RoundFiscalValue(
    TaxMath.Multiply(value, TaxMath.PercentToFraction(rate)));
var text = TaxMath.FormatCurrency(tax); // "16631.49"
```

`ExactDecimal` guarda coeficiente inteiro de precisão arbitrária e escala decimal.
Não há conversão intermediária para `decimal`, `float` ou `double`.
`TaxMath` preserva a política compartilhada de `ArredondamentoUtils`: operações
exatas, divisão com 34 dígitos significativos, publicação HALF_EVEN e rateio por
maior resto. A decisão de quando publicar cada número pertence a cada motor.
`Equals` considera a escala; `CompareTo` compara o valor numérico.

## Base oficial

```csharp
using Coyote.CalculadoraRTC.Core.Data;

var database = new OfficialDatabase(@"C:\dados\calculadora-pro.db");
var version = database.GetLatestVersion();
var exists = database.NcmExists("01012100", new System.DateTime(2026, 1, 1));
```

O arquivo deve ser fornecido e mantido pelo consumidor, com schema compatível
com as referências registradas em `docs/core-implementation.md` no repositório.
As consultas abrem conexões somente leitura, sem pooling e sem criar arquivos.
Datas usam apenas ano, mês e dia, sem conversão de fuso. A vigência inclui os
dois limites e admite fim nulo. Descrições ausentes retornam `null`.
A substituição do banco deve ser coordenada pelo host entre consultas, sem
conexões abertas; não há sincronização automática entre processos.

## Distribuição e limitações

O pacote inclui SQLite 3.55.0, obtido de
[SourceGear.sqlite3](https://www.nuget.org/packages/SourceGear.sqlite3/3.55.0).
A biblioteca carrega o binário nativo correspondente à arquitetura do processo.
Os alvos Windows x86/x64 do Framework recebem as DLLs sob `rtc-sqlite/` na pasta
da aplicação. Preserve essa estrutura ao distribuir a saída do build. Aplicações
.NET modernas resolvem o binário a partir dos assets por RID no NuGet.

SQLite 3.55.0 inclui a correção da CVE-2025-6965, publicada em 3.50.2.
O Core exige no mínimo 3.55.0 em execução e desativa `trusted_schema` em cada
conexão. Consulte o [registro SQLite de CVEs](https://www.sqlite.org/cves.html).
As consultas públicas continuam em `OfficialDatabase`. A conexão e o provider
passaram a ser internos.

O asset net45 foi exercitado em processos Windows x86 e x64 no Framework 4.5 original (Server 2012 RTM) e no Framework 4.8.1. O asset netstandard2.0
foi exercitado no .NET 10 Windows x64.

Código adaptado dos projetos da Receita Federal do Brasil sob MIT, com aviso
preservado em `THIRD-PARTY-NOTICES.txt`, incluído no pacote.
