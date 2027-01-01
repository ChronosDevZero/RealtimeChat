# Project structure

**Last updated:** 2027-01-01

| Path | Role |
|------|------|
| `Program.cs` | Composition root, middleware pipeline |
| `Controllers/` | HTTP endpoints |
| `RealtimeChat.Tests/` | xUnit + `WebApplicationFactory<Program>` |
| `cursor/` | Arcs, tasks, architecture (workflow) |

| `Hubs/ChatHub.cs` | SignalR broadcast chat |
| `wwwroot/index.html` | Minimal browser client at `/` |