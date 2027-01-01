# RealtimeChat

Portfolio **real-time chat** API (SignalR planned) — junior hub slug: `realtime-chat-or-dashboard`.

## Stack

- ASP.NET Core Web API (.NET 10)
- xUnit + `WebApplicationFactory` integration tests
- SignalR hub + simple client (next arcs)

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

**2** integration tests (API foundation).

## HTTP API

| Method | Path | Description |
|--------|------|-------------|
| `GET` | `/health` | Liveness |
| `GET` | `/api` | Assembly name and version |

OpenAPI (Development): `GET http://localhost:5007/openapi/v1.json`

See **`RealtimeChat.http`** for examples.

## Repo layout

- **This folder** — git root (solution, source, tests, `cursor/`).
- **Parent** `../` — optional hub wrapper only.

## Line endings

LF in repo (`.gitattributes`, `.editorconfig`). Use `git config core.autocrlf false` in this repo on Windows.