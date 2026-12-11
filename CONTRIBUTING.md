# Guia de Contribuição

## Fluxo de desenvolvimento

O projeto utiliza Git Flow.

- master: versões estáveis.
- develop: desenvolvimento e integração.
- feature/\*: novas funcionalidades.
- release/\*: preparação de versões.
- hotfix/\*: correções emergenciais.

Alterações nas branches protegidas devem ser
realizadas através de Pull Requests.

## Padrão de commits

- [feat] Nova funcionalidade.
- [fix] Correção de defeito.
- [docs] Alteração de documentação.
- [refactor] Refatoração de código.
- [test] Criação ou alteração de testes.
- [chore] Tarefas de manutenção.
- [build] Alterações no processo de compilação.
- [ci] Alterações nos pipelines.
- [perf] Melhorias de desempenho.
- [security] Correções de segurança.

## Requisitos para contribuições

- Preservar a compatibilidade dos frameworks suportados.
- Manter os testes automatizados funcionando.
- Adicionar testes para novas regras de negócio.
- Não incluir credenciais ou informações sensíveis.
- Preservar a precisão dos cálculos tributários.
- Garantir aderência às especificações oficiais.
- Evitar dependências desnecessárias.

## Versionamento

O projeto utiliza Semantic Versioning (SemVer).

As tags de lançamento seguem o formato vMAJOR.MINOR.PATCH.

## Segurança

Consulte o arquivo SECURITY.md para reportar
vulnerabilidades de forma responsável.
