# Backlog — deferred findings

Findings triaged as **defer**: real, but fixed later by decision (`workflows/feature-development.md`,
step 7) — a human's, or `auto` by the Approvals rule (a Low/Info finding still reported after
fix-2 lands here with `Deferred by: auto`). Nothing lands here without that decision; noise is rejected in the triage record, not parked here.

- A criterion moved out at the ship gate (R-08, `→ moved to B-<n>`) lands here too, by the
  human's ship decision; the entry names the spec and criterion.
- One entry per finding, newest last. Delete the entry in the commit of the work that closes it.
- An entry that grows into new behavior becomes a spec (`specs/active/`), not a fix.

<!-- Format (labels stay English):
- **B-<n>** — <finding, one line> — Source: spec <NNNN>, review round <n> (<file:line>) — Severity: <…>
  — Recommendation: <the reviewer's action> — Deferred by: <name, or auto>, <YYYY-MM-DD>, <why>
  A decision deferred at bootstrap (its REPORT) uses Source: bootstrap <YYYY-MM-DD>.
-->

- **B-1** — Tahakkuk (hak ediş) esaslı gerçekleşme, hizmet şirketleri için kurum parametresi olarak — Source: bootstrap 2026-12-12 (brief §9, U1) — Severity: Info
  — Recommendation: v1 yalnız nakit esası (BR-16); gelir planı satırları dönem bazlı olduğundan veri modeli değişmeden eklenebilir; pilot talebine göre spec aç — Deferred by: seyituludag0@gmail.com, 2026-12-12, v1 kapsamı nakit esası
- **B-2** — Geçmiş ay kapanış kilidi — Source: bootstrap 2026-12-12 (brief §9, U3) — Severity: Info
  — Recommendation: v1 serbest düzeltme + EventLog (BR-18); pilot geri bildirimiyle karar ver — Deferred by: seyituludag0@gmail.com, 2026-12-12, pilot verisi gerekli
- **B-3** — Gelir dışı hedef metrikleri (yeni iş sayısı, marj, tahsilat oranı) — Source: bootstrap 2026-12-12 (brief §9, U5) — Severity: Info
  — Recommendation: Target'ta `metric` alanı v1'de var (tek değer); metrikler v2 spec'i — Deferred by: seyituludag0@gmail.com, 2026-12-12, v1 kapsamı yalnız gelir
- **B-4** — Fiyatlama modeli (kurum başı sabit / kullanıcı başı) — Source: bootstrap 2026-12-12 (brief §9, U7) — Severity: Info
  — Recommendation: satış kararı; v1 mimarisini etkilemez, abonelik/ödeme modülü yok — Deferred by: seyituludag0@gmail.com, 2026-12-12, iş kararı
- **B-5** — KDV dahil (brüt) gösterim tercihi — Source: bootstrap 2026-12-12 (brief §9, U8) — Severity: Info
  — Recommendation: v1 yalnız KDV hariç (BR-14); kurum ayarı olarak gösterim katmanında eklenebilir — Deferred by: seyituludag0@gmail.com, 2026-12-12, v1 kapsamı
- **B-6** — KVKK: veri saklama süresi, aydınlatma metni, veri sahibi talepleri süreci — Source: bootstrap 2026-12-12 — Severity: Medium
  — Recommendation: pilot canlıya çıkmadan önce hukuk görüşüyle karar ver ve spec aç (hassas alan: Kişisel veri) — Deferred by: seyituludag0@gmail.com, 2026-12-12, hukuki karar
- **B-7** — Sızmış parola kontrolü (ör. HIBP k-anonymity) — Source: bootstrap 2026-12-12 — Severity: Low
  — Recommendation: kimlik spec'inde ya da hemen sonrasında ekle — Deferred by: seyituludag0@gmail.com, 2026-12-12, v1 temel güvenlik yeterli
- **B-8** — ANEW v2.0.0 `scripts/check` ve `scripts/doctor` macOS `/bin/sh` (bash 3.2.57) altında `$( )` içindeki `case` desenlerinde parse hatası veriyordu; yerelde `(desen)` biçimine çevrildi (selftest 806/806) — Source: bootstrap 2026-12-12 (R-13) — Severity: Medium
  — Recommendation: hatayı ANEW'e bildir; `/upgrade` sırasında bu iki dosyadaki yerel farkı upstream düzeltmesiyle karşılaştır, upstream düzelttiyse yerel farkı bırak — Deferred by: seyituludag0@gmail.com, 2026-12-12, upstream düzeltmesi bekleniyor
- **B-9** — `scripts/residue` macOS'ta launchd'nin başlattığı Spotlight süreçlerini (`mdworker_shared`) check'in kalıntısı sayıyor: full profil, repo dışına yazan adımlar (`dotnet list package`, `npm audit` önbellekleri) yüzünden RESIDUE FOUND veriyor; süreçler ~1 dk içinde kendiliğinden kapanıyor — Source: spec 0001, BUILD adım 7 (residue, 2026-12-12) — Severity: Low
  — Recommendation: ANEW'e bildir (B-8 ile birlikte): residue, parent'ı launchd olan bilinen işletim sistemi servislerini "not from check" saymalı ya da kısa bir bekleme sonrası yeniden ölçmeli — Deferred by: seyituludag0, 2026-12-12, OS kaynaklı; fast profil temiz, check'in kendi süreçleri temiz
- **B-10** — Fallback yetki politikası var, `AddAuthentication` yok: `/health` dışındaki her istek 401 yerine 500 döner ve log'a stack trace yazar — Source: spec 0001, review round 1 (src/Scorecard.Host/Program.cs:13) — Severity: Medium
  — Recommendation: minimal authentication kaydı (401 challenge) + `/baska-yol → 401` entegrasyon testi + Known trap satırı; kimlik spec'inin İLK kabul kriteri olsun — Deferred by: seyituludag0, 2026-12-12, triage: hepsi backlog'a, ship'e geç
- **B-11** — WCAG AA kontrastı: `#64748B` sayfa zemininde 4.34:1 (alt başlık, "Yükleniyor…"), kenar çubuğunda 3.75:1 (alt bilgi) — Source: spec 0001, review round 1 (web/src/theme.css:154,197,113; docs/design/tokens.md:12) — Severity: Medium
  — Recommendation: ikincil metin `#475569`, alt bilgi `#94A3B8`; tokens.md + theme.css + mockup yeni sürümü (ADR 0003, R-08) — Deferred by: seyituludag0, 2026-12-12, triage: hepsi backlog'a, ship'e geç
- **B-12** — Mimari test AC-9 Organizations'a sabit; ikinci modülün iç bağımlılığı check'i kırmaz — Source: spec 0001, review round 1 (tests/Scorecard.Architecture.Tests/ModuleBoundaryTests.cs:14-33) — Severity: Medium
  — Recommendation: kuralı tüm `Scorecard.*` modüllerine genelleştir; en geç ikinci modül spec'inde — Deferred by: seyituludag0, 2026-12-12, triage: hepsi backlog'a, ship'e geç
- **B-13** — Pasif menü öğelerinde `aria-disabled` `li` rolünde desteklenmiyor; "pasif" duyurulmayabilir — Source: spec 0001, review round 1 (web/src/shell/NavMenu.tsx:24) — Severity: Medium
  — Recommendation: VoiceOver/axe ile incele (investigate); duyurulmuyorsa disabled kontrol ya da gizli "kullanılamıyor" metni + Known trap — Deferred by: seyituludag0, 2026-12-12, triage: hepsi backlog'a, ship'e geç
- **B-14** — Bağlantı havuzunda kiracı sıfırlaması test edilmiyor (testler `Pooling=false`) — Source: spec 0001, review round 1 (tests/Scorecard.Host.IntegrationTests/PostgresFixture.cs:58) — Severity: Low
  — Recommendation: havuzlu bağlantıyla A → bağlamsız → B testi (hassas alan) — Deferred by: seyituludag0, 2026-12-12, triage: hepsi backlog'a, ship'e geç
- **B-15** — İzolasyonun 1. katmanı (EF global query filter) test edilmiyor — Source: spec 0001, review round 1 (src/Scorecard.Organizations/OrganizationsDbContext.cs:25) — Severity: Low
  — Recommendation: filtreli sorgu bağlam A'da yalnız A'yı döndürür testi (iki TenantContext ile) — Deferred by: seyituludag0, 2026-12-12, triage: hepsi backlog'a, ship'e geç
- **B-16** — `Server` başlığı testi TestServer'da hiçbir şey kanıtlamıyor; gerçek Kestrel `Server: Kestrel` gönderiyor — Source: spec 0001, review round 1 (tests/Scorecard.Host.IntegrationTests/HealthEndpointTests.cs:55) — Severity: Low
  — Recommendation: `AddServerHeader = false` + gerçek kanıt (testi zayıflatmadan) — Deferred by: seyituludag0, 2026-12-12, triage: hepsi backlog'a, ship'e geç
- **B-17** — Yerel geliştirme bağlantı dizgeleri/parolaları koda girmiş; docs/security.md Secrets kuralıyla çelişki (R-10) — Source: spec 0001, review round 1 (src/Scorecard.Host/appsettings.Development.json:3, compose.yaml:10, db/init/01-roles.sql:3-4, OrganizationsDesignTimeFactory.cs:13) — Severity: Low
  — Recommendation: docs/security.md'ye "yalnız compose.yaml yerel geliştirme kimlikleri istisnadır" satırı — Deferred by: seyituludag0, 2026-12-12, triage: hepsi backlog'a, ship'e geç
- **B-18** — Telefonda menü aç/kapa Karne ekranını yeniden mount ediyor (yeni `/health` isteği, "Yükleniyor…" yanıp sönmesi) — Source: spec 0001, review round 1 (web/src/shell/AppShell.tsx:63-70) — Severity: Low
  — Recommendation: içeriği mount'ta tut, menü açıkken `hidden` — Deferred by: seyituludag0, 2026-12-12, triage: hepsi backlog'a, ship'e geç
- **B-19** — Sağlık kontrolü sağlıksızlık nedenini log'a yazmıyor — Source: spec 0001, review round 1 (src/Scorecard.Organizations/OrganizationsModule.cs:53-60) — Severity: Low
  — Recommendation: `HealthCheckResult.Unhealthy(exception: ex)` — Deferred by: seyituludag0, 2026-12-12, triage: hepsi backlog'a, ship'e geç
- **B-20** — AC-4 güncelleme/silme testi yalnız `WHERE id = B` ile yazıyor; komuta özel gevşek bir RLS politikasını (SELECT kısıtlı, UPDATE/DELETE serbest) yakalamaz — QA kopyada probe ile gösterdi; mevcut migration güvenli — Source: spec 0001, VERIFY round 1 (tests/Scorecard.Host.IntegrationTests/TenantIsolationTests.cs:53-63) — Severity: Low
  — Recommendation: teste WHERE'siz `UPDATE organizations SET name = …` ve `DELETE FROM organizations` ekle, owner ile B'nin değişmediğini doğrula (hassas alan, ~4 satır) — Deferred by: seyituludag0, 2026-12-12, VERIFY triage
- **B-21** — E-posta doğrulama ve parola sıfırlama yok: başkasının e-postasıyla kurum açılabilir, parolasını unutan kullanıcıyı destek elle sıfırlar — Source: spec 0002, ANALYZE self-critique (2026-12-12) — Severity: Medium
  — Recommendation: e-posta gönderme altyapısı (haftalık karne e-postası) ile birlikte bir spec: kayıtta doğrulama bağlantısı, parola sıfırlama akışı — Deferred by: seyituludag0, 2026-12-12, e-posta altyapısı yok; spec 0002 bilinçli sınır
- **B-22** — Oran sınırı ters vekil (proxy) arkasında gerçek istemci IP'sini okumuyor — Source: spec 0002, ANALYZE self-critique (2026-12-12) — Severity: Low
  — Recommendation: dağıtım spec'inde forwarded-headers yapılandırması (yalnız güvenilen vekillerden) + oran sınırının gerçek IP'yi sayması — Deferred by: seyituludag0, 2026-12-12, dağıtım kapsamı dışında
- **B-23** — Kayıtsız e-posta kilidi bellekte: birden çok uygulama örneğinde paylaşılmaz, yeniden başlatmada sıfırlanır — Source: spec 0002, plan R-4 (src/Scorecard.Organizations/Identity/UnknownAccountLockout.cs) — Severity: Low
  — Recommendation: ikinci örnekten önce paylaşılan depoya (PostgreSQL tablosu ya da önbellek) taşı — Deferred by: seyituludag0, 2026-12-12, plan onayında kabul (v1 tek örnek)
- **B-24** — Girişte kayıtsız e-posta için parola hash'i hesaplanmıyor; yanıt süresi hesabın varlığını ele veriyor — Source: spec 0002, review round 1 (src/Scorecard.Organizations/Identity/AuthEndpoints.cs:95-105) — Severity: Low
  — Recommendation: kayıtsız dalda sabit bir hash'le sahte doğrulama (`PasswordHasher.VerifyHashedPassword`); B-21 (e-posta doğrulama) ile birlikte, kayıttaki kabul edilmiş sızıntı kapanırken — Deferred by: seyituludag0, 2026-12-12, bugünkü kabul edilmiş sızıntının ötesine geçmiyor
- **B-25** — Antiforgery uç nokta başına ekleniyor; durum değiştiren her isteği zorlayan merkezi bir mekanizma yok — Source: spec 0002, review round 1 (src/Scorecard.Organizations/Identity/AuthEndpoints.cs:29-31) — Severity: Info
  — Recommendation: durum değiştiren ilk iş uç noktasını getiren spec'te `/api` grubu için GET dışı isteklere varsayılan antiforgery + mimari test — Deferred by: seyituludag0, 2026-12-12, bugün başka durum değiştiren uç nokta yok
- **B-26** — Çıkış hatası mesajı temizlenmiyor: menü yeniden açılınca eski "Çıkış yapılamadı" uyarısı tekrar okunuyor, ikinci başarısız denemede metin değişmediği için duyurulmuyor — Source: spec 0002, review round 2 (web/src/App.tsx:31-37, web/src/shell/UserMenu.tsx:66-70) — Severity: Low
  — Recommendation: `signOut` başında, `await logout()` öncesinde `setLogoutFailed(false)` — Deferred by: seyituludag0, 2026-12-12, kriter dışı a11y düzeltmesi; hassas alanda ayrı fix round + review orantısız
