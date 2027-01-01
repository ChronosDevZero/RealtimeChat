# Arc: SignalR chat hub

**Status:** Completed
**Created:** 2027-01-01
**Completed:** 2027-01-01

---

## Goal

**ChatHub** broadcasts messages to all clients; minimal **`wwwroot`** UI; hub integration tests with **SignalR client**.

---

## Tasks

| # | Task | Status | Link |
|---|------|--------|------|
| 1 | `ChatHub` + `Program` wiring | Completed | [chat-hub-and-pipeline.md](../tasks/completed/signalr-chat-hub/chat-hub-and-pipeline.md) |
| 2 | `wwwroot/index.html` client | Completed | [wwwroot-chat-client.md](../tasks/completed/signalr-chat-hub/wwwroot-chat-client.md) |
| 3 | Hub tests + docs | Completed | [hub-tests-and-docs.md](../tasks/completed/signalr-chat-hub/hub-tests-and-docs.md) |

---

## Architecture / Docs References

- [`../architecture/signalr-chat.md`](../architecture/signalr-chat.md)

---

## Notes

**4** integration tests after this arc. No auth on the hub (junior scope). Rate limiting: [rate-limiting arc](rate-limiting.md). Optional later: rooms, JWT.