# Progresso do TreinosApp

Última atualização: 14/12/2026.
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

## 5. Testes automatizados

- [x] Diretório `tests` criado.
- [x] Projeto `TreinosApp.Domain.Tests` criado.
- [x] Projeto `TreinosApp.Application.Tests` criado.
- [x] Projeto `TreinosApp.Api.Tests` criado.
- [x] Projetos adicionados à solução.
- [x] Framework xUnit configurado.
- [x] Microsoft.AspNetCore.Mvc.Testing adicionado ao projeto de testes da API.
- [x] Fábrica de testes `TreinosAppApiFactory` criada com WebApplicationFactory.
- [x] Teste de integração do documento OpenAPI implementado.
- [x] Execução da suíte de testes da solução validada.

### Resultado da última execução

Comando:

```powershell
dotnet test "TreinosApp.slnx" --no-restore
```

Resultado:

- 1 teste executado.
- 1 aprovado.
- 0 falhas.
- Compilação concluída com sucesso.

O teste implementado verifica o documento OpenAPI da API por meio de uma execução HTTP de integração.

Os projetos Domain.Tests e Application.Tests estão estruturados, mas ainda não possuem testes implementados. A cobertura das regras de domínio e dos casos de uso será construída conforme essas funcionalidades forem desenvolvidas.

A cobertura de persistência e segurança também deverá evoluir junto com a implementação dessas funcionalidades.

## 6. Documentação

- [x] `README.md` criado e atualizado.
- [x] `docs/ARQUITETURA.md` criado e atualizado.
- [x] `docs/DECISOES.md` criado.
- [x] `docs/PROGRESSO.md` criado e atualizado.

A documentação deverá diferenciar funcionalidades implementadas, estruturas existentes e requisitos planejados.

A documentação da etapa de testes foi revisada, validada e publicada no GitHub.

## 7. Escopo funcional planejado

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

## 8. Funcionalidades técnicas pendentes

- [ ] Entidades e regras de domínio.
- [ ] Casos de uso da Application.
- [ ] Contratos de persistência.
- [ ] Projeto de infraestrutura.
- [ ] Integração com PostgreSQL.
- [ ] Migrações do banco de dados.
- [ ] Endpoints funcionais da API.
- [ ] Autenticação e autorização.
- [ ] Estratégia de isolamento dos dados dos usuários.
- [ ] Testes efetivos das regras de domínio.
- [ ] Testes dos casos de uso da Application.
- [ ] Testes de persistência e integração com PostgreSQL.
- [ ] Testes de segurança e autorização.
- [ ] Frontend compartilhado.
- [ ] Aplicativo Android.
- [ ] Aplicativo iOS.
- [ ] Aplicação Web.
- [ ] Integrações GPS e dispositivos vestíveis.

## 9. Git e GitHub

- [x] Git inicializado.
- [x] Branch principal `main` criada.
- [x] Arquivo `.gitignore` configurado.
- [x] Primeiro commit criado: `3450c85`.
- [x] Repositório remoto `origin` configurado.
- [x] Branch `main` publicada no GitHub.
- [x] Rastreamento de `origin/main` configurado.
- [x] Documentação da publicação inicial registrada no commit `375239b`.
- [x] Estrutura inicial da camada Application publicada.
- [x] Estrutura inicial da API publicada.

Repositório:

https://github.com/Vlademir31/Treinos-App

A estrutura de testes automatizados foi revisada, validada e publicada no GitHub.

## 10. Situação da documentação e publicação

- [x] Estrutura inicial do backend publicada no GitHub.
- [x] Estrutura de testes automatizados publicada no GitHub.
- [x] Decisões funcionais DEC-001 a DEC-022 documentadas.
- [x] Diretrizes arquiteturais atualizadas.
- [x] Progresso da consolidação funcional registrado.

## 11. Consolidação funcional e arquitetural

- [x] Organização funcional do domínio em onze áreas conceituais.
- [x] Definição da plataforma para academias, profissionais independentes e usuários individuais.
- [x] Definição de contas individuais e vínculos por contexto.
- [x] Definição de isolamento de dados e permissões por vínculo.
- [x] Inclusão da área profissional para instrutores PJ independentes.
- [x] Planejamento de gestão de alunos, treinos e atendimentos por instrutores.
- [x] Inclusão de agendamentos para academias e profissionais independentes.
- [x] Definição de acompanhamento por instrutores e nutricionistas.
- [x] Definição de avaliações e feedbacks por sessão e exercício.
- [x] Planejamento de adaptações individuais dos exercícios.
- [x] Inclusão de acessibilidade como requisito transversal.
- [x] Planejamento de demonstrações animadas em loop e variações acessíveis.
- [x] Definição de parâmetros flexíveis de execução e temporizadores.
- [x] Definição de requisitos de proteção de dados pessoais e de saúde.
- [x] Decisões DEC-008 a DEC-022 registradas em `docs/DECISOES.md`.
- [x] Diretrizes arquiteturais correspondentes registradas em `docs/ARQUITETURA.md`.

As decisões e diretrizes acima representam escopo aprovado e planejamento. Não significam que as funcionalidades estejam implementadas.

## 12. Consolidação do modelo comercial

- [x] Definição do modelo comercial Freemium.
- [x] Definição das famílias iniciais Individual Free, Individual Plus, Professional e Academy.
- [x] Separação conceitual entre conta, papel, vínculo, permissão, plano e assinatura.
- [x] Definição de direitos de acesso provenientes de diferentes contextos.
- [x] Diretriz para evitar cobrança duplicada por recursos já disponibilizados por vínculos ou organizações.
- [x] Definição da preservação da conta e do histórico pessoal após encerramento de assinatura ou vínculo.
- [x] Definição de segurança, privacidade e acessibilidade como requisitos transversais.
- [x] Registro da decisão DEC-023 em `docs/DECISOES.md`.
- [x] Registro das diretrizes comerciais em `docs/ARQUITETURA.md`.

Preços, limites, períodos de teste, descontos, distribuição definitiva de funcionalidades, regras detalhadas de inadimplência e provedor de pagamentos permanecem pendentes.

Esta etapa documenta decisões e diretrizes. Nenhum sistema de cobrança, assinatura ou controle comercial foi implementado.

## 13. Consolidação do compartilhamento integrado

- [x] Definição do compartilhamento voluntário de conteúdos em redes sociais e serviços externos.
- [x] Inclusão de pontos de compartilhamento em diferentes áreas funcionais.
- [x] Definição de um mecanismo centralizado e extensível de compartilhamento.
- [x] Diretriz de utilização dos mecanismos oficiais disponíveis em cada plataforma.
- [x] Definição de que o usuário revisa e confirma o conteúdo antes do compartilhamento.
- [x] Definição de que credenciais, publicações externas e histórico social não serão armazenados.
- [x] Definição dos limites de integração impostos pelos serviços externos.
- [x] Registro da decisão DEC-024 em `docs/DECISOES.md`.
- [x] Registro das diretrizes correspondentes em `docs/ARQUITETURA.md`.

Esta etapa documenta decisões e planejamento. As integrações e os mecanismos de compartilhamento ainda não foram implementados.

## 14. Próxima etapa — modelagem conceitual do domínio

Detalhar o modelo funcional do domínio antes de criar entidades, tabelas ou migrações.

A etapa deverá identificar, progressivamente:

- Responsabilidades das onze áreas funcionais.
- Conceitos fundamentais e seus relacionamentos.
- Identidade individual, organizações, profissionais e vínculos.
- Papéis, permissões e limites de acesso.
- Regras de negócio e invariantes.
- Ciclos de vida dos treinos, execuções, avaliações e agendamentos.
- Preservação dos históricos e origem dos registros.
- Requisitos de acessibilidade, privacidade e segurança.
- Relação entre planos comerciais, assinaturas e direitos de acesso.

A modelagem deverá aproveitar as decisões já consolidadas, sem reabri-las desnecessariamente. Alterações somente serão propostas quando necessárias para cobrir o escopo aprovado ou resolver uma lacuna identificada.

Nenhuma entidade, migração ou funcionalidade será considerada implementada nesta etapa.
