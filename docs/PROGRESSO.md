# Progresso do TreinosApp

Última atualização: 13/12/2026.

## 1. Ambiente de desenvolvimento

- [x] Node.js instalado.
- [x] .NET SDK 10 instalado.
- [x] Git instalado.
- [x] Visual Studio Code instalado.
- [x] PostgreSQL 18 instalado e configurado.
- [x] Android SDK configurado.
- [x] Java configurado.
- [x] Extensões necessárias do VS Code instaladas.

## 2. Banco de dados

- [x] Serviço PostgreSQL 18 configurado na porta 5433.
- [x] Usuário exclusivo `app_treinos` criado.
- [x] Banco `app_treinos` criado.
- [x] Acesso do usuário da aplicação validado.
- [x] Credenciais mantidas fora do código-fonte.

Ainda não foram criadas tabelas, entidades persistidas ou migrações.

## 3. Estrutura inicial

- [x] Diretório principal criado.
- [x] Diretório `src/backend` criado.
- [x] Diretório `src/frontend` criado.
- [x] Diretório `tests` criado.
- [x] Diretório `docs` criado.
- [x] Diretório `infra` criado.
- [x] Solução `TreinosApp.slnx` criada.
- [x] Repositório Git inicializado.

A base compartilhada `src/frontend` atenderá Web, Android e iOS.

## 4. Backend

### 4.1 Domínio

Projeto: `TreinosApp.Domain`.

- [x] Projeto criado.
- [x] Projeto adicionado à solução.
- [x] Classe genérica inicial removida.
- [x] Configuração .NET 10 validada.
- [x] Compilação validada.

Ainda não foram implementadas entidades ou regras de domínio.

### 4.2 Aplicação

Projeto: `TreinosApp.Application`.

- [x] Projeto criado.
- [x] Projeto adicionado à solução.
- [x] Referência ao Domain configurada.
- [x] Classe genérica inicial removida.
- [x] Estrutura inicial de diretórios criada.
- [x] Compilação validada.

Estrutura:

```text
TreinosApp.Application/
├── Abstractions/
│   ├── Persistence/
│   └── Services/
├── Features/
├── DependencyInjection/
└── TreinosApp.Application.csproj
```

Ainda não foram implementados contratos, serviços ou casos de uso.

### 4.3 API

Projeto: `TreinosApp.Api`.

- [x] Projeto ASP.NET Core Web API criado.
- [x] Projeto configurado para .NET 10.
- [x] Projeto adicionado à solução.
- [x] Referência à camada Application configurada.
- [x] Código de exemplo de previsão do tempo removido.
- [x] Configuração inicial do OpenAPI realizada.
- [x] Redirecionamento HTTP para HTTPS configurado.
- [x] Compilação da solução validada.
- [x] Execução local da API validada.
- [x] Documento OpenAPI consultado com sucesso.

Validação realizada:

- Endereço local: `http://localhost:5274`.
- Documento: `/openapi/v1.json`.
- Resposta HTTP: `200`.
- Versão OpenAPI retornada: `3.1.1`.
- Ambiente de execução: Development.

A API está criada e executável, mas ainda não possui endpoints funcionais de negócio.

## 5. Documentação

- [x] `README.md` atualizado.
- [x] `docs/ARQUITETURA.md` atualizado.
- [x] `docs/DECISOES.md` criado.
- [x] `docs/PROGRESSO.md` atualizado.

A documentação diferencia funcionalidades implementadas, estruturas existentes e requisitos planejados.

## 6. Escopo funcional planejado

O aplicativo deverá contemplar:

- [x] Planejamento de uma base multiplataforma Web, Android e iOS.
- [x] Definição de diferentes modalidades de treinamento.
- [x] Planejamento de biblioteca de exercícios com demonstrações animadas e orientações de postura.
- [x] Planejamento de acompanhamento da evolução física.
- [x] Planejamento de alimentação e acompanhamento nutricional.
- [x] Planejamento de cuidados pessoais.
- [x] Planejamento de integração com GPS.
- [x] Planejamento de integração com smartwatches e dispositivos vestíveis.

Os itens desta seção representam requisitos definidos para o projeto, não funcionalidades já implementadas.

## 7. Funcionalidades técnicas pendentes

- [ ] Entidades e regras de domínio.
- [ ] Casos de uso da Application.
- [ ] Contratos de persistência.
- [ ] Projeto de infraestrutura.
- [ ] Integração com PostgreSQL.
- [ ] Migrações do banco de dados.
- [ ] Endpoints funcionais da API.
- [ ] Autenticação e autorização.
- [ ] Estratégia de isolamento dos dados dos usuários.
- [ ] Testes automatizados.
- [ ] Frontend compartilhado.
- [ ] Aplicativo Android.
- [ ] Aplicativo iOS.
- [ ] Aplicação Web.
- [ ] Integrações GPS e dispositivos vestíveis.

## 8. Git e GitHub

- [x] Git inicializado.
- [x] Branch principal `main` criada.
- [x] Arquivo `.gitignore` configurado.
- [x] Primeiro commit criado: `3450c85`.
- [x] Repositório remoto `origin` configurado.
- [x] Branch `main` publicada no GitHub.
- [x] Rastreamento de `origin/main` configurado.
- [x] Documentação da publicação registrada no commit `375239b`.

Repositório:

https://github.com/Vlademir31/Treinos-App

A estrutura da API e a atualização documental desta etapa ainda precisam passar pela revisão final, commit e publicação no GitHub.

## 9. Próxima etapa de desenvolvimento

Planejar a estrutura de testes automatizados do backend e preparar sua integração à solução.

A etapa deverá estabelecer a base para validar as regras de domínio, os casos de uso e os contratos da aplicação antes da implementação das funcionalidades de negócio.

Nenhuma entidade ou regra de domínio deverá ser criada sem planejamento e validação de suas responsabilidades.