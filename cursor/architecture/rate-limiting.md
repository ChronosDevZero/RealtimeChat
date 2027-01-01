# Rate limiting

**Last updated:** 2027-01-01

---

Fixed-window limiter on the **SignalR hub HTTP surface** (including **negotiate**) via `MapHub(...).RequireRateLimiting("chat-hub")`.

| Policy | Applies to | Purpose |
|--------|------------|---------|
| `chat-hub` | `/hubs/chat` (+ negotiate) | Cap connection storms |

Configuration: **`RateLimiting:ChatHub`** (`PermitLimit`, `WindowSeconds`) in `appsettings.json`.

Over limit → **429**. `/health`, `/api`, and static **`/`** are **not** rate limited.

---

## Tests

- Default `CustomWebApplicationFactory` — generous limits; hub tests unchanged.
- `RateLimitWebApplicationFactory` + `appsettings.Testing.json` (`PermitLimit`: 2) — POST negotiate returns **429** on third call.