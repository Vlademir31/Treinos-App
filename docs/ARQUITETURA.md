# Arquitetura do Upgrade Fit

## 1. Visão geral

O Upgrade Fit será uma aplicação multiplataforma para Web, Android e iOS, organizada em frontend, backend e banco de dados.

A arquitetura deverá manter responsabilidades separadas, dependências controladas, segurança, integridade dos dados e possibilidade de evolução independente dos componentes.

O projeto é independente de outros sistemas e não deverá compartilhar entidades, regras de negócio ou dependências específicas com outras aplicações.

## 2. Frontend

Tecnologias definidas:

- TypeScript.
- React Native.
- Expo.

Diretório: `src/frontend`.

Uma única base de código atenderá:

- Web.
- Android.
- iOS.

A interface deverá adaptar navegação e apresentação às características de cada plataforma, mantendo o compartilhamento das funcionalidades sempre que tecnicamente adequado.

A implementação ainda não foi iniciada.

## 3. Backend

Tecnologias definidas:

- C#.
- ASP.NET Core.
- .NET 10.

Diretório: `src/backend`.

A solução está organizada em três projetos:

- `TreinosApp.Domain`.
- `TreinosApp.Application`.
- `TreinosApp.Api`.

### 3.1 Domínio

Projeto: `TreinosApp.Domain`.

Responsabilidades previstas:

- Representar entidades e conceitos do negócio.
- Concentrar regras e invariantes de domínio.
- Proteger a integridade dos dados.
- Manter independência de infraestrutura, banco de dados e interfaces externas.

O projeto foi criado e compilado com sucesso.

Ainda não existem entidades ou regras de negócio implementadas.

### 3.2 Aplicação

Projeto: `TreinosApp.Application`.

Referência configurada:

- `TreinosApp.Application` → `TreinosApp.Domain`.

Responsabilidades previstas:

- Organizar os casos de uso.
- Orquestrar operações da aplicação.
- Definir contratos e abstrações necessários.
- Coordenar o acesso a recursos externos por meio de abstrações.
- Aplicar as validações pertinentes aos fluxos de aplicação.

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

Os diretórios ainda não possuem contratos, serviços ou casos de uso implementados.

O projeto foi compilado com sucesso junto à solução.

### 3.3 API

Projeto: `TreinosApp.Api`.

Tecnologia: ASP.NET Core Web API com .NET 10.

Referência configurada:

- `TreinosApp.Api` → `TreinosApp.Application`.

Responsabilidades previstas:

- Expor os recursos da aplicação por meio de endpoints HTTP.
- Receber e validar requisições.
- Encaminhar operações para a camada Application.
- Padronizar respostas e tratamento de erros.
- Disponibilizar documentação dos contratos HTTP.
- Aplicar mecanismos de autenticação, autorização e segurança quando implementados.

Configuração inicial realizada:

- Projeto criado e adicionado à solução.
- Referência à camada Application configurada.
- Exemplo padrão de previsão do tempo removido.
- Documento OpenAPI habilitado em ambiente de desenvolvimento.
- Redirecionamento HTTP para HTTPS configurado.

Validações realizadas:

- Compilação da solução concluída com sucesso.
- API executada localmente em `http://localhost:5274`.
- Documento OpenAPI acessível em `/openapi/v1.json`.
- Resposta HTTP 200.
- Documento retornado no formato OpenAPI 3.1.1.

Ainda não existem endpoints funcionais de negócio.

## 4. Direção das dependências

A direção inicial das dependências é:

```text
TreinosApp.Api
      |
      v
TreinosApp.Application
      |
      v
TreinosApp.Domain
```

A camada Domain não deverá depender de Application, API, Infrastructure ou de tecnologias específicas de persistência.

A camada Application poderá depender do Domain e definir abstrações para recursos externos.

A implementação de infraestrutura deverá atender aos contratos definidos pelas camadas internas, sem inverter a direção das dependências.

## 5. Persistência

Banco de dados definido: PostgreSQL 18.

Ambiente de desenvolvimento:

- Servidor: `127.0.0.1`.
- Porta: `5433`.
- Banco: `app_treinos`.
- Usuário exclusivo: `app_treinos`.

O banco e o usuário foram criados e o acesso foi validado.

Ainda não foram implementados:

- Projeto de infraestrutura de persistência.
- Configuração de conexão da aplicação.
- Mapeamentos de entidades.
- Migrações.
- Repositórios.
- Estratégias de transação e concorrência.

A aplicação deverá utilizar o usuário exclusivo, nunca a conta administrativa do PostgreSQL.

Credenciais não deverão ser armazenadas no código-fonte ou em arquivos versionados.


## 6. Testes automatizados

Diretório: `tests`.

A solução possui três projetos de testes automatizados, organizados de acordo com as camadas do backend:

```text
tests/
├── TreinosApp.Domain.Tests/
├── TreinosApp.Application.Tests/
└── TreinosApp.Api.Tests/
```

### 6.1 Framework e dependências

Framework de testes:

- xUnit.

Testes de integração da API:

- Microsoft.AspNetCore.Mvc.Testing.
- WebApplicationFactory.

### 6.2 Referências dos projetos

- `TreinosApp.Domain.Tests` → `TreinosApp.Domain`.
- `TreinosApp.Application.Tests` → `TreinosApp.Application`.
- `TreinosApp.Api.Tests` → `TreinosApp.Api`.

As referências respeitam a separação das camadas de produção.

### 6.3 Testes implementados

O projeto `TreinosApp.Api.Tests` possui um teste de integração que verifica:

- Resposta HTTP 200 para `/openapi/v1.json`.
- Tipo de conteúdo JSON.
- Versão OpenAPI 3.1.1.
- Título esperado do documento.
- Existência da seção `paths`.

A fábrica `TreinosAppApiFactory` configura o ambiente de testes como `Development`.

Os projetos `TreinosApp.Domain.Tests` e `TreinosApp.Application.Tests` estão estruturados e referenciam corretamente suas respectivas camadas, mas ainda não possuem testes implementados.

### 6.4 Execução e validação

Comando para executar a suíte completa:

```powershell
dotnet test "TreinosApp.slnx" --no-restore
```

Última validação:

- 1 teste executado.
- 1 aprovado.
- 0 falhas.
- Compilação da solução concluída com sucesso.

### 6.5 Testes futuros

Conforme a implementação evoluir, a cobertura deverá contemplar:

- Regras e invariantes do domínio.
- Casos de uso e validações da aplicação.
- Contratos e comportamentos HTTP.
- Persistência e integração com PostgreSQL.
- Segurança e autorização.
- Integridade, transações e concorrência.

Os testes de persistência serão estruturados quando a camada de infraestrutura e o acesso ao banco forem implementados.


## 7. Infraestrutura

Diretório reservado: `infra`.

A infraestrutura deverá evoluir conforme as necessidades reais de execução, configuração, implantação, monitoramento, backup e recuperação.

Nenhuma implementação de infraestrutura de produção foi realizada.

## 8. Integrações planejadas

### 8.1 GPS e atividades externas

O aplicativo deverá permitir registrar atividades externas, como caminhada, corrida, ciclismo e trilhas.

A arquitetura deverá considerar:

- Captura de localização em segundo plano, quando autorizada.
- Permissões específicas de Android e iOS.
- Consumo de bateria.
- Continuidade do registro com a tela bloqueada.
- Armazenamento offline.
- Sincronização posterior.
- Visualização dos percursos na Web.
- Proteção e privacidade dos dados de localização.

### 8.2 Smartwatches e dispositivos vestíveis

A arquitetura deverá prever uma camada de integração independente de fabricante.

Plataformas e serviços considerados:

- Apple HealthKit.
- Android Health Connect.
- Garmin.
- Fitbit.
- Samsung.
- Huawei e Xiaomi, conforme APIs e compatibilidade disponíveis.

A integração deverá contemplar:

- Consentimento e permissões por usuário.
- Identificação da origem dos dados.
- Registro de datas e horários das medições.
- Prevenção de duplicidades.
- Distinção entre medições e estimativas.
- Sincronização e revogação de acesso.

A ausência de dispositivo vestível não poderá impedir a utilização normal do aplicativo.

Essas integrações estão planejadas e ainda não foram implementadas.

## 9. Segurança e integridade

A evolução da arquitetura deverá contemplar:

- Acesso individual e controle de permissões.
- Isolamento dos dados de cada usuário.
- Proteção de informações pessoais.
- Rastreabilidade de operações relevantes.
- Histórico de alterações.
- Validações no backend.
- Proteção contra acesso indevido.
- Estratégias de backup e recuperação.

Os mecanismos específicos serão definidos e implementados nas etapas correspondentes, sem considerar funcionalidades planejadas como já concluídas.

## 10. Estado atual

Projetos existentes:

- `TreinosApp.Domain`.
- `TreinosApp.Application`.
- `TreinosApp.Api`.

Dependências configuradas:

- Application → Domain.
- API → Application.

A solução foi compilada com sucesso e a execução inicial da API foi validada por meio do documento OpenAPI.

A existência dos projetos e das estruturas iniciais não significa que as funcionalidades de negócio, persistência, autenticação, testes ou integrações estejam implementadas.

## 11. Modelo de plataforma e contextos de atuação

O TreinosApp atenderá três contextos de utilização:

- Organizações, como academias.
- Profissionais independentes, incluindo instrutores PJ e nutricionistas.
- Pessoas que utilizam a plataforma individualmente.

A solução deverá manter uma única plataforma e uma única identidade de pessoa, permitindo diferentes vínculos e papéis conforme o contexto de atuação.

A arquitetura deverá separar:

- Identidade e autenticação da pessoa.
- Organizações e seus ambientes administrativos.
- Vínculos entre pessoas, profissionais e organizações.
- Papéis e permissões concedidos em cada contexto.
- Dados pessoais e históricos individuais.
- Dados operacionais próprios de cada organização ou profissional.

Uma pessoa poderá possuir vários vínculos sem precisar de contas duplicadas.

O isolamento deverá impedir que uma organização ou profissional acesse dados de outros contextos sem autorização válida.

A estratégia técnica de isolamento e autorização será detalhada antes de sua implementação.

## 12. Organização funcional do domínio

O domínio será organizado conceitualmente nas seguintes áreas funcionais:

1. Participantes.
2. Treinamento.
3. Execução de treinos.
4. Atividades externas.
5. Biblioteca de exercícios.
6. Alimentação.
7. Acompanhamento profissional.
8. Cuidados pessoais.
9. Evolução física.
10. Dispositivos e integrações.
11. Administração e acesso.

Essas áreas representam responsabilidades funcionais dentro de um único domínio da aplicação.

Não implicam criação antecipada de microsserviços ou divisão física da solução.

As entidades, os relacionamentos, as regras e os limites de responsabilidade deverão ser detalhados antes da implementação.

## 13. Organizações e profissionais independentes

A arquitetura deverá permitir que academias e profissionais independentes administrem seus próprios contextos de atuação.

O instrutor PJ independente deverá possuir recursos para:

- Administrar seus alunos vinculados.
- Elaborar e atribuir planos de treino.
- Acompanhar execuções e avaliações.
- Registrar feedbacks.
- Organizar disponibilidade e agendamentos.
- Consultar o histórico dos atendimentos.

O instrutor vinculado a uma academia utilizará os mesmos conceitos funcionais, respeitando as permissões de sua organização.

A estrutura deverá evitar duplicação de funcionalidades entre profissionais independentes e profissionais vinculados a academias.

## 14. Agendamentos e acompanhamento

A arquitetura deverá prever uma capacidade de agendamento compartilhada entre academias e profissionais independentes.

Os agendamentos poderão representar avaliações, aulas, sessões de acompanhamento e reavaliações.

Deverão ser considerados:

- Responsável pelo atendimento.
- Participante atendido.
- Contexto organizacional ou profissional.
- Data, horário e duração.
- Disponibilidade.
- Situação do agendamento.
- Confirmações, cancelamentos e reagendamentos.
- Histórico das alterações.

As regras de disponibilidade e conflito de horários deverão ser validadas no backend.

O acompanhamento deverá manter separados o planejamento do treino, sua execução pelo aluno e a avaliação profissional.

Registros históricos de execução e avaliação deverão ser preservados.

## 15. Acessibilidade e adaptações individuais

A acessibilidade será requisito transversal do frontend, backend e domínio, não um módulo isolado.

A arquitetura deverá permitir preferências individuais de acessibilidade, incluindo:

- Apresentação visual, contraste e tamanho de texto.
- Compatibilidade com leitores de tela.
- Instruções escritas e recursos de leitura assistida.
- Controle de sons, vibrações e estímulos visuais.
- Navegação simplificada e áreas de interação adequadas.
- Sequências previsíveis e instruções objetivas.
- Configurações de pausas e apresentação de informações.

O planejamento de exercícios deverá permitir adaptações individualizadas de posição, amplitude, apoio, equipamento, intensidade, duração, pausas e instruções.

As adaptações deverão ser registradas sem eliminar o planejamento original ou o histórico de execução.

A interface deverá permitir que cada pessoa utilize os recursos de que necessita, sem criar aplicativos separados por condição ou deficiência.

## 16. Biblioteca de exercícios e demonstrações animadas

A biblioteca deverá organizar exercícios, orientações, equipamentos, parâmetros de execução e demonstrações.

As demonstrações poderão utilizar animações em loop, leves e adequadas a dispositivos móveis.

A arquitetura deverá permitir associar diferentes demonstrações a um exercício, conforme a execução e as adaptações prescritas.

Deverão ser considerados:

- Movimento completo e postura.
- Posicionamento inicial e final.
- Amplitude e controle do movimento.
- Respiração e orientações relevantes.
- Variações adaptadas.
- Reprodução, pausa e velocidade.
- Descrições textuais acessíveis.

A tecnologia e o formato de armazenamento e distribuição das animações serão definidos em etapa própria, considerando desempenho, acessibilidade e manutenção da biblioteca.

## 17. Privacidade, autorização e rastreabilidade

A arquitetura deverá proteger os dados pessoais e sensíveis, incluindo informações de saúde, deficiência e necessidades de acessibilidade.

O acesso deverá considerar:

- Identidade autenticada.
- Contexto de atuação.
- Vínculo vigente.
- Permissão específica.
- Finalidade do acesso.
- Autorização do participante, quando aplicável.

Deverão existir mecanismos de rastreabilidade para operações relevantes, preservando a origem dos registros e os históricos necessários.

A implementação deverá observar a LGPD e os princípios de minimização de dados, controle de acesso e proteção desde a concepção.

## 18. Evolução da implementação

As definições desta documentação representam requisitos e diretrizes arquiteturais aprovados.

Sua existência não significa que as funcionalidades estejam implementadas.

Antes de iniciar a implementação do domínio, deverão ser detalhados:

- Responsabilidades e limites das áreas funcionais.
- Conceitos e entidades do negócio.
- Relacionamentos e regras de integridade.
- Vínculos entre pessoas, organizações e profissionais.
- Regras de autorização e isolamento.
- Ciclos de vida dos agendamentos e acompanhamentos.
- Regras de preservação dos históricos.

A implementação deverá ocorrer progressivamente, com testes e documentação atualizada em cada etapa.

## 19. Modelo comercial, assinaturas e direitos de acesso

A plataforma adotará um modelo Freemium, com quatro famílias iniciais de planos: Individual Free, Individual Plus, Professional e Academy.

As modalidades comerciais deverão atender aos diferentes contextos de utilização sem comprometer a identidade individual, a separação dos dados ou as regras de autorização.

### 19.1. Separação dos conceitos

A arquitetura deverá tratar separadamente:

- Conta e identidade da pessoa.
- Papéis e responsabilidades exercidos.
- Vínculos com profissionais e organizações.
- Permissões concedidas em cada contexto.
- Plano comercial contratado.
- Assinatura e respectivo ciclo de vida.
- Direitos de acesso efetivamente disponíveis.

Um plano comercial não deverá conceder automaticamente permissões profissionais ou administrativas. Da mesma forma, um papel ou vínculo não deverá representar, por si só, uma assinatura paga.

### 19.2. Composição dos direitos de acesso

A autorização efetiva deverá considerar os direitos disponibilizados por diferentes origens, como:

- Plano individual da pessoa.
- Assinatura de um profissional.
- Plano ou contratação da organização.
- Vínculo vigente e permissões específicas.
- Regras de segurança e restrições aplicáveis.

A composição desses direitos deverá evitar cobranças duplicadas por recursos já disponibilizados em outro contexto autorizado.

A resolução de permissões deverá preservar o isolamento entre pessoas, profissionais e organizações.

### 19.3. Configuração comercial

Planos, funcionalidades, limites e condições comerciais deverão ser configuráveis e possuir regras centralizadas.

A arquitetura deverá permitir alterações comerciais futuras sem exigir modificações dispersas nas regras funcionais do domínio.

A distribuição definitiva de funcionalidades e limites entre os planos será especificada após análise de custos, viabilidade e sustentabilidade operacional.

### 19.4. Ciclo de vida das assinaturas

A solução deverá prever os processos de contratação, pagamento, renovação, cancelamento e inadimplência.

As regras de validade, tentativas de cobrança, períodos de tolerância, suspensão, reativação e encerramento deverão ser definidas antes da implementação.

O provedor de pagamentos e os mecanismos de integração serão escolhidos em etapa própria.

### 19.5. Continuidade dos dados e proteção do usuário

O cancelamento de assinatura ou encerramento de vínculo não deverá eliminar a conta pessoal nem o histórico pertencente ao usuário.

Os dados deverão continuar sujeitos às regras de privacidade, finalidade, retenção e direitos dos titulares.

Segurança, privacidade, acessibilidade e proteção de dados pessoais constituem requisitos transversais da plataforma, não benefícios comerciais exclusivos de planos pagos.

As definições desta seção representam diretrizes arquiteturais aprovadas. Não significam que planos, cobranças, assinaturas ou integrações financeiras estejam implementados.

## 20. Compartilhamento integrado com redes sociais

A plataforma deverá oferecer uma experiência integrada de compartilhamento, permitindo iniciar a distribuição voluntária de conteúdos sem exigir que o usuário procure manualmente o aplicativo ou serviço de destino.

### 20.1. Pontos de compartilhamento

O recurso poderá ser disponibilizado em diferentes áreas funcionais:

- Perfil e informações pessoais selecionadas.
- Conquistas e metas alcançadas.
- Evolução e resultados escolhidos pelo usuário.
- Histórico e conclusão de treinos.
- Frases e mensagens motivacionais.
- Fotos e vídeos selecionados pelo usuário.

A disponibilidade de cada conteúdo deverá respeitar sua finalidade, origem, autorização e natureza dos dados. Informações sensíveis ou registros de terceiros não deverão ser compartilhados automaticamente.

### 20.2. Serviço centralizado de compartilhamento

A arquitetura deverá possuir um mecanismo centralizado para preparar e encaminhar conteúdos aos destinos compatíveis.

Esse mecanismo deverá considerar:

- Tipo e formato do conteúdo.
- Destino escolhido.
- Capacidades do sistema operacional.
- Recursos oficiais disponibilizados pelo serviço externo.
- Links universais e mecanismos nativos de compartilhamento.
- Mensagens e textos personalizados.
- Confirmação explícita do usuário.

Os destinos deverão ser extensíveis, evitando dependência rígida de uma única rede social.

### 20.3. Privacidade e armazenamento

A plataforma não deverá armazenar credenciais, senhas, tokens de autenticação de redes sociais, publicações externas ou histórico de atividades sociais.

O recurso não deverá exigir conexão de contas externas para o compartilhamento básico.

Os conteúdos de origem continuarão sujeitos às regras de acesso e privacidade de suas respectivas áreas. A existência de um botão de compartilhamento não deverá ampliar permissões sobre dados pessoais, informações de saúde ou conteúdos pertencentes a terceiros.

### 20.4. Limites das integrações externas

O compartilhamento deverá utilizar interfaces oficiais e respeitar as políticas e limitações de cada destino.

Alguns serviços poderão exigir a abertura de seus próprios aplicativos ou páginas para concluir a publicação. A experiência deverá informar e respeitar esse comportamento, sem prometer publicação totalmente interna quando o destino não oferecer esse recurso.

O Upgrade Fit deverá permitir que o usuário revise o conteúdo e confirme a ação antes de encaminhá-lo.

### 20.5. Compatibilidade multiplataforma

O mecanismo deverá considerar Web, Android e iOS, utilizando os recursos apropriados de cada ambiente.

A implementação deverá preservar acessibilidade, segurança e consistência da experiência, mesmo quando determinados destinos ou formatos não forem compatíveis.

Esta seção representa uma diretriz funcional e arquitetural aprovada. Não significa que as integrações ou o compartilhamento estejam implementados.
