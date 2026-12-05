# EzTrip — API

Backend do **EzTrip**, uma aplicação web para organizar viagens em grupo: convites, permissões, eventos, despesas divididas, lista de bagagem e notificações em tempo real.

Trabalho de conclusão de curso de Análise e Desenvolvimento de Sistemas (FATEC Ipiranga, 2026), desenvolvido em trio. Este repositório é o serviço; o frontend está em [EzTripLabs/eztrip-frontend](https://github.com/EzTripLabs/eztrip-frontend) e a documentação do TCC em [EzTripLabs/documentation](https://github.com/EzTripLabs/documentation).

`.NET 10` · `ASP.NET Core` · `PostgreSQL` · `Dapper` · `FluentMigrator` · `Valkey` · `SignalR` · `MinIO / S3` · `Hangfire` · `OpenTelemetry` · `Docker`

## O que o sistema faz

- **Viagens** com nome, destino e período, e um administrador por viagem.
- **Entrada por convite**: link temporário, convite por e-mail ou pedido de acesso aprovado pelo administrador.
- **Permissões por módulo** para participantes que não são administradores — cada área da viagem tem sua própria regra.
- **Eventos** da viagem, com geração automática a partir de um intervalo de datas.
- **Despesas** com divisão entre participantes e orçamento individual.
- **Lista de bagagem** colaborativa, editada por patch operations.
- **Notificações em tempo real** por SignalR.
- **Conta**: cadastro, confirmação de e-mail, recuperação de senha, login com Google, refresh token e troca de idioma.
- **Avatar** com upload por URL pré-assinada no S3.

## Arquitetura

Monolito modular: um processo, um módulo de domínio (`Trips`) e dois kernels compartilhados. A separação é por camada dentro do módulo, não por serviço.

Cada caso de uso é um `Command` ou uma `Query` com handler próprio, despachado pelo MediatR. O pipeline do MediatR concentra validação, transação e log, então os handlers cuidam só da regra.

```
src/
  EzTrip.Api/              controllers, DTOs, hub SignalR, middlewares, health checks
  Modules/Trips/
    Trips.Domain/          agregados, entidades, eventos, value objects, serviços de domínio
    Trips.Application/     commands, queries, handlers, behaviors, handlers de eventos
    Trips.Infrastructure/  repositórios Dapper, migrations, cache, e-mail, storage, Hangfire
  Shared.Kernel/           primitivas e contratos comuns
  Shared.Kernel.Email/     composição e envio de e-mail
  Shared.Observability/    OpenTelemetry e Serilog
tests/
  Tests.Unit/              regras de domínio e handlers
  Tests.Integration/       fluxo com dependências reais
```

```mermaid
flowchart LR
  C[Controller] --> M[MediatR]
  M --> H[Handler]
  H --> R[Repositório Dapper]
  R --> P[(PostgreSQL)]
  H --> E[Evento de domínio]
  E --> S[SignalR]
  E --> J[Hangfire]
  E --> M2[E-mail]
```

## Decisões

**Monolito modular, não microsserviço.** O domínio é um só e o time era de três pessoas. Separar em serviços custaria transação distribuída e observabilidade de rede para resolver um problema que ainda não existia. O desenho por módulo deixa a extração aberta para quando ela fizer sentido.

**Dapper com SQL explícito, não EF Core.** As consultas mais pesadas são relatórios de despesa por participante e por evento; escrever o SQL deixou o plano visível. O custo é mapeamento manual — resolvido com type handlers próprios, incluindo um para `DateTime` sempre em UTC.

**FluentMigrator para migrations.** Schema versionado em código, versionado junto com o código que depende dele.

**SignalR com backplane no Valkey.** As notificações precisam chegar a quem está em outra instância da API. O hub tem um contrato tipado por mensagem, então o frontend não depende de string solta.

**Hangfire com storage em PostgreSQL.** Envio de e-mail é job, não chamada no meio da requisição: retry com backoff exponencial, limite de tentativas e dead letter.

**Autorização por permissão de participante.** Um `PolicyProvider` próprio transforma cada permissão de viagem em política, aplicada por atributo no endpoint. A regra "quem pode editar despesa desta viagem" fica declarada onde a rota é declarada.

**Argon2 para senha.** Memória-cara por design; é a recomendação atual e não custa nada além de uma dependência.

**Health check por dependência.** PostgreSQL, Valkey e S3 têm check separado — quando algo cai, o `/health` diz o quê.

**OpenTelemetry e Serilog desde o início.** Traces, métricas e logs correlacionados, com o Aspire Dashboard como visualizador local.

## Como rodar

Pré-requisitos: Docker e .NET 10 SDK (para rodar fora do container).

```bash
docker compose up --build
```

Ou, com o Makefile:

```bash
make start     # sobe a infraestrutura e roda a API
make test      # build + testes
make infra-up  # só a infraestrutura
```

| Serviço | Endereço |
| --- | --- |
| API | http://localhost:5000/api |
| Documentação (Scalar) | http://localhost:5000/scalar |
| Aspire Dashboard | http://localhost:18888 |
| Mailpit (e-mails de teste) | http://localhost:8025 |
| MinIO Console | http://localhost:9001 |

O `docker-compose.yml` já traz os valores de desenvolvimento: PostgreSQL 18, Valkey, MinIO, Mailpit e Aspire. Login com Google exige `GoogleOAuth__ClientId` e `GoogleOAuth__ClientSecret`; sem eles o fluxo fica desabilitado e o resto funciona.

## Testes

```bash
dotnet test
```

`Tests.Unit` cobre regra de domínio e handlers; `Tests.Integration` sobe o fluxo com as dependências reais.

## Deploy

| Workflow | O que faz |
| --- | --- |
| `validations.yml` | Restore, build e testes em pull request |
| `build-and-push-to-ecr.yml` | Imagem no Amazon ECR e deploy no Elastic Beanstalk |
| `api-publish.yml` | Imagem publicada no GHCR |

## Limites conhecidos

- Um único módulo de domínio. O desenho permite extrair outros, mas só o `Trips` existe.
- Eventos de domínio são tratados em processo. Não há outbox transacional — se a publicação falhar depois do commit, a notificação se perde.
- Sem testes de carga; os limites de concorrência não foram medidos.

## Licença

Ver [LICENSE](LICENSE).
