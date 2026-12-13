# Progresso do TreinosApp

Última atualização: 13/12/2026.

## 1. Ambiente

- [x] Node.js instalado.
- [x] .NET SDK 10 instalado.
- [x] Git instalado.
- [x] Visual Studio Code instalado.
- [x] PostgreSQL 18 configurado.
- [x] Usuário exclusivo da aplicação criado.
- [x] Banco app_treinos criado.
- [x] Acesso do usuário da aplicação validado.

## 2. Estrutura inicial

- [x] Diretório principal criado.
- [x] Diretório src/backend criado.
- [x] Diretório src/frontend criado.
- [x] Diretório tests criado.
- [x] Diretório docs criado.
- [x] Diretório infra criado.
- [x] Solução TreinosApp.slnx criada.

## 3. Backend

### 3.1 Domínio

- [x] Projeto TreinosApp.Domain criado.
- [x] Projeto adicionado à solução.
- [x] Classe genérica inicial removida.
- [x] Compilação do domínio validada.

### 3.2 Aplicação

- [x] Projeto TreinosApp.Application criado.
- [x] Projeto adicionado à solução.
- [x] Referência ao TreinosApp.Domain configurada.
- [x] Classe genérica inicial removida.
- [x] Estrutura inicial de diretórios criada.
- [x] Compilação da solução validada.

Estrutura inicial:

```text
TreinosApp.Application/
├── Abstractions/
│   ├── Persistence/
│   └── Services/
├── Features/
├── DependencyInjection/
└── TreinosApp.Application.csproj
```

Ainda não foram implementados contratos, casos de uso ou serviços.

## 4. Documentação

- [x] README.md inicial.
- [x] ARQUITETURA.md inicial.
- [x] DECISOES.md inicial.
- [x] PROGRESSO.md inicial.
- [x] Documentação atualizada após a criação da camada Application.

## 5. Situação atual

Projetos existentes:
- TreinosApp.Domain.
- TreinosApp.Application.

A solução compila corretamente.

Ainda não foram implementados:
- Entidades de domínio.
- Regras de negócio.
- Casos de uso.
- Contratos de persistência.
- API.
- Infraestrutura de persistência.
- Integração da aplicação com PostgreSQL.
- Frontend.
- Testes automatizados.

## 6. Próxima etapa

Planejar e criar o projeto da API (TreinosApp.Api), integrado à solução e à camada Application, mantendo as responsabilidades e dependências arquiteturais definidas.

## 7. Versionamento e GitHub

- [x] Git inicializado.
- [x] Branch principal main criada.
- [x] Arquivo .gitignore configurado.
- [x] Primeiro commit criado: 3450c85.
- [x] Repositório remoto origin configurado.
- [x] Branch main publicada no GitHub.
- [x] Rastreamento origin/main configurado.
- [x] Documentação da publicação inicial registrada no commit 375239b.

Repositório:
https://github.com/Vlademir31/Treinos-App
