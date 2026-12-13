# TreinosApp

Aplicativo multiplataforma para organização e acompanhamento de treinos, evolução física, alimentação e cuidados pessoais.

## Plataformas

- Web
- Android
- iOS

## Tecnologias definidas

- Frontend: TypeScript, React Native e Expo.
- Backend: C# e ASP.NET Core.
- Banco de dados: PostgreSQL 18.
- IDE: Visual Studio Code.
- Framework backend: .NET 10.

## Estrutura

- `src/backend`: componentes do servidor.
- `src/frontend`: aplicação compartilhada entre Web e Mobile.
- `tests`: testes automatizados.
- `docs`: documentação técnica e decisões.
- `infra`: recursos de infraestrutura.

## Estado atual

A solução .NET contém dois projetos:

- `TreinosApp.Domain`: camada de domínio criada e compilada.
- `TreinosApp.Application`: camada de aplicação criada, referenciada ao Domain e compilada.

A estrutura inicial da camada Application foi criada, mas ainda não contém casos de uso ou contratos implementados.

Consulte `docs/PROGRESSO.md` para acompanhar o desenvolvimento.

## Banco de dados de desenvolvimento

- Servidor: 127.0.0.1
- Porta: 5433
- Banco: app_treinos
- Usuário: app_treinos

As credenciais devem permanecer fora do código-fonte e dos arquivos versionados.

## Repositório

Código-fonte e histórico:
https://github.com/Vlademir31/Treinos-App
