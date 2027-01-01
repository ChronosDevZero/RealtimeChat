# Project structure

**Last updated:** 2027-01-01

| Path | Role |
|------|------|
| `Program.cs` | Composition root, middleware pipeline |
| `Controllers/` | HTTP endpoints |
| `RealtimeChat.Tests/` | xUnit + `WebApplicationFactory<Program>` |
| `cursor/` | Arcs, tasks, architecture (workflow) |

Planned: `Hubs/` for SignalR; optional `wwwroot/` for a minimal HTML client.