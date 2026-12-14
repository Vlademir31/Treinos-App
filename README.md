# TreinosApp

Aplicativo multiplataforma para organização e acompanhamento de treinos, evolução física, alimentação e cuidados pessoais.

## 1. Plataformas

- Web
- Android
- iOS

As três plataformas utilizarão uma base compartilhada de frontend com TypeScript, React Native e Expo.

## 2. Tecnologias

- Frontend: TypeScript, React Native e Expo.
- Backend: C# e ASP.NET Core.
- Framework backend: .NET 10.
- Banco de dados: PostgreSQL 18.
- IDE: Visual Studio Code.

## 3. Escopo funcional

O aplicativo será desenvolvido para acompanhar diferentes modalidades de atividade física, incluindo:

- Musculação e treinamento com pesos.
- Treinamento funcional.
- Exercícios com peso corporal e calistenia.
- Faixas elásticas, kettlebells, barras, máquinas e outros equipamentos.
- Mobilidade, Pilates e condicionamento.
- Caminhada, corrida, ciclismo, trilhas e atividades externas.

O planejamento funcional contempla:

- Cadastro individual e acesso privado.
- Treinos organizados por dias e programas.
- Biblioteca de exercícios com orientações de execução e postura.
- Demonstrações animadas sequenciais dos movimentos.
- Registro de séries, repetições, cargas, tempo, distância e demais parâmetros aplicáveis.
- Histórico e evolução individual.
- Alimentação e acompanhamento nutricional.
- Cuidados pessoais.
- Área profissional para nutricionista.
- Administração e controle de acesso.

### GPS e atividades externas

Está previsto o acompanhamento de atividades externas com:

- Registro de percurso.
- Distância e duração.
- Ritmo e velocidade.
- Elevação e parciais.
- Histórico de atividades.
- Sincronização posterior quando houver funcionamento offline.

### Smartwatches e dispositivos vestíveis

Está prevista uma arquitetura de integração com dispositivos e plataformas compatíveis, como:

- Apple HealthKit.
- Android Health Connect.
- Garmin.
- Fitbit.
- Samsung.
- Huawei e Xiaomi, conforme disponibilidade das integrações.

As integrações deverão respeitar permissões, consentimento, origem dos dados e prevenção de registros duplicados.

Esses recursos fazem parte do escopo planejado e ainda não estão implementados.

## 4. Estrutura do projeto

- `src/backend`: projetos do servidor.
- `src/frontend`: base compartilhada para Web, Android e iOS.
- `tests`: testes automatizados.
- `docs`: documentação técnica e decisões.
- `infra`: recursos de infraestrutura.

## 5. Backend

A solução .NET contém três projetos:

- `TreinosApp.Domain`: camada de domínio.
- `TreinosApp.Application`: camada de aplicação, referenciada ao domínio.
- `TreinosApp.Api`: interface HTTP da aplicação, referenciada à camada Application.

A API já foi criada, integrada à solução e executada localmente.

O documento OpenAPI foi validado com resposta HTTP 200.

Ainda não foram implementados endpoints funcionais, casos de uso ou regras de negócio.

Consulte `docs/ARQUITETURA.md` para conhecer as responsabilidades e dependências das camadas.

Consulte `docs/PROGRESSO.md` para acompanhar as etapas concluídas e pendentes.


### 5.1 Testes automatizados

A solução possui três projetos destinados aos testes automatizados:

- `TreinosApp.Domain.Tests`: reservado aos testes da camada de domínio.
- `TreinosApp.Application.Tests`: reservado aos testes da camada de aplicação.
- `TreinosApp.Api.Tests`: testes de integração da API.

Tecnologias utilizadas:

- xUnit.
- Microsoft.AspNetCore.Mvc.Testing.
- WebApplicationFactory para testes HTTP de integração.

Atualmente, existe um teste de integração implementado na API, que verifica a disponibilização e a estrutura do documento OpenAPI em ambiente de desenvolvimento.

Os projetos Domain.Tests e Application.Tests estão estruturados, mas ainda não possuem testes implementados.

Para executar todos os testes:

```powershell
dotnet test "TreinosApp.slnx" --no-restore
```

Última validação: 1 teste executado, 1 aprovado e nenhuma falha.

## 6. Banco de dados de desenvolvimento

- Servidor: `127.0.0.1`.
- Porta: `5433`.
- Banco: `app_treinos`.
- Usuário: `app_treinos`.
- SGBD: PostgreSQL 18.

As credenciais devem permanecer fora do código-fonte e dos arquivos versionados. A aplicação deverá utilizar exclusivamente o usuário próprio, sem utilizar a conta administrativa do PostgreSQL.

## 7. Repositório

Código-fonte e histórico:

https://github.com/Vlademir31/Treinos-App