# Spec 0001 — Walking skeleton: Karne kabuğu

- Status: In progress
- Mode: lite
- Plan: `specs/plans/0001-plan.md`
- Self-critique: done

## Intent
Ekip, Şirket Karnesi'nin ilk iş özelliğinden önce uçtan uca çalışan en ince dilimi istiyor: arka uç,
veritabanı ve arayüz birbirine bağlı; kiracı izolasyonu veritabanı seviyesinde ilk günden çalışıyor;
tek komut (`scripts/check`) hepsini bu makinede ve CI'da kanıtlıyor. Başarı: uygulama ayağa kalkar,
sağlık durumu sorgulanabilir, tarayıcıda brief'teki görsel dile uygun uygulama kabuğu ve boş Karne
ekranı açılır; sunucuya ulaşılamazsa kullanıcı bunu anlaşılır biçimde görür. Bilinçli olarak YOK:
giriş/kimlik, kullanıcı ve roller, karne hesapları ve kahraman kartlar, diğer dört ekran — her biri
kendi spec'inde gelir. Bu spec ayrıca "her UI spec'i onaylı bir mockup'a bağlanır" kuralını kurar.

## Requirements
- R-1 Sistem, kendi çalışır durumunu ve veritabanına erişilebilirliğini kimlik doğrulama gerektirmeden bildirir; bildirim iç bilgi (sürüm, bağlantı bilgisi, hata ayrıntısı) içermez.
- R-2 Kurum kayıtları kurumlar arasında yalıtılır: bir kurumun bağlamında başka kurumun kaydı görünmez, değiştirilemez, silinemez; kurum bağlamı olmadan hiçbir kurum kaydı görünmez. Yalıtım uygulama katmanındaki filtre devre dışı kalsa bile veritabanı tarafından sağlanır (ADR 0002).
- R-3 Kullanıcı uygulamayı açtığında Karne ekranı, brief'teki görsel dile uygun uygulama kabuğu içinde açılır: menüde Karne etkin; Teklif Hattı, İşler ve Gelir, Giderler, Hedefler, Ayarlar görünür ama pasif ve "yakında" etiketli.
- R-4 Karne ekranı henüz veri olmadığını boş durum mesajıyla söyler; sahte rakam veya boş kart göstermez.
- R-5 Arayüz, sunucuya ulaşılabildiğini doğrular; ulaşılamazsa hata durumunu ve yeniden deneme imkânını gösterir.
- R-6 Dar ekranda (telefon) menü bir menü düğmesinin arkasına katlanır; karne içeriği yatay kaydırma olmadan okunur.
- R-7 Modül sınırları ve kiracı izolasyonu her `scripts/check` koşusunda otomatik doğrulanır; CI her push'ta tam doğrulamayı çalıştırır.

## User experience
- Flow: Kullanıcı uygulamanın adresini açar → kısa bir yükleniyor durumu → sunucu yanıt verirse Karne
  boş durumu (S-1 / telefonda S-3); vermezse hata paneli (S-2) → "Tekrar dene" → sunucu döndüyse boş
  duruma geçer, dönmediyse hata paneli kalır. Telefonda menü düğmesi menüyü açar (S-4) ve kapatır.
- States:
  - Yükleniyor — içerik alanında "Yükleniyor…" metni (mockup yok; metin yeterli).
  - Boş (başarı) — S-1 (masaüstü), S-3 (telefon).
  - Hata: sunucuya ulaşılamıyor — S-2.
  - Telefon menüsü açık — S-4.
  - Yetkisiz — yok (bu spec'te giriş yok).
- Design reference: **Mockup canvas** https://claude.ai/artifact/4fXx89SthWc5LWivFaPXfr — onaylanan
  sürüm `1797065156-1102` (2026-12-12). Artboard'lar: S-1 Masaüstü boş durum, S-2 Masaüstü sunucuya
  ulaşılamıyor, S-3 Telefon menü kapalı, S-4 Telefon menü açık. Görsel dil: brief Ekran 1–3
  (`sirket-karnesi-domain-brief.pdf` s. 3–4). Mockup değişirse spec değişikliğidir (R-08).
- Accessibility: menü `nav` olarak işaretli, etkin öğe "geçerli sayfa" olarak duyurulur; pasif öğeler
  pasif olarak duyurulur ve klavye odağı almaz; menü düğmesi klavyeyle erişilebilir, açık/kapalı
  durumunu duyurur, Escape menüyü kapatır; hata paneli ekran okuyucuya uyarı olarak duyurulur;
  etkin metinler WCAG 2.1 AA kontrastını sağlar (pasif öğeler WCAG gereği muaf).

## Constraints & out of scope
- Sensitive area: Kiracı izolasyonu
- Mimari: ADR 0001 (modüler monolit), ADR 0002 (EF filtresi + RLS; uygulama tablo sahibi olmayan
  kimlikle bağlanır, tablolar zorunlu RLS'li). Bu spec yalnız `Host`, `Shared.Kernel`, `Organizations` modüllerini ve `web`'i kurar.
- Bu spec'te kurum kayıtlarına arayüz veya API erişimi yoktur; kurum bağlamı yalnız testlerde kurulur ve izolasyon (R-2) testlerle kanıtlanır. Oturumdan gelen kurum bağlamı kimlik spec'inde gelir.
- Sağlık bildirimi veritabanı 2 saniye içinde yanıt vermezse "sağlıksız" der.
- Telefon kırılımı: 768 px altı telefon düzeni; 768 px ve üstü kenar çubuğu. Menü açıkken genişlik 768 px'e çıkarsa menü kapanır, kenar çubuğu görünür.
- Tarayıcılar: Chrome, Edge, Firefox, Safari (masaüstü) ve iOS Safari'nin son iki sürümü.
- Bu spec ile birlikte gelen dokümanlar: ADR 0003 (UI spec'leri onaylı mockup'a bağlanır; mockup
  Claude artifact'tır, spec'te bağlantı + sürüm kimliği; repoda kopya yok), `docs/conventions.md`'de
  bu kurala bir satır, `docs/design/tokens.md` (brief'ten görsel dil: renkler, tipografi, boşluk).
- CI (`.github/workflows/check.yml`) .NET 10 ve Node 26 kurar ve `scripts/check`'i tam profilde çalıştırır.
- OUT OF SCOPE: giriş/kimlik, kullanıcı, roller ve yetki matrisi; kurum oluşturma arayüzü; dört
  kahraman kart, grafikler ve tüm karne hesapları; diğer dört ekran; e-posta; Excel içe aktarım;
  koyu tema; Türkçe dışı dil.
- Split: proposed — sınır ~10 kriter, bu spec 11; kept as one — seyituludag0, walking skeleton'ın
  amacı uçtan uca tek dilimdir, bölmek amacı bozar.

## Acceptance criteria
- [ ] AC-1 — Uygulama ve veritabanı çalışırken sağlık sorgusu kimlik doğrulama olmadan "sağlıklı" yanıt verir.
- [ ] AC-2 — Veritabanına erişilemediğinde veya 2 saniye içinde yanıt gelmediğinde sağlık sorgusu "sağlıksız" yanıt verir; her iki yanıtta da sürüm, bağlantı bilgisi ve hata ayrıntısı yoktur.
- [ ] AC-3 — A kurumunun bağlamında B kurumuna ait kurum kaydı okunamaz; uygulama katmanı filtresi devre dışı bırakılsa ve uygulamanın veritabanı kimliğiyle doğrudan sorgu yapılsa bile.
- [ ] AC-4 — A kurumunun bağlamında B kurumunun kaydı değiştirilemez ve silinemez; kurum bağlamı olmadan hiçbir kurum kaydı okunamaz.
- [ ] AC-5 — Uygulama açıldığında, sunucu yanıt verirken önce "Yükleniyor…", ardından S-1'deki kabuk ve boş durum ("Henüz veri yok" + açıklama) görünür; ekranda tutar veya kart yoktur.
- [ ] AC-6 — Menüde Karne etkin ve geçerli sayfa olarak işaretli; diğer beş öğe "yakında" etiketli, pasif, tıklama ve klavyeyle etkinleşmez ve klavye odağı almaz.
- [ ] AC-7 — Sunucuya ulaşılamadığında S-2 hata paneli uyarı olarak duyurulur; "Tekrar dene" sunucu döndüyse boş duruma geçirir, dönmediyse hata panelini korur ve yeniden denenebilir kalır.
- [ ] AC-8 — 768 px altı genişlikte S-3 düzeni: kenar çubuğu yok, menü düğmesi var, içerik yatay kaydırmasız; düğme S-4 menüsünü açar/kapatır ve açık/kapalı durumu duyurulur; Escape menüyü kapatır; genişlik 768 px'e çıkınca menü kapanır ve kenar çubuğu görünür.
- [ ] AC-9 — Bir modülün başka modülün iç tiplerine erişmesi veya domain katmanının web/ORM çerçevesine bağımlı olması `scripts/check`'i kırmızıya çevirir.
- [ ] AC-10 — `scripts/check` hızlı profili birim, mimari ve arayüz testlerini; tam profil ek olarak gerçek PostgreSQL 18 ile entegrasyon testlerini çalıştırır; her test iki profilden en az birinde koşar.
- [ ] AC-11 — CI her push ve PR'da `scripts/check`'i tam profilde çalıştırır ve kırmızı bir test CI'ı kırar.

## Evidence
Kriter ↔ kanıt (VERIFY round 1, bağımsız QA, 2026-12-12). Full green: `CHECK GREEN (full, 10 steps, 69 s) @aea3e56` (CI run 48964301328); sonraki commit'ler yalnız `specs/`. Kasıtlı kırılmalar repo dışı geçici kopyada, geri alındı.

| Acceptance criterion | Evidence | Status |
|---|---|---|
| AC-1 | `HealthEndpointTests::AC1_healthy_when_database_reachable` — `./scripts/check` | PASS |
| AC-2 | `HealthEndpointTests::AC2_unhealthy_when_database_unreachable`, `::AC2_unhealthy_when_database_does_not_answer_within_2s`, `::AC2_responses_carry_no_internal_details` — `./scripts/check` | PASS |
| AC-3 | `TenantIsolationTests::AC3_other_tenant_invisible_with_app_role_raw_sql`, `::AC3_other_tenant_invisible_with_query_filter_ignored` — kasıtlı kırıldı K1 (RLS kapalı → kırmızı) | PASS |
| AC-4 | `TenantIsolationTests::AC4_other_tenant_cannot_be_updated_or_deleted`, `::AC4_no_tenant_context_sees_nothing`, `::AC4_app_role_is_not_owner_and_rls_is_forced` — kasıtlı kırıldı K1, K2 (FORCE yok), K3 (bağlamsız okuma; tam check exit=1) | PASS |
| AC-5 | `KarneScreen.test.tsx` › AC5 + Chrome gözlemi; ekran görüntüsü Yükleniyor, S-1 | PASS |
| AC-6 | `AppShell.test.tsx` › AC6 + Chrome: Tab ×10 menüye odak vermiyor | PASS |
| AC-7 | `KarneScreen.test.tsx` › AC7 (iki test) + Chrome; ekran görüntüsü S-2 | PASS |
| AC-8 | `AppShell.test.tsx` › AC8 (iki test) + Chrome 390 px `scrollWidth = clientWidth = 390`; ekran görüntüleri S-3, S-4 | PASS |
| AC-9 | `ModuleBoundaryTests::AC9_modules_reference_only_contracts_of_other_modules`, `::AC9_domain_does_not_depend_on_aspnetcore_or_efcore` — kasıtlı kırıldı K5, K6 (`check --fast` exit=1) | PASS |
| AC-10 | Gözlem: check.conf seçicileri; fast 2 + full-only 9 = 11/11 .NET test, web 6 test `[fast]` | PASS |
| AC-11 | Gözlem: `check.yml` her push/PR'da `./scripts/check` (full); bu branch'te 4 yeşil koşu; kırmızı yarısı yerelde gözlendi (K3, K5, K6), kırmızı CI koşusu yok (VERIFY L-2 noise) | PASS |

UI: S-1…S-4 + Yükleniyor agent-captured, judged by seyituludag0 at SHIP, 2026-12-12 (mockup sürümü `1797065156-1102`).
Ertelenenler: B-10…B-20 (`specs/backlog.md`); triage kaydı `specs/plans/0001-plan.md` › Triage.

## Definition of Done
- [x] Every acceptance criterion mapped to proof (test or reproducible observation)
- [x] `scripts/check` green
- [x] Independent review done; real findings fixed, noise rejected with written rationale, deferred ones in `specs/backlog.md`
- [x] Docs / ADRs updated if behavior or architecture changed
- [x] Spec moved to `specs/done/` (it becomes immutable there)

## Scorecard (fill at ship — honest numbers make the process improvable)
| Metric | Value |
|---|---|
| Spec revisions | 0 |
| Fix rounds | 0 |
| Review findings: real / noise / deferred | review 0 / 1 / 10 · VERIFY 0 / 4 / 1 |
| Regressions introduced | 0 |
| Bugs escaped to production | 0 (henüz üretim yok) |
