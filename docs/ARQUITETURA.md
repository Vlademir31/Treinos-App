# Arquitetura do TreinosApp

## 1. Visão geral

O sistema será organizado em frontend, backend e banco de dados, com separação de responsabilidades e dependências controladas.

## 2. Frontend

Tecnologias definidas:
- TypeScript
- React Native
- Expo

Uma base de código atenderá às plataformas Web, Android e iOS.

Diretório: `src/frontend`.

A implementação ainda não foi iniciada.

## 3. Backend

Tecnologias definidas:
- C#
- ASP.NET Core
- .NET 10

O backend será organizado por responsabilidades, mantendo o domínio independente de frameworks, banco de dados e interfaces externas.

Diretório: `src/backend`.

## 4. Domínio

Projeto criado:
- `TreinosApp.Domain`

Responsabilidade prevista:
- Representar conceitos e regras de negócio.
- Manter independência de infraestrutura.
- Não depender diretamente do PostgreSQL ou da API.

O projeto foi compilado com sucesso.

Ainda não existem entidades ou regras de negócio implementadas.

## 5. Aplicação

Projeto criado:
- `TreinosApp.Application`

Referência configurada:
- `TreinosApp.Application` depende de `TreinosApp.Domain`.

Responsabilidade prevista:
- Organizar os casos de uso da aplicação.
- Orquestrar operações e regras de aplicação.
- Definir abstrações necessárias para comunicação com recursos externos.
- Manter as dependências direcionadas ao domínio.

Estrutura inicial criada:

```text
TreinosApp.Application/
├── Abstractions/
│   ├── Persistence/
│   └── Services/
├── Features/
├── DependencyInjection/
└── TreinosApp.Application.csproj
```

Os diretórios estão preparados, mas ainda não possuem contratos, serviços ou casos de uso implementados.

O projeto foi compilado com sucesso junto à solução.

## 6. Persistência

Banco definido:
- PostgreSQL 18.

Banco de desenvolvimento criado:
- `app_treinos`.

Usuário exclusivo da aplicação:
- `app_treinos`.

A conexão da aplicação, os mapeamentos e as migrações ainda não foram implementados.

## 7. Testes

O diretório `tests` está reservado para os testes automatizados. Os projetos de teste ainda não foram criados.

## 8. Infraestrutura

O diretório `infra` está reservado para configurações e recursos de infraestrutura. Nenhuma implementação foi realizada até o momento.

## 9. Estado da arquitetura

Projetos existentes:
- `TreinosApp.Domain`.
- `TreinosApp.Application`.

Dependência configurada:
- Application → Domain.

A solução foi compilada com sucesso.

Esta documentação diferencia a estrutura já criada das responsabilidades e funcionalidades ainda planejadas. A existência dos projetos não significa que suas funcionalidades estejam implementadas.
