# CalculadoraRTC — Regras de negócio do Regime Regular

## 1. Objetivo e situação do levantamento

Construir uma biblioteca C# nativa, compatível com .NET Framework 4.5 (e com o target netstandard2.0 já previsto), que receba objetos/valores e devolva resultados tributários, sem HTTP, JSON, Java ou servidor adicional em tempo de execução. Equivalência dos cálculos, não da arquitetura Java.

Referência fixada: [ReceitaFederal/calculadora-rtc-regime-regular, commit 0d4b073da96db8d015e50736d1552bbc7623224e](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular/tree/0d4b073da96db8d015e50736d1552bbc7623224e), versão 1.7.3 conforme o inventário anterior.

Este é o levantamento inicial do fluxo principal, obtido pela leitura direta dos serviços, modelos e consultas indicados abaixo e do bloco de tratamentos da baseline SQL. Não representa uma auditoria completa da base após as 73 migrações, nem uma execução de testes Java/C#. NFS-e, pedágio, Simples Nacional e recursos auxiliares não foram aprofundados. Não implementar fórmulas de produção apenas com os exemplos da baseline: confrontar com a base final da mesma revisão.

## 2. Funcionalidades do fluxo principal

| Funcionalidade | Comportamento observado | Referência Java |
|---|---|---|
| Base CBS/IBS e IS | Composição de parcelas e verificação de vigência/negatividade | `BaseCalculoService` |
| Base unificada | Calcula bases RG, IS e SN por natureza, modelo e ano; permite validação da base declarada | `BaseCalculoUnificadaService`, `ElementoBaseCalculo`, `ProcessamentoItemService` |
| Seleção de tratamento | Resolve CST, cClassTrib, tratamento, nomenclatura e vínculo fiscal na data | `ProcessamentoItemService` |
| CBS/IBS | Seleciona alíquota, aplica expressões e calcula valor devido, redução, diferimento e monofasia | `CalculoCbsIbsService` |
| IS | Aplica alíquotas ad valorem/ad rem e expressões de base, cálculo e valor devido | `CalculoImpostoSeletivoService` |
| Compra governamental | Redução e redistribuição entre entes, com regras temporais | `CalculoTributoService`, `TributacaoCompraGovernamentalDomain` |
| Operação | Valida município/UF, resolve documento, calcula itens e totaliza | `CalculadoraService`, `CalculoTributoService` |

O processamento do IS precede CBS/IBS. A base do regime geral pode ser ajustada pelo IS efetivamente calculado. Cálculos de CBS, IBS estadual e IBS municipal usam o mesmo serviço na referência; não precisam de três motores diferentes. O Java executa partes em paralelo, decisão de infraestrutura que não é uma regra tributária.

## 3. Fórmulas e dados configuráveis

A tabela `TRATAMENTO_TRIBUTARIO` contém expressões de alíquota, alíquota efetiva, base, tributo calculado, tributo devido, percentual e valor de diferimento. A classificação resolve o tratamento por meio de `TRATAMENTO_CLASSIFICACAO`. Não codificar uma fórmula única para todos os tributos/classificações.

Exemplos efetivamente presentes no INSERT da baseline B0001 (não necessariamente os registros finais após as migrações):

| Tratamento (ID na baseline) | Fórmula de base | Fórmula de tributo |
|---|---|---|
| IS com cálculo (1) | Base informada | Base × alíquota ad valorem + quantidade × alíquota ad rem |
| Regime geral (3) | Base informada − IS informado + IS calculado | Base × alíquota |
| Regime diferenciado (4) | Base informada − IS informado + IS calculado | Base × alíquota × (1 − redução), observados os arredondamentos intermediários |
| Uniforme setorial (5) | Base informada | Base × alíquota |
| Alíquota zero (7) | Base informada − IS informado + IS calculado | Zero |
| Redução de base (13) | Base informada − redutor | Base × alíquota |
| Isenção (14) | Zero | Zero |
| Diferimento de energia (16) | Base informada | Calculado pela alíquota efetiva; devido zero; diferimento de 100% |

As alíquotas percentuais são convertidas para frações dentro do cálculo. Alíquotas ad rem são valores por unidade e não devem receber a mesma conversão. Preservar a política de arredondamento do item 6.

**Decisão pendente:** levantar as expressões distintas da base efetivamente migrada (e seus operadores/variáveis). Se forem poucos padrões estáveis, considerar métodos C# tipados com identificação explícita de fórmula; se a atualização dos dados depender de fórmulas livres, usar um avaliador aritmético restrito, sem execução de código externo. Não portar JEXL nem escolher dependência antes de levantar os padrões. Fórmula desconhecida deve falhar de modo explícito, nunca gerar zero silenciosamente.

## 4. Bases de cálculo

### 4.1. Métodos dedicados (BaseCalculoService)

- CBS/IBS: início 2026. Soma valor do bem, acréscimos, juros, multas, encargos, frete, IS, outros tributos e demais importâncias. Deduz COSIP, IPI, desconto incondicional, PIS/PIS-importação, COFINS/COFINS-importação, ICMS e ISS.
- IS sobre mercadorias: início 2027. Soma valor do bem, acréscimos, juros, multas, encargos, frete cobrado, outros tributos e demais importâncias. Deduz COSIP, IPI, desconto incondicional, bonificação, devolução de vendas, ICMS e ISS.
- CBS/IBS rejeita PIS e COFINS não zerados a partir de 2027; ambos rejeitam ICMS/ISS não zerados a partir de 2033. Os dois rejeitam base final negativa.
- Esses métodos não são os mesmos que o motor usa ao receber componentes unificados. Mantê-los separados se oferecidos como funções públicas.

### 4.2. Base unificada NF-e/NFC-e

`ElementoBaseCalculo` define as parcelas por natureza, modelo, vigência e base de destino. O serviço aceita modelos 55 e 65. Parcelas não aplicáveis são ignoradas, com aviso se não zeradas. O resultado interno não é arredondado; a função pública do endpoint oficial arredonda a 2 casas.

| Parcela (nomes fiscais) | Operação | Bases | Vigência inclusiva da referência | Restrição |
|---|---|---|---|---|
| vProd, vFrete, vSeg, vOutro | Soma | RG, IS, SN | 2026–2033 | 55/65 |
| vII | Soma | RG, IS | 2026–2033 | Bem; 55 |
| vIS | Soma | RG, SN | 2027–2033 | 55/65 |
| vDesc | Subtrai | RG, IS, SN | 2026–2033 | 55/65 |
| vPIS, vCOFINS | Subtrai | RG, IS | 2026 | 55/65 |
| vICMS, vFCP, vICMSMono | Subtrai | RG, IS | 2026–2032 | Bem; 55/65 |
| vICMSUFDest, vFCPUFDest | Subtrai | RG, IS | 2026–2032 | Bem; 55 |
| vISSQN | Subtrai | RG, IS | 2026–2032 | Serviço; 55/65 |

Não extrapolar a vigência de 2033 automaticamente. A base SN unificada não equivale à implementação completa do Simples Nacional.

### 4.3. Base fornecida pelo ERP

O fluxo principal permite fornecer diretamente a base, sem componentes, observadas as condições do IS. Se componentes forem fornecidos e houver base declarada, comparar os valores exatos e rejeitar divergências; quando não declarada, derivar pelos componentes. A inferência de natureza considera NCM/NBS. Na ausência de componentes, as regras legadas do IS permitem derivar a base do IBS/CBS pela base de IS acrescida do IS informado, e verificam consistência quando ambos estão presentes. Preservar estas condições, não confundir valor bruto com base tributável.

## 5. Seleção de alíquotas e validações

- Alíquota padrão: referência nacional por tributo/vigência e ajuste local por UF ou município, por acréscimo, decréscimo ou substituição. Se não houver ajuste, usa a referência. Valores negativos ou configuração incompleta podem resultar em erro.
- Alíquota uniforme nacional: referência do tributo. Uniforme setorial: consulta por NBS/classificação, com fallback por classificação. Fixa: consulta por classificação. Sem alíquota: observar tratamento/expressão. Classificação 510001 recebe tratamento especial de seleção padrão no código Java.
- Alíquotas nominais informadas: no motor de referência são proibidas antes de 2027 e exigidas a partir de 2027 quando a situação tributária requer o grupo IBS/CBS. São três valores (CBS, IBS UF, IBS municipal); zero informado é distinto de ausência. Uma expressão fixa de alíquota pode ser substituída pela nominal informada, segundo a condição do serviço.
- IS: resolve incidência, alíquotas ad valorem/ad rem e compatibilidade do documento conforme NCM/NBS e vigência. Preservar validações próprias de quantidade e unidade para ad rem.
- NCM e NBS não podem ser preenchidos simultaneamente. Validar existência, vínculo com a classificação e exigências por documento e vigência. NCM zero tem tratamento específico para documentos que o admitem.
- Verificar correspondência CST/cClassTrib, tratamento vigente, suspensão e tributação regular exigida. Validar UF/município e documento quando aplicável.
- Quantidade do item ausente recebe 1; unidade ausente recebe UN no processamento principal. Não generalizar esses valores para o IS.
- A configuração de IBS do Java pode habilitar/desabilitar o cálculo; NBS ou alíquota nominal informada também habilitam o cálculo correspondente. Investigar a configuração de referência antes de definir a opção pública.
- Monofasia: existem constantes de combustíveis no serviço (alíquotas, mistura e diferimento), além de um caso de alíquotas combinadas marcado como não implementado no Java. Classificar como comportamento de referência/homologação e não como valores legais universais. Não inventar cálculo para ramo incompleto.

## 6. Precisão numérica

`ArredondamentoUtils`: HALF_EVEN, 2 casas para valores fiscais, 4 para alíquotas publicadas; divisão interna com 34 dígitos significativos. A entrada de alíquotas pode ter até 34 casas, e valores monetários do item até 13 inteiros e 2 fracionários. Na monofasia a base representa quantidade, não necessariamente dinheiro. Não arredondar após cada operador indiscriminadamente.

CBS/IBS calcula alíquota nominal/efetiva publicada antes de multiplicar; arredonda a base monetária antes da conta, o tributo calculado e o devido em seus respectivos pontos de publicação. IS publica alíquotas a 4 casas e base a 2; o IS devido publicado alimenta CBS/IBS. Rateio: soma exata e arredondamento do total, truncamento individual e distribuição dos centavos pelos maiores restos, com desempate pela posição original.

**Proposta:** expor `decimal` na API C# sempre que suficiente para o domínio fiscal aceito. Usar `Math.Round(x, 2/4, MidpointRounding.ToEven)` nos pontos apropriados. `decimal` não reproduz integralmente o contexto de 34 dígitos; o teste Java de 1/3 exige precisamente 34 dígitos. Isso é uma diferença interna comprovada, mas não demonstra, sozinho, diferença de centavos nos resultados fiscais. Usar os vetores já existentes e casos de fronteira para comparar valores publicados com Java antes de eliminar `ExactDecimal`. Se houver divergências, restringir a aritmética de maior precisão aos cálculos que precisem dela; não criar conversores JSON. A opção de aceitar alíquotas com 34 casas precisa de decisão explícita se a interface for apenas decimal.

## 7. Compra governamental

Antes de 2027, o detalhe mantém a distribuição original. A partir de 2027, a União recebe a soma das alíquotas quando compradora. Para Estado ou Município, a CBS remanescente é arredondada a quatro casas depois da transferência, e o ente recebedor fica com a diferença para fechar a soma original; o outro IBS fica zero. O valor de cada tributo é recalculado pela base publicada e alíquota redistribuída, a duas casas. Preservar redução e diferimento associados e consultar o percentual de transferência por vigência. Não limitar os resultados ao total agregado se o ERP precisa dos valores por ente.

## 8. SQLite: consultas necessárias, não um ORM

Famílias de dados a confirmar no fluxo do cálculo:

- UF, município e tipo de documento fiscal, inclusive vigência/vínculos.
- CST, classificação tributária, situação e tratamento; flags e expressões necessárias.
- NCM/NBS e respectivas aplicabilidades/exceções, vínculo com tipo de documento.
- Alíquotas padrão/referência; ad valorem por produto/serviço e ad rem por produto; redução por tributo/classificação.
- Redutor de compra governamental e transferência de CBS.
- Versão da base para rastreabilidade do cálculo (proposta, não regra matemática).

Consultas inspecionadas: `TratamentoClassificacaoRepository.buscarTratamentoClassificacao` filtra vigência inclusiva; `AliquotaPadraoRepository.buscarAliquota` usa LEFT JOIN de referência e ajuste local com filtros por UF/município/data; `PercentualReducaoRepository.buscar` seleciona por classificação, tributo e data. Preservar cardinalidade, ausência e vigência. Não migrar todos os 26 repositórios nem as entidades JPA por obrigação. A implementação poderá consolidar consultas em um acesso de dados tributários simples, parametrizado e preferencialmente somente leitura.

## 9. Contrato C# proposto (a validar)

Métodos conceituais: `CalcularBaseIbsCbs`, `CalcularBaseImpostoSeletivo`, `CalcularBases`, `CalcularItem`, `CalcularOperacao`. A operação de vários itens pode ser uma conveniência para o ERP, reutilizando `CalcularItem` e a totalização correta.

Entrada mínima depende da funcionalidade: data do fato gerador, município/UF, tipo de documento quando aplicável, CST e cClassTrib, NCM ou NBS quando exigido, base ou componentes, quantidade/unidade e, condicionalmente, alíquotas nominais, informações do IS, tributação regular e compra governamental.

Saída: base, alíquota nominal/efetiva, valor calculado/devido por tributo, redução e diferimento quando aplicáveis, detalhes de monofasia e compra governamental quando necessários ao ERP. Totais como opção. Uma mensagem/erro de domínio simples é suficiente; não reproduzir Problem Details HTTP nem IDs/versões ROC. Omitir campo ou retornar null quando inaplicável, preservando a diferença entre ausência e valor zero quando fiscalmente significativa.

## 10. O que não migrar por padrão

Spring, controllers, endpoints, OpenAPI, Jackson/Newtonsoft.Json, conversores de JSON, builders Java, HTTP Problem Details, cache/configuração web, download, autenticação web, serialização de memória de cálculo, observabilidade da API e XML completo. Formatação de campos fiscais, quando necessária ao emissor, fica a cargo do consumidor; o motor entrega valores e informações fiscais tipadas.

No `CalculoTributoService` da referência, os métodos que montam devolução, transferência de crédito, ajuste de competência, estorno e créditos presumidos retornam null. A existência de modelos ROC não comprova cálculo implementado. Não criar regras fictícias nem declarar suporte funcional a esses casos. Validar posteriormente se são necessários em outra parte da aplicação.

## 11. Testes e ordem de implementação proposta

1. Construir funções de base e testes oficiais de limites, componentes, natureza e vigência. Não dependem do SQLite para a matemática.
2. Gerar/verificar a base final da referência; levantar expressões e variáveis distintas, ligações de classificação e alíquotas. Decidir se avaliador é necessário.
3. Implementar o núcleo puro de cálculo CBS/IBS/IS e precisão; usar casos de comparação do Java, não resultados produzidos pelo próprio C# como oráculo.
4. Implementar apenas as consultas indispensáveis e integrar o cálculo do item; depois, compra governamental, monofasia e totalização.
5. Comparar as saídas tributárias por caso com Java fixado e a mesma base; comprovar execução em .NET Framework 4.5 e netstandard2.0. Avaliar NFS-e/pedágio separadamente.

Testes oficiais identificados para reaproveitamento: `Teste_BaseCalculoService_CalcularCibs`, `Teste_BaseCalculoService_CalcularISMercadorias`, `BaseCalculoUnificadaServiceTest`, `Teste_AvaliadorExpressaoAritmetica`, `Teste_000001_1`, `Teste_200002_1`, `Teste_CalculoCbsIbsService_Diferimento`, testes de compras governamentais, `Teste_CasosFixosArredondamento`, `Teste_LoteArredondamento`, testes de vigência e nomenclatura. Os testes de avaliação aritmética e os dois exemplos de integração por classificação foram inspecionados; os demais são referências identificadas no inventário, ainda a conferir. Comparar valores, não bytes JSON ou nomes de classes.

## 12. Fontes primárias

Todos os caminhos estão fixados ao commit de referência. Diretório Java: `src/main/java/br/gov/serpro/rtc/`.

- [BaseCalculoService](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular/blob/0d4b073da96db8d015e50736d1552bbc7623224e/src/main/java/br/gov/serpro/rtc/domain/service/basecalculo/BaseCalculoService.java)
- [BaseCalculoUnificadaService](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular/blob/0d4b073da96db8d015e50736d1552bbc7623224e/src/main/java/br/gov/serpro/rtc/domain/service/basecalculo/BaseCalculoUnificadaService.java)
- [ElementoBaseCalculo](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular/blob/0d4b073da96db8d015e50736d1552bbc7623224e/src/main/java/br/gov/serpro/rtc/api/model/input/basecalculo/enumeration/ElementoBaseCalculo.java)
- [CalculadoraService](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular/blob/0d4b073da96db8d015e50736d1552bbc7623224e/src/main/java/br/gov/serpro/rtc/domain/service/CalculadoraService.java)
- [ProcessamentoItemService](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular/blob/0d4b073da96db8d015e50736d1552bbc7623224e/src/main/java/br/gov/serpro/rtc/domain/service/ProcessamentoItemService.java)
- [CalculoTributoService](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular/blob/0d4b073da96db8d015e50736d1552bbc7623224e/src/main/java/br/gov/serpro/rtc/domain/service/calculotributo/CalculoTributoService.java)
- [CalculoCbsIbsService](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular/blob/0d4b073da96db8d015e50736d1552bbc7623224e/src/main/java/br/gov/serpro/rtc/domain/service/calculotributo/CalculoCbsIbsService.java)
- [CalculoImpostoSeletivoService](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular/blob/0d4b073da96db8d015e50736d1552bbc7623224e/src/main/java/br/gov/serpro/rtc/domain/service/calculotributo/CalculoImpostoSeletivoService.java)
- [AvaliadorExpressaoAritmetica](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular/blob/0d4b073da96db8d015e50736d1552bbc7623224e/src/main/java/br/gov/serpro/rtc/domain/service/calculotributo/AvaliadorExpressaoAritmetica.java)
- [ArredondamentoUtils](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular/blob/0d4b073da96db8d015e50736d1552bbc7623224e/src/main/java/br/gov/serpro/rtc/shared/util/ArredondamentoUtils.java)
- [TratamentoTributario](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular/blob/0d4b073da96db8d015e50736d1552bbc7623224e/src/main/java/br/gov/serpro/rtc/domain/model/entity/TratamentoTributario.java)
- [TributacaoCompraGovernamentalDomain](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular/blob/0d4b073da96db8d015e50736d1552bbc7623224e/src/main/java/br/gov/serpro/rtc/api/model/roc/TributacaoCompraGovernamentalDomain.java)
- [Repositórios SQL/JPQL](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular/tree/0d4b073da96db8d015e50736d1552bbc7623224e/src/main/java/br/gov/serpro/rtc/domain/repository)
- [Baseline B0001](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular/blob/0d4b073da96db8d015e50736d1552bbc7623224e/flyway/sql/criacao/B0001__sistema_tributario_completo.sql)
- [Migrações Flyway](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular/tree/0d4b073da96db8d015e50736d1552bbc7623224e/flyway)

## 13. Decisões ainda abertas

A lista de métodos públicos e a organização de projetos são propostas, não contratos aprovados. Validar quais cálculos acessórios o cliente realmente precisa; confirmar base final e dados simulados; comparar decimal com Java; decidir tratamento de fórmulas desconhecidas. Preservar a branch atual até decidir o que reaproveitar; não alterar o repositório nesta análise. O levantamento é suficiente para redefinir a estratégia, mas não para afirmar cobertura integral da versão oficial ou conformidade fiscal em produção.
