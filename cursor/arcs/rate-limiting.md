# Arc: Rate limiting

**Status:** Completed
**Created:** 2027-01-01
**Completed:** 2027-01-01

---

## Goal

Fixed-window **429** protection on **`/hubs/chat`** (negotiate), config + integration test — same portfolio pattern as UrlShortener / FileUploadService.

---

## Tasks

| # | Task | Status | Link |
|---|------|--------|------|
| 1 | Options, `AddRealtimeChatApi`, `RequireRateLimiting` on hub | Completed | [wire-rate-limiting.md](../tasks/completed/rate-limiting/wire-rate-limiting.md) |
| 2 | Testing factory + negotiate 429 test | Completed | [rate-limit-tests.md](../tasks/completed/rate-limiting/rate-limit-tests.md) |
| 3 | README + architecture | Completed | (included) |

---

## Architecture / Docs References

- [`../architecture/rate-limiting.md`](../architecture/rate-limiting.md)

---

## Notes

**5** integration tests total.