# RealtimeChat

Portfolio **real-time chat** — SignalR hub, static browser client, rate-limited hub negotiate. **Hub roadmap slug:** `realtime-chat-or-dashboard` (shipped).

## What it demonstrates

- SignalR **hub** (`SendMessage` → broadcast `ReceiveMessage`)
- **Negotiate** + persistent connection (WebSockets; client fallbacks built into SignalR)
- Static **`wwwroot`** UI (no Blazor) with `@microsoft/signalr` JS client
- Built-in **rate limiting** on hub HTTP surface (`chat-hub` policy → **429** on negotiate flood)
- xUnit + `WebApplicationFactory` + **SignalR.Client** integration tests

## Stack

- ASP.NET Core Web API (.NET 10)
- SignalR · OpenAPI for REST (Development only)

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) 10.x

## Run

From this folder (git repo root — add **this** folder in GitHub Desktop):

```powershell
dotnet run --project RealtimeChat.csproj
```

| Profile | URL |
|---------|-----|
| HTTP | `http://localhost:5007` |
| HTTPS | `https://localhost:7075` |

## Test

```powershell
dotnet test RealtimeChat.slnx
```

**5** integration tests.

## Try the chat

1. Run the app (HTTP profile is enough).
2. Open **`http://localhost:5007/`** in two browser tabs.
3. Set a display name, send messages — every tab gets **`ReceiveMessage`**.

| Hub | Details |
|-----|---------|
| URL | `/hubs/chat` |
| Client → server | `SendMessage(user, message)` |
| Server → clients | `ReceiveMessage(user, message, sentAt)` |

Empty/whitespace message → hub error. No auth (junior scope).

## HTTP (REST)

| Method | Path | Description |
|--------|------|-------------|
| `GET` | `/` | Chat page (`wwwroot/index.html`) |
| `GET` | `/health` | Liveness |
| `GET` | `/api` | Assembly name and version |

OpenAPI (Development): `http://localhost:5007/openapi/v1.json`

`RealtimeChat.http` — REST smoke only; SignalR is not in the `.http` file.

## Configuration

`appsettings.json`:

| Section | Purpose |
|---------|---------|
| `RateLimiting:ChatHub` | `PermitLimit`, `WindowSeconds` for hub negotiate |

Architecture notes: `cursor/architecture/signalr-chat.md`, `cursor/architecture/rate-limiting.md`.

## Portfolio arcs

| Arc | Delivered |
|-----|-----------|
| API foundation | `/health`, `/api`, smoke tests |
| SignalR chat hub | `ChatHub`, `wwwroot/index.html`, hub tests |
| Rate limiting | `RequireRateLimiting` on hub, negotiate **429** test |

Optional later: rooms/groups, JWT on hub, Redis backplane — not required for hub **finished**.

## Repo layout

- **This folder** — git root (solution, source, tests, `cursor/`).
- **Parent** `../` — optional hub wrapper only.

## Line endings

LF (`.gitattributes`, `.editorconfig`). In this repo on Windows: `git config core.autocrlf false`.