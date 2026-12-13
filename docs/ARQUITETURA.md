# Arquitetura do TreinosApp

## 1. Visão geral

O sistema será organizado em frontend, backend e banco de dados.

## 2. Frontend

Tecnologias definidas:
- TypeScript
- React Native
- Expo

Uma base de código atenderá às plataformas Web, Android e iOS.

Diretório: `src/frontend`.

## 3. Backend

Tecnologias definidas:
- C#
- ASP.NET Core
- .NET 10

O backend será organizado por responsabilidades, mantendo o domínio independente de frameworks, banco de dados e interfaces externas.

Diretório: `src/backend`.

## 4. Domínio

Projeto criado:
- TreinosApp.Domain

Responsabilidade prevista:
- Representar conceitos e regras de negócio.
- Manter independência de infraestrutura.
- Não depender diretamente do PostgreSQL ou da API.

Ainda não existem entidades ou regras de negócio implementadas.

## 5. Persistência

Banco definido:
- PostgreSQL 18.

A integração com o banco ainda não foi implementada.

## 6. Testes

O diretório `tests` está reservado para os testes automatizados. Os projetos de teste ainda não foram criados.

## 7. Infraestrutura

O diretório `infra` está reservado para configurações e recursos de infraestrutura. Nenhuma implementação foi realizada até o momento.

## 8. Estado da arquitetura

Esta documentação registra as decisões e a estrutura planejada. Não representa funcionalidades ainda não implementadas.
