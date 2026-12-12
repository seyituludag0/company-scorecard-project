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
