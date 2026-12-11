# Etapa 01 — Core compartilhado

Verificação em 11/12/2026. Branch `feature/core-implementation`, criada de
`develop`; alterações locais para revisão, sem commit, push, merge, tag ou publicação.

## Resultado

Implementados o subconjunto decimal exato necessário à política numérica comum,
todos os métodos de `ArredondamentoUtils` e o acesso somente leitura às consultas
comuns de existência/descrição NCM/NBS e número da versão da base.
Os motores tributários, os contratos HTTP e os projetos dos regimes foram preservados.
Não foram criados projetos adicionais.

O código está pronto para revisão. A validação do runtime 4.5 original está registrada na revisão 01.1.

## Referências oficiais e análise

Cópias locais externas ao repositório .NET, sem modificações (`git status --short`
vazio nas duas referências):

| Referência | Versão do pom.xml | Commit |
| --- | --- | --- |
| [Regime Regular](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular/tree/0d4b073da96db8d015e50736d1552bbc7623224e) | 1.7.3 | `0d4b073da96db8d015e50736d1552bbc7623224e` |
| [Simples Nacional](https://github.com/ReceitaFederal/calculadora-rtc-simples-nacional/tree/a926d5a76095ac0295a6612a9a54db7ffead2396) | 1.0.2 | `a926d5a76095ac0295a6612a9a54db7ffead2396` |

Cada aplicação é um módulo Maven/Spring Boot 4.1.2, Java 25, com camadas
`api`, `domain`, `shared` e `config`; o Regular também tem `core` e suporte
específico a expressões, documentos/XML e serviços por tributo. O Simples tem
serviços próprios de atividades, fator R e cálculo. Dependem de Spring Web,
Security, Validation, JPA/Hibernate, sqlite-jdbc, cache Caffeine, OpenAPI,
Lombok e observabilidade. Essas dependências de aplicação não foram migradas.

A comparação por nome de arquivo encontrou 66 nomes comuns, com 39 arquivos
idênticos após normalizar fins de linha. Isso é inventário, não prova de que
todos pertençam ao Core. Foram identificados:

- Política numérica e respectivos testes idênticos, confirmados por SHA-256.
- Entidades NCM/NBS, classificações, anexos, exceções de aplicabilidade e várias
  consultas comuns com parâmetros de código/data.
- Serviços de nomenclatura e validações de compatibilidade com DFe/anexos;
  enums `SiglasDFeEnum`, `ModoValidacaoNomenclatura`, `NomenclaturaResultEnum`;
  exceções de domínio para códigos ausentes/incompatíveis.
- Consulta da última versão por maior ID e tratamento de ausência da versão.
- Serializers que delegam a formatação decimal à política compartilhada;
  deserialização ISO de datas e data/hora com offset.

Enums, exceções e serviços de nomenclatura não foram copiados isoladamente:
seu uso real exige portar o conjunto de resolução de classificações/anexos e
suas consultas, fora da infraestrutura mínima implementada. Tampouco foi
migrado `DateTimeUtils` apenas por ser um utilitário: sua presença no Regular
não comprova uma abstração comum necessária. Não foram criados DTOs sem uso,
serializers acoplados a Jackson nem regras tributárias novas.

Os testes oficiais incluem JUnit/Mockito, verificações de arquitetura/hash,
integrações Spring, regressões JSON e XML no Regular. Os casos numéricos comuns
foram migrados; as suítes completas das aplicações Java não foram executadas.

## Política numérica e diferenças técnicas

Nas fontes de produção analisadas, `RoundingMode`/`MathContext` aparecem apenas
em `shared/util/ArredondamentoUtils.java`: HALF_EVEN e contexto de divisão de
34 dígitos significativos; DOWN aparece exclusivamente no truncamento dos rateios.
Não há precisão interna fixa para adição, subtração, multiplicação ou percentual.
Valores fiscais têm 2 casas; alíquotas publicadas, 4; apresentação da alíquota,
2 a 4; quantidades inteiras são reconhecidas antes de arredondar a 4 casas.
Totais somam valores já publicados. O rateio preserva o total e desempata pela
posição de entrada. O contrato oficial do rateio exige parcelas não negativas
e não nulas; não foi inventada validação tributária adicional para esse contrato.

`decimal` tem precisão insuficiente para a divisão de 34 dígitos e para produtos
exatos de entradas extensas. `ExactDecimal` usa `System.Numerics.BigInteger`
e escala `Int32` assinada, incluindo notação exponencial. Implementa somente
as operações necessárias, não toda a API BigDecimal. Não há limites monetários
artificiais nem conversões via ponto flutuante. Escala e operações sobre escala
usam overflow explícito; memória/tempo continuam limitados pelo processo.
Não se promete equivalência em entradas patológicas próximas a Int32.Min/MaxValue:
há diferenças de exceção e de saturação de escala de zeros em Java.

O arredondamento usa quociente/resto inteiros, preservando sinal e empates.
A divisão conserva a escala preferida de resultados exatos e 34 dígitos dos
resultados inexatos, inclusive no transporte que aumenta a ordem de grandeza.
`Equals` inclui escala, como BigDecimal.equals; `CompareTo` ignora escala.
Formatação e parsing usam cultura invariável. Constantes de limites oficiais
foram preservadas, sem aplicar silenciosamente validadores dos futuros motores.

Nulos propagam nos métodos aritméticos binários, conversões percentuais e
arredondamentos conforme o Java. Totais com elementos nulos e formatadores com
entrada nula falham: `ArgumentNullException` substitui NullPointerException.
Divisão por zero usa `DivideByZeroException`; escala fora do intervalo usa
`OverflowException`, em vez das exceções Java. Erros de parsing usam
`FormatException`. Nenhuma exceção foi convertida em zero ou valor padrão.

As ADR003 registram diferenças importantes entre motores: o Regular reutiliza
bases/alíquotas publicadas em cálculos seguintes; o Simples normalmente mantém
a alíquota integral, salvo exigência específica do documento. `TaxMath` fornece
as operações; não escolhe esses pontos de arredondamento pelos motores.

## Base oficial e provider

Ambos os perfis `application-offline.yml` usam
`jdbc:sqlite:file:./calculadora/db/calculadora-pro.db?mode=ro&date_class=TEXT&date_string_format=yyyy-MM-dd`.
O arquivo é externo ao JAR, não estava presente nas cópias locais e não foi
inventado um banco de produção. O Regular fornece `flyway/flyway-pro.conf`,
baseline `B0001`, 73 migrações `V0002` a `V0074` e callbacks antes/depois.
O Simples remete a esses mesmos scripts na ADR009.

O baseline confirma `NCM`, `NBS`, `VERSAO_BASE_DADO`, chaves primárias, datas
TEXT ISO, constraints de fim >= início e relações das tabelas de aplicabilidade
com classificações/anexos. Há tipos REAL para alíquotas em outras tabelas:
a conversão JDBC/BigDecimal dessas colunas deverá ser estudada quando tais
consultas forem migradas. Esta etapa não lê valores monetários do SQLite.
Os callbacks configuram journal DELETE e integridade; as migrações pertencem
ao processo externo de manutenção. Nenhum script oficial foi alterado.

OfficialDatabase recebe caminho configurável e abre conexões descartáveis com
SQLITE_OPEN_READONLY e 	rusted_schema=OFF.
Mantém nomes de tabela/coluna e parâmetros tipados para código, prefixo e data.
`SUBSTR` corresponde ao SUBSTRING JPQL; os trims da descrição são preservados.
Datas são `yyyy-MM-dd`, sem horário/fuso, com BETWEEN inclusivo e COALESCE para
fim nulo. A última versão é a linha de maior `VRBD_ID`, não a maior string.
Ausência dessa linha mantém a mensagem oficial em `InvalidOperationException`.
Não há migração, criação de arquivo ou escrita pelo componente.

A atualização da base independe do NuGet: o host pode substituir um arquivo
compatível entre consultas. Não há negociação automática de schema nem garantia
de troca simultânea a consultas em andamento: o host deve coordená-la. Os testes
usam apenas três DDLs oficiais extraídos sem alterações e linhas sintéticas,
em diretórios temporários únicos; isso não comprova todas as migrações ou a
compatibilidade com qualquer versão futura do banco completo.

O NuGet `System.Data.SQLite.Core` 1.0.119 incluía SQLite 3.46.1. A versão
`System.Data.SQLite` 2.0.5 oferece assets para netstandard2.0 e net471, acima
do requisito .NET Framework 4.5. A variante gerenciada 1.0.119 continua
importando funções específicas de `SQLite.Interop.dll`.

O Core consome somente os binários de
[SourceGear.sqlite3 3.55.0](https://www.nuget.org/packages/SourceGear.sqlite3/3.55.0)
via `PackageDownload` fixo. O pacote Core inclui DLLs nativas por RID com
nome específico da biblioteca. O código comum usa um subconjunto da API C
do SQLite e referências de framework, sem dependências de runtime gerenciado
do pacote SourceGear. O instalador NuGet copia as variantes Windows
x86/x64 para `rtc-sqlite/` do consumidor Framework. Esse alvo seleciona
o binário pela arquitetura do processo. Foram testados Windows x86/x64
para net45 e Windows x64 para netstandard2.0 no .NET 10. Os outros RIDs
distribuídos precisam de testes de execução próprios.

O carregamento valida a versão nativa antes de abrir um banco. A versão
3.55.0 inclui a correção da CVE-2025-6965 publicada em 3.50.2
([registro de CVEs](https://www.sqlite.org/cves.html)).
A auditoria NuGet cobre as dependências gerenciadas. A versão nativa foi
confirmada por teste de execução. `OpenConnection` passou a ser interno e
erros nativos são propagados como `IOException`.

## Arquivos e rastreabilidade

Nos caminhos abaixo, `J/` significa `src/main/java/br/gov/serpro/rtc/` em ambos
os commits acima, salvo indicação explícita.

| Java original | C# / responsabilidade | Validação |
| --- | --- | --- |
| `J/shared/util/ArredondamentoUtils.java`: multiplicar, subtrair, dividir, totalizar | `Numerics/TaxMath.cs`: Multiply, Subtract, Divide, Total; operações em `Numerics/ExactDecimal.cs` | TaxMathTests, ExactDecimalTests, JavaOracleTests |
| Mesmo arquivo: percentualParaFracao, fracaoParaPercentual | TaxMath.PercentToFraction, FractionToPercent | TaxMathTests, JavaOracleTests |
| Mesmo arquivo: arredondarValorFiscal, arredondarAliquotaPublicada, arredondarAliquota | TaxMath.RoundFiscalValue, RoundPublishedRate, RoundRate | TaxMathTests, JavaOracleTests |
| Mesmo arquivo: ratearValorFiscal | TaxMath.AllocateFiscalValue; sort com desempate explícito porque List.Sort não é estável | Casos oficiais e 2.000 amostras determinísticas em TaxMathTests |
| Mesmo arquivo: formatarMoeda, formatarAliquota, formatarQuantidade e constantes | TaxMath.FormatCurrency, FormatRate, FormatQuantity e constantes em inglês | TaxMathTests, JavaOracleTests |
| `J/domain/repository/NcmRepository.java`: existeNcm, buscarDescricaoNcm | `Data/OfficialDatabase.cs`: NcmExists, GetNcmDescription | OfficialDatabaseTests |
| `J/domain/repository/NbsRepository.java`: existeNbs, buscarDescricaoNbs | OfficialDatabase.NbsExists, GetNbsDescription | OfficialDatabaseTests |
| Regular `J/domain/repository/VersaoBaseDadosRepository.java`; Simples `J/api/versao/repository/VersaoBaseDadosRepository.java`: findTopByOrderByIdDesc; respectivos VersaoBaseDadosService.getUltimaVersao | OfficialDatabase.GetLatestVersion (somente número da versão; sem copiar entidade/DTO sem uso) | OfficialDatabaseTests |
| Regular `flyway/sql/criacao/B0001__sistema_tributario_completo.sql` | `tests/.../Fixtures/OfficialSchema.sql`: DDL oficial de três tabelas para testes, sem mudança de schema | OfficialDatabaseTests |
| `src/test/java/br/gov/serpro/rtc/testesunitarios/shared/Teste_ArredondamentoUtils.java` | `tests/.../TaxMathTests.cs`, casos e propriedades migrados | xUnit |

Demais arquivos: csproj Core adiciona referência de framework, provider e
README/avisos no pacote; csproj Core.Tests adiciona referência ao Core e cópia
dos fixtures; `JavaOracleTests.cs` lê resultados congelados;
`Fixtures/JavaOracle.java` gera esses resultados com a classe oficial sem alterações;
`Fixtures/FrameworkSmoke.cs.txt` permite executar o asset net45 sem novo projeto;
`src/...Core/README.md` documenta consumo/limites;
`THIRD-PARTY-NOTICES.txt` preserva integralmente a licença MIT/copyright 2026
da Receita Federal e é incluído no NuGet. LICENSE e demais arquivos protegidos
não foram modificados.

## Resultados esperados independentes

O SHA-256 da classe Java, normalizando CRLF para LF, coincide nos dois repositórios:
`bdb9540b3085acf64656c734763a3a9e363a42f9b51e33a69c6407d26dad0495`.
O teste oficial comum também coincide:
`41abe255f9f0ecd6eae08313589cd7010be5761cfab059cece5f780cb243bb7e`.

Além dos casos JUnit migrados, foram gerados 1.243 vetores por execução real
do Java oficial: 13 pares de borda e 100 pares pseudoaleatórios com semente
20261117, cada par em 11 operações. Incluem coeficientes de 180/130 bits,
escalas negativas/positivas, valores negativos, zeros, empates e transporte
de dígito. O TSV guarda texto e escala, comparados pelo C# sem recalcular
o esperado. Os testes não precisam de Java, compilador ou rede.

Geração usada: Java 25.0.3 local e Eclipse ECJ 3.44.0 (ferramenta temporária,
nunca dependência NuGet), compilando a classe oficial sem alteração e o
gerador com `-17`. SHA-256 do JAR ECJ obtido do Maven Central:
`14c46ddc2e511c46c998da728f6a80f13a689c920f3832402f7ad150f6a6188d`.

Para regenerar, com `$java`, `$ecj`, `$reference` (arquivo Java oficial) e
`$output` (diretório externo temporário) definidos pelo desenvolvedor:

```powershell
& $java -jar $ecj -17 -d $output $reference tests/Coyote.CalculadoraRTC.Core.Tests/Fixtures/JavaOracle.java
& $java -cp $output JavaOracle | Set-Content -Encoding utf8 tests/Coyote.CalculadoraRTC.Core.Tests/Fixtures/JavaOracle.tsv
```

## Verificação da solution

SDK 10.0.402. Executados com sucesso:

```text
dotnet restore Coyote.CalculadoraRTC.sln
dotnet build Coyote.CalculadoraRTC.sln --configuration Release --no-restore
dotnet test Coyote.CalculadoraRTC.sln --configuration Release --no-build
```

Build: zero erros e zero warnings. Testes: **1.317 executados, 1.317 aprovados,
zero reprovados, zero ignorados**. Os três outros projetos de teste existentes
não possuem casos e o runner informou isso; não são cobertura dos motores.
Os 2.000 casos do teste de propriedade estão dentro de um Fact, não foram
contados novamente como testes xUnit independentes.

## Verificação .NET Framework 4.5

`dotnet build src/Coyote.CalculadoraRTC.Core/Coyote.CalculadoraRTC.Core.csproj -c Release -f net45`:
sucesso, zero warnings/erros. Compilação contra reference assemblies 4.5;
nenhuma mudança no TargetFrameworks. Smoke do asset net45 em processos
**x86 e x64**: divisão, arredondamento, carregamento SQLite, consulta e rejeição
de escrita aprovados. Runtime instalado: **.NET Framework 4.8.1**
(`Version=4.8.10008`, `Release=534296`), CLR 4.0.30319.42000.
A execução no runtime original também passou, conforme a revisão 01.1 abaixo.

O smoke foi executado em um consumidor temporário que restaurou o NuGet local.
O programa está em `Fixtures/FrameworkSmoke.cs.txt` e recebe o caminho de uma
base de teste preparada com `OfficialSchema.sql`. O teste confirmou a versão
nativa, consultas, vigência e ausência de criação de arquivo.

## Verificação .NET Standard 2.0

`dotnet build src/Coyote.CalculadoraRTC.Core/Coyote.CalculadoraRTC.Core.csproj -c Release -f netstandard2.0`:
sucesso, zero warnings/erros. Esse é o asset selecionado pelos testes net10.
Standard é contrato de APIs, não um runtime separado.

## Verificação de dependências e NuGet

`dotnet list Coyote.CalculadoraRTC.sln package --vulnerable --include-transitive`:
nenhum pacote vulnerável nas fontes consultadas em 11/12/2026. A versão
dos binários SQLite redistribuídos foi verificada separadamente em execução.
`dotnet pack` do Core Release gerou localmente o pacote 1.0.0 com os dois
assets gerenciados, binários SQLite por RID, README e avisos de licença.
O primeiro pack informou falta de README; o README foi incluído no pacote.
Não houve publicação. A versão 1.0.0 é o default existente, não uma decisão
de versionamento de release.

## Próxima etapa e pendências

O Regime Regular poderá consumir `ExactDecimal` e `TaxMath`, preservando
explicitamente seus próprios pontos de publicação, e as consultas de
`OfficialDatabase`. Antes disso, obter uma base oficial completa e compatível,
validar sua versão/schema e portar as consultas específicas com seus testes.
Não transformar REAL de alíquotas em double por conveniência sem comparar
com o JDBC oficial. O conjunto de nomenclatura pode ser migrado como unidade
quando houver consumidor real, mantendo códigos e mensagens oficiais.

Permanecem a validação da base completa e de suas atualizações, e a revisão de metadados para publicação.

## Revisão técnica 01.1

A solution Release e os builds separados de net45 e netstandard2.0 passaram.
Foram aprovados 1.318 testes, sem falhas ou ignorados, incluindo os 1.243
vetores Java. `tests/scripts/Test-CorePackage.ps1` empacota localmente, monta a
base sintética com Python, restaura consumidores descartáveis e limpa sua pasta
temporária. O script imprime a chave Release real do Framework.

No host com .NET Framework 4.8.1, passaram executáveis com PackageReference
x86 e x64, o caminho transitivo x64 por um projeto intermediário e um projeto
clássico x86 com packages.config restaurado e compilado pelo MSBuild completo.
Todos carregaram SQLite 3.55.0 e verificaram consultas e rejeição de escritas.
No consumidor x64, a falta da DLL retornou erro Win32 126 e a troca pela DLL
x86 retornou 193. O script não instala runtimes. Em uma VM offline de Windows Server 2012 RTM
(build 9200, convidado AMD64), os consumidores x86 (WOW64) e x64 passaram
com as DLLs do NuGet final. O registro apresentou Release 378389 (0x5c615),
o CLR reportou 4.0.30319.17929, ambos os processos carregaram SQLite 3.55.0
e os dois retornaram código zero. A base era sintética com DDL oficial.
O teste verificou a versão da base, descrição e vigência NCM, ausência de
criação de arquivo, conexão somente leitura e rejeição de DELETE.
SHA-256 do NuGet validado:
`fa2f76f712442b9e8898576992019ca3f6c0b834a8367184f69cb3165db478a8`.

Em net45 a carga usa caminho absoluto e restringe a busca das dependências
à pasta da DLL e ao System32. O Windows precisa suportar os flags de
`LoadLibraryEx`, disponíveis a partir do Windows 8/Server 2012 ou em
Windows 7/Server 2008 R2 com KB2533623. A inspeção dos binários x86/x64
mostrou apenas KERNEL32.dll na tabela de imports. O Windows mais antigo exercitado foi o Server 2012 RTM. O carregador também procura
`bin/rtc-sqlite` sob a raiz da aplicação para hosts web. A execução em IIS,
incluindo publicação, identidade do pool e shadow copy, ainda precisa de
validação em um host habilitado.

O Java usa limites por campo, como 13 dígitos inteiros e 2 casas em valores
fiscais e 3 dígitos inteiros e até 34 casas para alíquotas com precisão integral.
Esses limites pertencem aos DTOs e validadores de cada motor. O Core limita
texto de entrada e expansões de potência/formatação a 100.000 posições,
com falha explícita por overflow. Esse é um orçamento de recursos, sem
arredondamento adicional nem teto monetário. Coeficiente e escala permanecem
exatos. Comparações usam ordem decimal e dígitos do coeficiente, sem
materializar zeros para alinhar escalas. Operações triviais com zero e
arredondamento de valores muito pequenos evitam potências grandes.

O pacote de origem `SourceGear.sqlite3` 3.55.0 veio do NuGet.org. SHA-256 do
arquivo restaurado:
`a07646438d251e0ca8530462518bb09a153a75b5a766002b1743ca46922ada77`.
Os binários redistribuídos acompanham `SQLite-LICENSE.txt`. O item
`PackageDownload` aparece nos metadados de restore, fora dos targets do
grafo de dependências em `project.assets.json`. A auditoria NuGet da solution
não sinalizou dependências gerenciadas. Ela não atesta o SQLite embarcado.
A documentação de NuGet e GitHub não estabelece cobertura de
`PackageDownload` pelo Dependency Graph ou Dependabot. A revisão local
não confirmou alertas no repositório remoto para esse item.

Para atualizar, consultar o [registro de CVEs do SQLite](https://www.sqlite.org/cves.html)
e o [pacote de origem](https://www.nuget.org/packages/SourceGear.sqlite3).
Conferir assinatura e hash do novo pacote, atualizar `RtcSqliteVersion` e
a versão esperada nos testes e repetir a validação do carregamento e do
NuGet final. Consultar
[PackageDownload](https://learn.microsoft.com/en-us/nuget/consume-packages/packagedownload-functionality)
e [ecossistemas do Dependency Graph](https://docs.github.com/en/code-security/reference/supply-chain-security/dependency-graph-supported-package-ecosystems)
para o escopo da cobertura automatizada.
