# ADR 0002 — İki katmanlı kiracı izolasyonu: EF Core filtresi + PostgreSQL RLS

- Status: Accepted
- Date: 2026-12-12

## Context
Ürün çok kiracılı bir SaaS'tır; brief "kurumlar arası tam izolasyon" ister ve kiracı izolasyonu
hassas bir alandır (`docs/domain.md`). Bir kurumun teklif, gelir veya müşteri verisinin başka bir
kuruma görünmesi ürünü bitirir. Tek bir uygulama katmanı filtresi, unutulan bir sorgu,
`IgnoreQueryFilters()` ya da ham SQL ile sessizce atlanabilir.

## Decision
Paylaşılan şema + her kiracı tablosunda `org_id` kullanıyoruz ve izolasyonu iki katmanda
uyguluyoruz: (1) EF Core global query filter `TenantContext`'ten `org_id` uygular; (2) PostgreSQL
Row-Level Security, bağlantı başına ayarlanan `app.org_id` oturum değişkeniyle aynı kuralı
veritabanında zorlar. Uygulama tablo sahibi olmayan bir rolle bağlanır, tablolarda `FORCE ROW LEVEL
SECURITY` açıktır; migration'lar ayrı bir rolle çalışır.

## Consequences
- Kazanılan: bir katmandaki hata tek başına veri sızdırmaz; RLS ham SQL'i de kapsar.
- Kazanılan: izolasyon, gerçek PostgreSQL'e karşı entegrasyon testleriyle kanıtlanabilir.
- Bedel: her bağlantıda oturum değişkeni ayarlanmalı (bağlantı havuzunda sıfırlama dahil); bu
  `Shared.Kernel`'de tek yerde yapılır.
- Bedel: testler SQLite/InMemory ile yapılamaz; Testcontainers ve container runtime gerekir.
- Bedel: kurumlar arası yönetim sorguları (destek, faturalama) RLS'i bilerek aşan ayrı bir rol ister.

## Alternatives considered
- **Yalnız EF global query filter:** daha basit, ama tek savunma hattı; ham SQL ve `IgnoreQueryFilters()` açık kalır.
- **Kiracı başına şema / veritabanı:** daha güçlü izolasyon, ama 5–100 kişilik KOBİ segmentinde
  migration ve işletim maliyeti orantısız.

## Revisit triggers
- Kurumsal müşteri sözleşmeyle fiziksel veri ayrımı isterse.
- RLS'in sorgu performansına etkisi karne < 2 sn hedefini tehdit ederse.
