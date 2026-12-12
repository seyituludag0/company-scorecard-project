# Conventions

> Yalnız gerçek kurallar: her kural tooling ile zorlanır (tercih) ya da review'da kontrol edilir.

## Language
- Chat language (interviews, sessions): Türkçe (`tr`)
- Document language (docs/, specs, plans, ADRs, review and verify reports): Türkçe (`tr`)
- Always English (protocol, not prose): ANEW core files, template headings and field labels,
  `Status:` values (Draft / Approved / In progress / Shipped), `Approved by / on:`, `Source:`.
- Code identifiers, branch names, commit messages: **İngilizce**, `docs/domain.md` sözlüğündeki
  kod adlarıyla. Kullanıcıya görünen metinler Türkçe.
- Agent messages (handoff summaries, refusals, `Next:` lines): chat language; command names, file
  paths and protocol fields verbatim.

## Language & framework versions
- Backend: .NET 10 SDK (LTS), C# 14, ASP.NET Core 10, EF Core 10 + Npgsql. `global.json` SDK'yı sabitler.
- Veritabanı: PostgreSQL 18.
- Frontend: Node 26 LTS, npm, React 19, TypeScript (strict), Vite, TanStack Query, React Router, Recharts.
- Test: xUnit v3 (`xunit.v3.mtp-off` + `xunit.runner.visualstudio`: .NET 10 SDK'da VSTest ve `--filter` sözdizimi), ArchUnitNET, Testcontainers (PostgreSQL 18), Vitest + React Testing Library.
- Frontend sürümleri: TypeScript 6.0 (typescript-eslint `<6.1` destekler), Vite 8, ESLint 10.
- Container runtime (yerel): colima + docker CLI.

## Naming
- C#: .NET standart isimlendirme (PascalCase tipler/üyeler, `_camelCase` private alanlar), dosya başına bir tip.
- Modül projeleri: `Scorecard.<Modül>` ve `Scorecard.<Modül>.Contracts`.
- React: bileşenler `PascalCase.tsx`, hook'lar `useX.ts`, ekran başına bir klasör (`web/src/screens/<Ekran>`).
- Testler: bir BR'yi kanıtlayan test adı BR numarasını taşır — `BR7_installments_sum_equals_contract_amount`.
- Kullanıcıya görünen durum adları Türkçe (TASLAK, GECİKTİ…); koddaki enum'lar İngilizce (`Draft`…).

## UI ve mockup
- Arayüzü olan her spec bir mockup'a bağlanır (ADR 0003): Claude artifact (Design canvas), her ekran durumu
  bir artboard (S-1, S-2, …); spec'te artifact bağlantısı + onaylanan sürüm kimliği; repoda kopya yok.
- Görsel dil `docs/design/tokens.md`; `web/src/theme.css` değişkenleri onunla aynıdır.

## Error handling
- API hataları **ProblemDetails (RFC 9457)** döner.
- Beklenen iş kuralı ihlalleri `Result` tipiyle taşınır → 422 + makinece okunur `code`
  (ör. `quote.lost_reason_required`). Exception iş akışı için kullanılmaz.
- Doğrulama hataları → 400, alan bazında.
- Başka kurumun kaydı → **404** (403 değil; varlığı sızdırılmaz).
- Beklenmeyen hata → 500 + `traceId`. Stack trace, SQL, iç tip adları ve başka kiracının verisi
  yanıta asla sızmaz.
- Frontend her ekran için boş / yükleniyor / hata / yetkisiz durumlarını gösterir.

## Data rules
- **Para:** C# `decimal`, PostgreSQL `numeric(18,2)`, `Money` value object. `float`/`double` yasak.
  Yuvarlama 2 haneye, `MidpointRounding.AwayFromZero`. JSON'da tutar **string** (`"1100000.00"`).
  Toplamları yalnız backend hesaplar; frontend yalnız biçimlendirir (tr-TR, bin ayracı, varsayılan kuruşsuz).
- **Tarih/saat:** iş tarihleri `DateOnly`; dönem `Period` (YYYY-AA); zaman damgaları UTC
  (`DateTimeOffset` / `timestamptz`). "Bugün" kurumun saat diliminde (`Organization.TimeZone`,
  varsayılan `Europe/Istanbul`). Zaman yalnız `TimeProvider`'dan alınır; `DateTime.Now/UtcNow` yasak.
- **Kimlik:** birincil anahtar UUIDv7. Görünen numaralar (`TKF-YYYY-NNN`, `İŞ-NNN`) ayrı, kurum
  içinde tekil kolonlar.
- **Kiracı:** kiracıya ait her tabloda `org_id`; RLS politikası ve EF global query filter zorunlu.
- **Yalnız-ekleme tablolar** (QuoteRevision, EventLog, hedef tarihçesi): UPDATE/DELETE yetkisi uygulama rolünde yok.

## Known traps
- Türkçe kültürde `"I".ToLower()` → `"ı"`, `"i".ToUpper()` → `"İ"` — `ToLowerInvariant`/`ToUpperInvariant`, `StringComparison.Ordinal(IgnoreCase)` kullan — from bootstrap 2026-12-12.
- Tablo sahibi rol RLS'i atlar — uygulama sahibi olmayan rolle bağlanır, tablolarda `FORCE ROW LEVEL SECURITY`; migration'ları ayrı rol çalıştırır — from bootstrap 2026-12-12.
- `IgnoreQueryFilters()` ve ham SQL kiracı filtresini atlar — yalnız `Shared.Kernel`'de, gerekçeli — from bootstrap 2026-12-12.
- JS `number` ile para aritmetiği yuvarlama hatası üretir — frontend tutarları toplamaz/çarpmaz, backend string'ini biçimlendirir — from bootstrap 2026-12-12.
- Npgsql `timestamptz`'ye UTC olmayan `DateTime` yazmak hata verir — `DateTimeOffset`/UTC ve iş tarihleri için `DateOnly` — from bootstrap 2026-12-12.
- Identity'nin `Email`/`UserName` kolonları `varchar(256)` — e-posta uzunluğunu uç noktada doğrula; daha uzun değer veritabanı hatası (500) ve sınırsız bellek kaydı üretir — from spec 0002 review round 1 (M-1, L-1, A-4).
- Testcontainers colima soketini bulamaz — `DOCKER_HOST=unix://$HOME/.colima/default/docker.sock` ve `TESTCONTAINERS_DOCKER_SOCKET_OVERRIDE=/var/run/docker.sock` — from bootstrap 2026-12-12.

## Enforced by tooling
Walking skeleton ile devreye girer (`scripts/check.conf`):
- C#: `Nullable` enable, `TreatWarningsAsErrors`, `.editorconfig` + `dotnet format --verify-no-changes`;
  analyzer'lar CA1309, CA1311, CA1862 (Türkçe kültür tuzağı) hata seviyesinde;
  `DateTime.Now/UtcNow` BannedApiAnalyzers ile yasak.
- Mimari kurallar (`docs/architecture.md`, Forbidden dependencies) ArchUnitNET ile.
- TS: `strict`, ESLint (`dangerouslySetInnerHTML` yasağı: çekirdek `no-restricted-syntax`, hata) + Prettier, `tsc --noEmit`.
