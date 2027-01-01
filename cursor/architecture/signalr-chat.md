# SignalR chat

**Last updated:** 2027-01-01

---

## Hub

| Item | Value |
|------|--------|
| Type | `ChatHub` |
| Path | `/hubs/chat` |
| Client invoke | `SendMessage(user, message)` |
| Server push | `ReceiveMessage(user, message, sentAt)` |

Empty/whitespace message → **`HubException`** (client sees failure).

Broadcast uses **`Clients.All`** (everyone including sender).

---

## Static client

`wwwroot/index.html` — display name, message list, `@microsoft/signalr` from CDN. Served at `/` via `UseDefaultFiles` + `UseStaticFiles`.

---

## Tests

`ChatHubTests` uses `HubConnectionBuilder` with `WebApplicationFactory` test server handler ([Microsoft Learn](https://learn.microsoft.com/aspnet/core/signalr/integration-testing)).

---

## Security (current)

No authentication on the hub — fine for portfolio junior scope. Production would add auth, rate limits, and message size limits.