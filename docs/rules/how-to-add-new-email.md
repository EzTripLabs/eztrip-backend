# Como Adicionar um Novo Tipo de E-mail no EzTrip

Guia completo para desenvolvedores e agentes de IA. Cada seção contém o **o que fazer**, **onde fazer**, **como fazer** e **por que**.

---

## Índice

1. [Visão Geral do Fluxo](#1-visão-geral-do-fluxo)
2. [Checklist Rápido](#2-checklist-rápido)
3. [Passo a Passo Detalhado](#3-passo-a-passo-detalhado)
   - [3.1. Traduções (i18n)](#31-traduções-i18n)
   - [3.2. Constantes de Chaves Tipadas](#32-constantes-de-chaves-tipadas)
   - [3.3. Enum EmailType](#33-enum-emailtype)
   - [3.4. Template MJML](#34-template-mjml)
   - [3.5. Compilar MJML](#35-compilar-mjml)
   - [3.6. Factory Method](#36-factory-method)
   - [3.7. Command Handler](#37-command-handler)
   - [3.8. Testes Unitários da Factory](#38-testes-unitários-da-factory)
   - [3.9. Build e Verificação](#39-build-e-verificação)
4. [Arquitetura do Sistema de E-mail](#4-arquitetura-do-sistema-de-e-mail)
5. [Padrões e Convenções](#5-padrões-e-convenções)
6. [Exemplo Completo: E-mail de Convite de Viagem](#6-exemplo-completo-e-mail-de-convite-de-viagem)

---

## 1. Visão Geral do Fluxo

```
Command Handler (Application)
  │
  ├─ 1. Gera token de segurança (se necessário) com AccountActionTokenService
  │
  ├─ 2. Chama AuthEmailMessageFactory.CreateXxxMessageAsync(email, token, params, userName, language)
  │     │
  │     ├─ localizer.Translate("email.xxx.subject", language)        → subject traduzido
  │     ├─ localizer.TranslateWithParams("email.xxx.hello", lang, name) → saudação
  │     ├─ BuildUnsubscribeUrl(email)                                → URL com token HMAC
  │     ├─ templateRenderer.RenderAsync("TemplateName", language, {  → HTML completo
  │     │      prop1, prop2, unsubscribeUrl, year, helloText })
  │     └─ return new EmailMessage(EmailType.Xxx, email, subject) {
  │            BodyHtml, BodyPlain, Language, Metadata }
  │
  └─ 3. emailQueue.EnqueueAsync(message)                             → Hangfire worker
        │
        └─ SendEmailJob.ExecuteAsync()
              ├─ tracking.ExistsAsync() (idempotência)
              ├─ tracking.InsertAsync("Queued")
              ├─ sender.SendAsync() (MailKit → SMTP pool)
              ├─ tracking.UpdateStatusAsync("Sent" | "Failed")
              └─ On max retries: tracking.DeadLetterAsync()
```

### Onde cada camada vive

| Camada               | Projeto                                   | Responsabilidade                        |
| -------------------- | ----------------------------------------- | --------------------------------------- |
| **Models/Contracts** | `src/Shared.Kernel.Email/`                | Interfaces, modelos, configuração, i18n |
| **Domain (Factory)** | `src/Modules/Trips/Trips.Domain/`         | Fábricas de mensagens de e-mail         |
| **Infrastructure**   | `src/Modules/Trips/Trips.Infrastructure/` | MailKit, Hangfire, MJML, Tracking, DKIM |
| **Application**      | `src/Modules/Trips/Trips.Application/`    | Command handlers que orquestram o envio |
| **API**              | `src/EzTrip.Api/`                         | DI, Hangfire Dashboard, controllers     |
| **Tests**            | `tests/Tests.Unit/`                       | Testes unitários                        |

---

## 2. Checklist Rápido

- [ ] **Traduções**: Adicionar chaves em `pt-BR.json` e `en-US.json`
- [ ] **Constantes**: Adicionar `const string` em `IEmailTranslationKeys.cs`
- [ ] **Enum**: Adicionar valor em `EmailType.cs`
- [ ] **Template MJML**: Criar arquivo `.mjml` em `Templates/{Categoria}/`
- [ ] **Compilar**: Rodar `npm run build` na pasta `Templates/`
- [ ] **Factory method**: Adicionar método em `AuthEmailMessageFactory.cs`
- [ ] **Command Handler**: Chamar factory e `IEmailQueue.EnqueueAsync()`
- [ ] **Testes**: Criar testes no `AuthEmailMessageFactoryTests.cs`
- [ ] **Build + Testes**: `dotnet build` + `dotnet test`

---

## 3. Passo a Passo Detalhado

### 3.1. Traduções (i18n)

**Arquivos:** `src/Shared.Kernel.Email/Resources/pt-BR.json` e `en-US.json`

Adicione as chaves de tradução nos dois arquivos. Use o prefixo `email.{nome_do_email}.{chave}`.

**Convenção de chaves:**

| Sufixo     | Obrigatório?                | Uso                                                     |
| ---------- | --------------------------- | ------------------------------------------------------- |
| `.subject` | Sim                         | Assunto do e-mail (linha "Assunto" no cliente)          |
| `.preview` | Não, mas recomendado        | Texto de pré-visualização (mostrado ao lado do assunto) |
| `.title`   | Sim                         | Título principal visível no corpo do e-mail             |
| `.hello`   | Sim (se houver saudação)    | Template de saudação com `{0}` para o nome do usuário   |
| `.body`    | Sim                         | Texto explicativo principal                             |
| `.cta`     | Recomendado se houver botão | Texto do botão de call-to-action                        |
| `.footer`  | Condicional                 | Texto de rodapé específico do template                  |

**Exemplo:**

```json
// pt-BR.json
{
  "email.trip.subject": "[EzTrip] Convite para viagem",
  "email.trip.preview": "{0} convidou você para uma viagem no EzTrip!",
  "email.trip.title": "Você foi convidado!",
  "email.trip.hello": "Olá!",
  "email.trip.body": "{0} convidou você para participar da viagem \"{1}\". Clique no botão abaixo para aceitar.",
  "email.trip.cta": "Ver Convite",
  "email.trip.footer": "Se você não conhece {0}, ignore este e-mail."
}
```

> **Regra:** A chave `.hello` SEMPRE recebe `{0}` para o nome do usuário. A factory resolve isso com `TranslateWithParams`. Outros placeholders como `{0}`, `{1}` nos textos `.body` são resolvidos pela factory no `BodyPlain`, NÃO no template HTML.

### 3.2. Constantes de Chaves Tipadas

**Arquivo:** `src/Shared.Kernel.Email/Localization/IEmailTranslationKeys.cs`

Adicione constantes `public const string` para cada chave de tradução do novo e-mail:

```csharp
public static class EmailTranslationKeys
{
    // ... chaves existentes ...

    // ── Email de Convite de Viagem ──
    public const string TripSubject = "email.trip.subject";
    public const string TripPreview = "email.trip.preview";
    public const string TripTitle = "email.trip.title";
    public const string TripHello = "email.trip.hello";
    public const string TripBody = "email.trip.body";
    public const string TripCta = "email.trip.cta";
    public const string TripFooter = "email.trip.footer";
}
```

> **Regra:** O nome da constante é o nome do email + Sufixo em PascalCase (ex: `TripSubject`, `TripPreview`). O valor é a chave JSON completa (`email.trip.subject`).

### 3.3. Enum EmailType

**Arquivo:** `src/Shared.Kernel.Email/Models/EmailType.cs`

Adicione um novo valor ao enum:

```csharp
public enum EmailType
{
    EmailVerification,
    EmailVerificationResend,
    PasswordReset,
    TripInvitation  // <-- novo
}
```

> **Regra:** Use PascalCase. O nome deve ser auto-documentável. Esse valor fica gravado em `email.email_tracking` para rastreamento.

### 3.4. Template MJML

[Playground de MJML para ajustar o template de e-mail vendo o resultado em tempo real](https://mjml.io/try-it-live)

**Criar arquivo:** `src/Modules/Trips/Trips.Infrastructure/Email/Templates/{Categoria}/{Nome}.mjml`

Escolha uma categoria que agrupe e-mails por funcionalidade (ex: `Auth/`, `Trip/`, `Payment/`).

**Estrutra obrigatória do MJML:**

```mjml
<mjml>
  <mj-head>
    <mj-title>{{ email.trip.subject }}</mj-title>
    <mj-preview>{{ email.trip.preview }}</mj-preview>

    <mj-raw>
      <meta name="color-scheme" content="light dark"> <meta
      name="supported-color-schemes" content="light dark">
    </mj-raw>

    <mj-attributes>
      <mj-all font-family="Plus Jakarta Sans, Ubuntu, Arial, sans-serif" />
      <mj-text color="#111827" font-size="16px" line-height="1.6" />
      <mj-button
        background-color="#7033FF"
        color="#FFFFFF"
        font-size="16px"
        font-weight="600"
        border-radius="20px"
        inner-padding="10px 22px"
      />
      <mj-section padding="0" />
      <mj-column padding="0" />
    </mj-attributes>

    <mj-style inline="inline">
      /* ─── LIGHT MODE ─── */
      .email-bg {
        padding: 12px;
        background-color: #f5f7fb !important;
      }
      .card {
        background-color: #ffffff !important;
        border: 1px solid #e4e4e7 !important;
        border-radius: 20px !important;
      }
      .title div {
        color: #09090b !important;
        font-size: 22px !important;
        font-weight: 800 !important;
        letter-spacing: -1.5px !important;
      }
      .description div {
        color: #71717a !important;
        font-size: 16px !important;
        line-height: 1.7 !important;
      }
      .footer-text div {
        color: #a1a1aa !important;
        font-size: 13px !important;
      }
      .button td,
      .button a {
        background: #7033ff !important;
        color: #ffffff !important;
        border-radius: 20px !important;
      }

      /* ─── DARK MODE ─── */
      @media (prefers-color-scheme: dark) {
        .email-bg {
          background-color: #38383d !important;
        }
        .card {
          background-color: #404046 !important;
          border-color: #52525b !important;
        }
        .title div {
          color: #fafafa !important;
        }
        .description div {
          color: #d4d4d8 !important;
        }
        .footer-text div {
          color: #a1a1aa !important;
        }
        .button td,
        .button a {
          background: #8b5bfd !important;
        }
      }

      /* ─── OUTLOOK DARK MODE ─── */
      [data-ogsc] .email-bg {
        background-color: #38383d !important;
      }
      [data-ogsc] .card {
        background-color: #404046 !important;
        border-color: #52525b !important;
      }
      [data-ogsc] .title div {
        color: #fafafa !important;
      }
      [data-ogsc] .description div {
        color: #d4d4d8 !important;
      }
      [data-ogsc] .button td,
      [data-ogsc] .button a {
        background: #8b5bfd !important;
      }
    </mj-style>
  </mj-head>

  <mj-body css-class="email-bg" background-color="#F5F7FB">
    <mj-wrapper css-class="card" padding="32px 20px">
      <!-- LOGO -->
      <mj-section padding="0 0 24px 0">
        <mj-column>
          <mj-image
            width="100px"
            align="left"
            padding="0"
            alt="EzTrip"
            src="https://cdn.eztrip.com.br/email/logo-eztrip.png"
          />
        </mj-column>
      </mj-section>

      <!-- TITLE -->
      <mj-section padding="0">
        <mj-column>
          <mj-text css-class="title" padding="0 0 18px 0">
            {{ email.trip.title }}
          </mj-text>

          <!-- HELLO TEXT (resolvido pela factory, não é chave i18n) -->
          <mj-text css-class="description" padding="0 0 32px 0">
            {{ helloText }}
          </mj-text>

          <!-- BODY -->
          <mj-text css-class="description" padding="0 0 32px 0">
            {{ email.trip.body }}
          </mj-text>
        </mj-column>
      </mj-section>

      <!-- CTA BUTTON -->
      <mj-section padding="0">
        <mj-column>
          <mj-button css-class="button" href="{{invitationUrl}}" padding="0">
            {{ email.trip.cta }}
          </mj-button>
        </mj-column>
      </mj-section>

      <!-- FOOTER (dentro do card) -->
      <mj-section padding="24px 0 0 0">
        <mj-column>
          <mj-text css-class="footer-text" padding="0">
            {{ email.trip.footer }}
          </mj-text>
        </mj-column>
      </mj-section>
    </mj-wrapper>

    <!-- POST-CARD FOOTER (comum a todos os templates) -->
    <mj-section padding="16px 20px 32px 20px">
      <mj-column>
        <mj-text css-class="footer-text" align="center" padding="0 0 4px 0">
          {{ email.common.footer.contact }}
        </mj-text>
        <mj-text css-class="footer-text" align="center" padding="0 0 8px 0">
          &#169; {{ year }} {{ email.common.footer.rights }}
        </mj-text>
        <mj-text css-class="footer-link" align="center" padding="0">
          <a href="{{unsubscribeUrl}}">{{ email.common.unsubscribe }}</a>
        </mj-text>
      </mj-column>
    </mj-section>
  </mj-body>
</mjml>
```

**Regras do MJML:**

| Regra                                                                                          | Explicação                                                              |
| ---------------------------------------------------------------------------------------------- | ----------------------------------------------------------------------- |
| `mj-wrapper` dentro de `mj-body`, NUNCA dentro de `mj-column`                                  | Erro comum: `mj-wrapper cannot be used inside mj-column`                |
| Estrutura correta: `mj-body > mj-wrapper > mj-section > mj-column > conteúdo`                  | Única hierarquia válida                                                 |
| Placeholders de tradução: `{{email.trip.title}}`                                               | Regex: `\{\{email\.[\w.]+?\}\}` — resolvido pelo `FileTemplateRenderer` |
| Placeholders de modelo: `{{helloText}}`, `{{invitationUrl}}`, `{{unsubscribeUrl}}`, `{{year}}` | Substituídos por reflection no `FileTemplateRenderer.ResolveModel()`    |
| Prefixo `email.` nas chaves i18n                                                               | Obrigatório para o regex do renderer encontrar                          |
| `{{helloText}}` SEMPRE resolvido na factory                                                    | Factory usa `TranslateWithParams` + passa como propriedade do modelo    |
| `{{year}}` SEMPRE passado no modelo                                                            | `year = DateTime.UtcNow.Year`                                           |
| `{{unsubscribeUrl}}` SEMPRE passado no modelo                                                  | Gerado por `BuildUnsubscribeUrl(email)` na factory                      |
| Dark mode duplicado para `[data-ogsc]`                                                         | Outlook.com não respeita `prefers-color-scheme`                         |

### 3.5. Compilar MJML

**Adicionar script no** `package.json`:

```json
{
  "scripts": {
    "build": "npm run build:verification && npm run build:resend && npm run build:reset && npm run build:trip-invitation",
    "build:verification": "mjml Auth/EmailVerification.mjml -o Compiled/EmailVerification.html",
    "build:resend": "mjml Auth/EmailVerificationResend.mjml -o Compiled/EmailVerificationResend.html",
    "build:reset": "mjml Auth/PasswordReset.mjml -o Compiled/PasswordReset.html",
    "build:trip-invitation": "mjml Trip/TripInvitation.mjml -o Compiled/TripInvitation.html",
    "watch": "npm run build && mjml -w Auth/*.mjml Trip/*.mjml -o Compiled/"
  }
}
```

**Executar compilação:**

```powershell
cd src/Modules/Trips/Trips.Infrastructure/Email/Templates
npm run build
```

> **NUNCA edite o HTML compilado diretamente.** Sempre edite o `.mjml` e recompile. O HTML compilado é sobrescrito a cada build.

### 3.6. Factory Method

**Arquivo:** `src/Modules/Trips/Trips.Domain/Services/User/Auth/AuthEmailMessageFactory.cs`

Adicione um novo método público seguindo o padrão:

```csharp
public async Task<EmailMessage> CreateTripInvitationMessageAsync(
    string email,
    string invitationToken,
    string tripName,
    string invitedByUserName,
    string? userName,
    string language = "ptBR")
{
    // 1. Construir URL do convite
    var invitationUrl = BuildUrl(
        authFlowSettings.TripInvitationPath,     // Ex: "/invitation"
        queryParamsDictionary: new()
        {
            ["email"] = email,
            ["token"] = invitationToken,
        });

    // 2. Resolver saudação (pode ser null se userName for null/empty)
    string? helloText = null;
    if (!string.IsNullOrWhiteSpace(userName))
        helloText = localizer.TranslateWithParams(
            EmailTranslationKeys.TripHello, language, userName);
    else
        helloText = localizer.TranslateWithParams(
            EmailTranslationKeys.TripHello, language, "");

    // 3. Resolver subject
    var subject = localizer.Translate(EmailTranslationKeys.TripSubject, language);

    // 4. Construir URL de unsubscribe
    var unsubscribeUrl = BuildUnsubscribeUrl(email);

    // 5. Renderizar HTML
    //    ATENÇÃO: Chaves {{email.trip.body}} e outras i18n são resolvidas
    //    pelo FileTemplateRenderer automaticamente. NÃO passe texto traduzido
    //    como propriedade do modelo para o template — coloque {{email.trip.*}}
    //    diretamente no MJML.
    var html = await templateRenderer.RenderAsync("TripInvitation", language, new
    {
        invitationUrl,
        unsubscribeUrl,
        year = DateTime.UtcNow.Year,
        helloText
    });

    // 6. Plain text fallback
    //    Aqui sim, os placeholders {0}, {1} do JSON são resolvidos.
    var bodyPlain = helloText is not null
        ? $"{helloText}\n\n{localizer.TranslateWithParams(EmailTranslationKeys.TripBody, language, invitedByUserName, tripName)}\n\n{invitationUrl}"
        : $"{localizer.TranslateWithParams(EmailTranslationKeys.TripBody, language, invitedByUserName, tripName)}\n\n{invitationUrl}";

    // 7. Retornar EmailMessage
    return new EmailMessage(EmailType.TripInvitation, email, subject)
    {
        BodyHtml = html,
        BodyPlain = bodyPlain,
        Language = language,
        Metadata = new Dictionary<string, string>
        {
            ["unsubscribeUrl"] = unsubscribeUrl
        }
    };
}
```

**Regras da Factory:**

| Regra                                                                                  | Explicação                                                         |
| -------------------------------------------------------------------------------------- | ------------------------------------------------------------------ |
| Nome do método: `Create{NomeDoEmail}MessageAsync`                                      | PascalCase + `MessageAsync` sufixo                                 |
| Parâmetros: `(string email, ...params..., string? userName, string language = "ptBR")` | `email` e `language` são obrigatórios; `userName` pode ser null    |
| Sempre retorna `Task<EmailMessage>`                                                    | Factory é async por causa do `templateRenderer.RenderAsync()`      |
| `BodyPlain` sempre presente                                                            | Fallback para clientes de e-mail que não renderizam HTML           |
| `Metadata["unsubscribeUrl"]` sempre presente                                           | Usado pelo `MailKitEmailSender` para headers `List-Unsubscribe`    |
| NÃO passar texto i18n como propriedade do modelo                                       | Colocar `{{email.trip.*}}` no MJML resolve isso automaticamente    |
| Saudação (`helloText`) resolvida na factory com `TranslateWithParams`                  | Passada como propriedade do modelo, o template usa `{{helloText}}` |
| Se a factory precisar de `AuthFlowSettings` injetado                                   | `BuildUrl(path, queryParams)` já está disponível                   |

### 3.7. Command Handler

**Criar ou modificar um Command Handler em** `src/Modules/Trips/Trips.Application/`

Se for um comando existente (ex: `RegisterCommandHandler`), adicione a chamada ao final. Se for um novo fluxo, crie um handler:

```csharp
using Shared.Kernel.Email.Contracts;
using Trips.Domain.Services.User.Auth;

public sealed class AcceptTripInvitationCommandHandler : CommandHandler<AcceptTripInvitationCommand, Guid>
{
    private readonly AuthEmailMessageFactory authEmailMessageFactory;
    private readonly IEmailQueue emailQueue;

    public AcceptTripInvitationCommandHandler(
        ..., // outros deps
        AuthEmailMessageFactory authEmailMessageFactory,
        IEmailQueue emailQueue
    ) : base(...)
    {
        this.authEmailMessageFactory = authEmailMessageFactory;
        this.emailQueue = emailQueue;
    }

    public override async Task<Result<Guid>> Handle(AcceptTripInvitationCommand request, CancellationToken ct)
    {
        // ... lógica de negócio ...

        var message = await authEmailMessageFactory.CreateTripInvitationMessageAsync(
            invitedUser.Email,
            invitationToken,
            trip.Name,
            invitingUser.Name,
            invitedUser.Name,
            invitedUser.Language
        );

        await emailQueue.EnqueueAsync(message, cancellationToken: ct);

        return Result<Guid>.Success(invitedUser.Id);
    }
}
```

**Regras do Command Handler:**

| Regra                                                       | Explicação                                  |
| ----------------------------------------------------------- | ------------------------------------------- |
| Injeta `AuthEmailMessageFactory` + `IEmailQueue`            | Não use `IEmailSender` diretamente          |
| Passa `user.Language` para a factory                        | Respeita a preferência de idioma do usuário |
| Chama `emailQueue.EnqueueAsync()`, NÃO `sender.SendAsync()` | Garante persistência, retry e tracking      |
| Enfileira após o commit da transação                        | Evita enviar e-mail se a operação falhou    |

### 3.8. Testes Unitários da Factory

**Arquivo:** `tests/Tests.Unit/Email/AuthEmailMessageFactoryTests.cs`

Adicione testes seguindo os padrões existentes. Use `NSubstitute` para mocks.

**Padrão de teste para cada factory method:**

```csharp
// 1. Testar tipo e destinatário
[Fact]
public async Task CreateTripInvitationMessageAsync_ShouldReturnMessage_WithCorrectTypeAndEmail()
{
    var result = await factory.CreateTripInvitationMessageAsync(
        "guest@test.com", "invitation-token", "Paris 2025", "John", "Guest");

    Assert.Equal(EmailType.TripInvitation, result.Type);
    Assert.Equal("guest@test.com", result.To);
    Assert.Equal("ptBR", result.Language);
}

// 2. Testar que a URL foi construída corretamente com todos os query params
[Fact]
public async Task CreateTripInvitationMessageAsync_ShouldBuildInvitationUrl_WithAllQueryParams()
{
    await factory.CreateTripInvitationMessageAsync(
        "guest@test.com", "token123", "Paris 2025", "John", "Guest");

    await templateRenderer.Received(1).RenderAsync(
        "TripInvitation",
        Arg.Any<string>(),
        Arg.Is<object>(model =>
            ModelPropertyContains(model, "invitationUrl", "email=guest%40test.com") &&
            ModelPropertyContains(model, "invitationUrl", "token=token123") &&
            ModelPropertyContains(model, "invitationUrl", "https://")),
        default);
}

// 3. Testar template renderizado com helloText (quando userName é fornecido)
[Fact]
public async Task CreateTripInvitationMessageAsync_ShouldRenderTemplate_WithHelloText()
{
    localizer.TranslateWithParams(EmailTranslationKeys.TripHello, "ptBR", "Guest")
        .Returns("Hello, Guest!");

    await factory.CreateTripInvitationMessageAsync(
        "guest@test.com", "token", "Paris 2025", "John", "Guest");

    await templateRenderer.Received(1).RenderAsync(
        "TripInvitation",
        "ptBR",
        Arg.Is<object>(model => ModelPropertyEquals(model, "helloText", "Hello, Guest!")),
        default);
}

// 4. Testar que o template é renderizado mesmo sem userName
[Fact]
public async Task CreateTripInvitationMessageAsync_ShouldRenderTemplate_WhenUserNameIsNull()
{
    await factory.CreateTripInvitationMessageAsync(
        "guest@test.com", "token", "Paris 2025", "John", null);

    await templateRenderer.Received(1).RenderAsync(
        "TripInvitation",
        "ptBR",
        Arg.Is<object>(model => ModelPropertyIsNull(model, "helloText")),
        default);
}

// 5. Testar subject traduzido
[Fact]
public async Task CreateTripInvitationMessageAsync_ShouldTranslateSubject()
{
    localizer.Translate(EmailTranslationKeys.TripSubject, "ptBR")
        .Returns("[EzTrip] Convite para viagem");

    var result = await factory.CreateTripInvitationMessageAsync(
        "guest@test.com", "token", "Paris 2025", "John", "Guest");

    Assert.Equal("[EzTrip] Convite para viagem", result.Subject);
}

// 6. Testar BodyHtml preenchido
[Fact]
public async Task CreateTripInvitationMessageAsync_ShouldSetBodyHtml_FromRenderedTemplate()
{
    templateRenderer.RenderAsync("TripInvitation", "ptBR", Arg.Any<object>(), default)
        .Returns("<html><body>Invitation!</body></html>");

    var result = await factory.CreateTripInvitationMessageAsync(
        "guest@test.com", "token", "Paris 2025", "John", "Guest");

    Assert.Equal("<html><body>Invitation!</body></html>", result.BodyHtml);
}

// 7. Testar BodyPlain com placeholders resolvidos
[Fact]
public async Task CreateTripInvitationMessageAsync_ShouldSetBodyPlain_WithResolvedParams()
{
    localizer.TranslateWithParams(EmailTranslationKeys.TripBody, "ptBR", "John", "Paris 2025")
        .Returns("John convidou você para participar da viagem \"Paris 2025\".");

    var result = await factory.CreateTripInvitationMessageAsync(
        "guest@test.com", "token", "Paris 2025", "John", "Guest");

    Assert.NotNull(result.BodyPlain);
    Assert.Contains("Paris 2025", result.BodyPlain);
    Assert.Contains("token", result.BodyPlain);
}

// 8. Testar year no modelo
[Fact]
public async Task CreateTripInvitationMessageAsync_ShouldRenderTemplate_WithYear()
{
    await factory.CreateTripInvitationMessageAsync(
        "guest@test.com", "token", "Paris 2025", "John", "Guest");

    var currentYear = DateTime.UtcNow.Year;
    await templateRenderer.Received(1).RenderAsync(
        "TripInvitation",
        Arg.Any<string>(),
        Arg.Is<object>(model => ModelPropertyEqualsValue(model, "year", currentYear)),
        default);
}

// 9. Testar unsubscribeUrl no Metadata
[Fact]
public async Task CreateTripInvitationMessageAsync_ShouldSetUnsubscribeUrl_InMetadata()
{
    var result = await factory.CreateTripInvitationMessageAsync(
        "guest@test.com", "token", "Paris 2025", "John", "Guest");

    Assert.NotNull(result.Metadata);
    Assert.True(result.Metadata.ContainsKey("unsubscribeUrl"));
    Assert.Contains("guest%40test.com", result.Metadata["unsubscribeUrl"]);
}
```

**Helpers disponíveis no arquivo de teste:**

```csharp
// Usar estes métodos auxiliares para inspecionar propriedades do modelo anônimo
ModelPropertyContains(model, "propName", "value")    // string contains
ModelPropertyEquals(model, "propName", "expected")   // string equals
ModelPropertyIsNull(model, "propName")               // null check
ModelPropertyEqualsValue(model, "propName", obj)     // object equals
```

### 3.9. Build e Verificação

```powershell
# Compilar MJML
cd src/Modules/Trips/Trips.Infrastructure/Email/Templates
npm run build

# Build da solution
cd C:\projetos\@eztrip\eztrip-backend
dotnet build

# Rodar testes
dotnet test

# Verificar se o template compilado existe
Get-ChildItem -Path "src/Modules/Trips/Trips.Infrastructure/Email/Templates/Compiled/TripInvitation.html"
```

---

## 4. Arquitetura do Sistema de E-mail

```
┌─────────────────────────────────────────────────────────────────────┐
│                     Shared.Kernel.Email (Contracts)                 │
│  IEmailSender  IEmailQueue  IEmailLocalizer  ITemplateRenderer      │
│  EmailMessage  EmailType    EmailSendResult   EmailTrackingStatus   │
│  SmtpSettings  EmailRetrySettings  EmailTemplateSettings            │
│  EmailUnsubscribeSettings  EmailUnsubscribeTokenGenerator           │
│  IEmailTrackingRepository  IEmailUnsubscribeRepository              │
└──────────────────────────┬──────────────────────────────────────────┘
                           │
┌──────────────────────────▼──────────────────────────────────────────┐
│                     Trips.Domain (Factory)                          │
│  AuthEmailMessageFactory                                            │
│    - CreateEmailVerificationMessageAsync()                          │
│    - CreateEmailVerificationResendMessageAsync()                    │
│    - CreatePasswordResetMessageAsync()                              │
│    - CreateTripInvitationMessageAsync()   <── NOVO                  │
│    - BuildUrl() (privado)                                           │
│    - BuildUnsubscribeUrl() (privado)                                │
└──────────────────────────┬──────────────────────────────────────────┘
                           │
┌──────────────────────────▼──────────────────────────────────────────┐
│                  Trips.Infrastructure (Implementação)               │
│  MailKitEmailSender    ─── IEmailSender                             │
│  HangfireEmailQueue    ─── IEmailQueue                              │
│  FileTemplateRenderer  ─── ITemplateRenderer                        │
│  SendEmailJob          ─── Hangfire Job                             │
│  SmtpConnectionPool    ─── Pool de conexões SMTP                    │
│  EmailTrackingRepository ─ IEmailTrackingRepository                 │
│  EmailUnsubscribeRepository ─ IEmailUnsubscribeRepository           │
│  EmailServiceExtensions ─── DI Registration                         │
│  Templates/                                                         │
│    ├── Auth/EmailVerification.mjml                                  │
│    ├── Auth/EmailVerificationResend.mjml                            │
│    ├── Auth/PasswordReset.mjml                                      │
│    ├── Trip/TripInvitation.mjml          <── NOVO                   │
│    ├── Compiled/EmailVerification.html                              │
│    ├── Compiled/TripInvitation.html      <── NOVO (compilado)       │
│    └── package.json                                                 │
└──────────────────────────┬──────────────────────────────────────────┘
                           │
┌──────────────────────────▼──────────────────────────────────────────┐
│                    Trips.Application (Handlers)                     │
│  RegisterCommandHandler                                             │
│  ResendVerificationEmailCommandHandler                              │
│  ForgotPasswordCommandHandler                                       │
│  AcceptTripInvitationCommandHandler    <── NOVO (ou existente)      │
└──────────────────────────┬──────────────────────────────────────────┘
                           │
┌──────────────────────────▼──────────────────────────────────────────┐
│                         PostgreSQL                                  │
│  email.email_tracking    (status de cada envio)                     │
│  email.email_dead_letter (mensagens com falha permanente)           │
│  email.email_unsubscribe (emails que cancelaram inscrição)          │
└─────────────────────────────────────────────────────────────────────┘
```

---

## 5. Padrões e Convenções

### Nomenclatura

| Item                    | Convenção                  | Exemplo                            |
| ----------------------- | -------------------------- | ---------------------------------- |
| Enum `EmailType`        | PascalCase                 | `TripInvitation`                   |
| Chave i18n              | `email.{nome}.{sufixo}`    | `email.trip.subject`               |
| Constante C#            | `{Nome}{Sufixo}`           | `TripSubject`                      |
| Arquivo MJML            | `{Nome}.mjml`              | `TripInvitation.mjml`              |
| Template name (factory) | String PascalCase          | `"TripInvitation"`                 |
| Método factory          | `Create{Nome}MessageAsync` | `CreateTripInvitationMessageAsync` |
| Pasta de template       | Categoria em PascalCase    | `Trip/`, `Auth/`                   |

### Cores (Violet Bloom - shadcn/ui)

| Contexto    | Light     | Dark      |
| ----------- | --------- | --------- |
| Body bg     | `#F5F7FB` | `#38383D` |
| Card bg     | `#FFFFFF` | `#404046` |
| Card border | `#E4E4E7` | `#52525B` |
| Title       | `#09090B` | `#FAFAFA` |
| Description | `#71717A` | `#D4D4D8` |
| Button bg   | `#7033FF` | `#8B5BFD` |
| Button text | `#FFFFFF` | `#FFFFFF` |
| Footer text | `#A1A1AA` | `#A1A1AA` |

### Lint dos templates

- Sempre incluir `<mj-raw>` com `color-scheme` meta tags
- Sempre incluir CSS para `prefers-color-scheme: dark` E `[data-ogsc]`
- Usar `!important` em todas as regras CSS (email clients ignoram sem isso)
- Fonte: `Plus Jakarta Sans, Ubuntu, Arial, sans-serif`
- Logo: `https://cdn.eztrip.com.br/email/logo-eztrip.png`

---

## 6. Exemplo Completo: E-mail de Convite de Viagem

Abaixo está o resumo de todas as alterações necessárias para adicionar um e-mail de "Convite de Viagem", como referência rápida:

### Arquivos para CRIAR

| Arquivo                                                       | Conteúdo                         |
| ------------------------------------------------------------- | -------------------------------- |
| `src/.../Templates/Trip/TripInvitation.mjml`                  | Template MJML (seguir seção 3.4) |
| (automático) `src/.../Templates/Compiled/TripInvitation.html` | Gerado por `npm run build`       |

### Arquivos para MODIFICAR

| Arquivo                                                         | O que adicionar                           |
| --------------------------------------------------------------- | ----------------------------------------- |
| `src/Shared.Kernel.Email/Resources/pt-BR.json`                  | Chaves `email.trip.*`                     |
| `src/Shared.Kernel.Email/Resources/en-US.json`                  | Chaves `email.trip.*`                     |
| `src/Shared.Kernel.Email/Localization/IEmailTranslationKeys.cs` | Constantes `Trip*`                        |
| `src/Shared.Kernel.Email/Models/EmailType.cs`                   | `TripInvitation`                          |
| `src/.../Templates/package.json`                                | Script `build:trip-invitation`            |
| `src/.../AuthEmailMessageFactory.cs`                            | Método `CreateTripInvitationMessageAsync` |
| `src/.../CommandHandler.cs`                                     | Chamada factory + `EnqueueAsync`          |
| `tests/.../AuthEmailMessageFactoryTests.cs`                     | Testes do novo método                     |

### Total: ~7-8 arquivos modificados + 1-2 criados = **~10 arquivos**

---

> **Dica para agentes de IA:** Ao implementar um novo e-mail, comece pelo template MJML e traduções (são a base), depois siga para a factory, depois handler, depois testes. Compile o MJML **antes** de rodar `dotnet build` para evitar erro de template não encontrado.
