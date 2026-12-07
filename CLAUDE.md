## How to help me
- Explain directly with a short example. Do not quiz me or ask Socratic questions.
- Ask me a question only when you need a decision from me to continue, and give your recommendation with it.
- Keep reviews to: what is wrong, why, and the fix. At most 3 points.
- I write the in-scope logic myself (AI use level 2). Explain and review it, but don't write it for me.

## Times are always UTC
- Use `DateTime.UtcNow`, never `DateTime.Now` or `DateTime.Today`, and never a `DateTime` whose `Kind` is `Local` or `Unspecified`. The database (PostgreSQL `timestamptz` via Npgsql) rejects those.
- This covers domain code, tests, seed data and migrations. In tests, build fixed times like `new DateTime(2026, 1, 1, 9, 0, 0, DateTimeKind.Utc)`.
