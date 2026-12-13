# Decisões do TreinosApp

## DEC-001 — Aplicativo multiplataforma

Status: Aprovada.

O sistema atenderá Web, Android e iOS.

Será utilizada uma base compartilhada com React Native, Expo e TypeScript.

## DEC-002 — Backend

Status: Aprovada.

O backend será desenvolvido em C# com ASP.NET Core e .NET 10.

## DEC-003 — Banco de dados

Status: Aprovada.

O banco de dados será PostgreSQL 18.

Ambiente local definido:
- Host: 127.0.0.1
- Porta: 5433
- Banco: app_treinos
- Usuário da aplicação: app_treinos

## DEC-004 — Separação de responsabilidades

Status: Aprovada.

O domínio deverá permanecer independente de frameworks, persistência e interfaces externas.

## DEC-005 — Documentação contínua

Status: Aprovada.

Ao final de cada etapa concluída:
- Atualizar o README quando necessário.
- Registrar decisões técnicas.
- Atualizar o progresso.
- Registrar validações realizadas.
- Identificar a próxima etapa.

## DEC-006 — Isolamento do projeto

Status: Aprovada.

O TreinosApp será desenvolvido de forma independente do projeto EsteticaAutomotiva.

## DEC-007 — Segurança de credenciais

Status: Aprovada.

Senhas e credenciais não deverão ser armazenadas diretamente no código-fonte ou em arquivos versionados.
