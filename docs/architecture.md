# Architecture

> Kararlaştırılan mimari (bootstrap 2026-12-12). Ajanlar plan yapmadan önce bu dosyayı okur.

## System overview
Şirket Karnesi tek deploy edilen bir **modüler monolittir**: ASP.NET Core (.NET 10) Web API +
React SPA, tek PostgreSQL veritabanı, çok kiracılı SaaS. Modüller aynı süreçte çalışır, birbirleriyle
yalnız `Contracts` arayüzleri üzerinden konuşur; zincir (teklif → iş → plan → tahsilat → hedef)
tek transaction'da tutarlı kalır. Gerekçe: kurum başına ≤10 kullanıcı ve ≤2.000 teklif/yıl için
servis ayrımı yalnız maliyettir (ADR 0001). Kiracı izolasyonu iki katmanlıdır: EF Core global
query filter + PostgreSQL Row-Level Security (ADR 0002). Kullanıcılar, kiracı RLS'inin dışında ayrı
`identity` şemasında ve yalnız `scorecard_identity` rolünün erişebildiği tablolarda durur (ADR 0004).

Depo düzeni: `src/` (backend modülleri + host), `tests/` (backend testleri), `web/` (React SPA).
SPA, API ile aynı origin'den sunulur.

## Modules / components and ownership

| Module | Single responsibility | Owns |
|---|---|---|
| `Organizations` | Kiracı, kullanıcı, rol, kimlik doğrulama (kayıt, giriş, çıkış, oturum), kurum ayarları, gider kategorileri | Organization, User (`identity` şeması) |
| `Customers` | Müşteri kartı | Customer |
| `Quotes` | Teklif yaşam döngüsü, revizyon zinciri, kazanma oranı | Quote, QuoteRevision |
| `Jobs` | İş, dağıtım şablonları, gelir planı satırları, tahsilat | Job, RevenueLine |
| `Expenses` | Gider, tekrar kuralı, gider projeksiyonu | Expense |
| `Targets` | Hedef, hedef tarihçesi, roll-up | Target |
| `Scorecard` | Karne hesapları (salt okuma) | — |
| `Imports` | Excel içe aktarım; diğer modüllerin `Contracts`'ı üzerinden yazar | — |
| `Notifications` | Haftalık karne e-postası (zamanlanmış hosted service) | — |
| `Shared.Kernel` | `Money`, `Period`, `TenantContext`, EventLog yazımı, saat (`TimeProvider`) | EventLog |
| `Host` | Composition root: DI, auth, middleware, SPA sunumu | — |
| `web` | React SPA: 5 ekran | — |

Her backend modülü: `<Modül>` (domain + uygulama + altyapı, `internal`) ve `<Modül>.Contracts`
(public arayüz ve DTO'lar).

## Communication rules
- Modüller arası: yalnız `<Modül>.Contracts` üzerinden **senkron, süreç içi çağrı**, çağıranın
  transaction'ı içinde. v1'de message bus / outbox yok.
- `Quotes` → `Jobs`: yalnız "teklif kazanıldı" çağrısı (BR-5). Ters yönde yazma yok.
- `Scorecard`, `Imports`, `Notifications` başka modüllerin verisini yalnız `Contracts` sorguları ile okur.
- Frontend ↔ backend: yalnız HTTP JSON API; frontend tipleri OpenAPI'den üretilir.
- Kiracı bağlamı (`TenantContext`) yalnız kimliği doğrulanmış oturumdan gelir; istek gövdesinden veya URL'den alınmaz.

## Forbidden dependencies (make them testable)
Mimari testler (ArchUnitNET, `tests/Scorecard.Architecture.Tests`) her birini doğrular — spec 0001 kural 1 ve 5'i kurdu; diğerleri ilgili modül/özellik spec'iyle eklenir:
1. Bir modül başka bir modülün `<Modül>` derlemesine bağımlı olamaz; yalnız `<Modül>.Contracts`'a.
2. Bir modül başka bir modülün DbContext'ine veya tablolarına erişemez.
3. `Jobs` → `Quotes` bağımlılığı yoktur (yalnız `Quotes` → `Jobs.Contracts`).
4. `Scorecard` hiçbir modülün yazma arayüzünü çağırmaz.
5. Domain tipleri `Microsoft.AspNetCore.*` ve `Microsoft.EntityFrameworkCore.*`'a bağımlı olamaz.
6. `IgnoreQueryFilters()` ve ham SQL yalnız `Shared.Kernel` içinde kullanılır.
7. Her endpoint bir yetki policy'si taşır (fallback policy: kimliği doğrulanmış + reddet).
8. `web/` backend kaynak koduna erişmez; yalnız üretilmiş API istemcisini kullanır.

## Deliberately out of scope
- Mikroservisler, message bus, event sourcing.
- Muhasebe entegrasyonu (Paraşüt/Logo — v2), public API (v2), SSO (v2).
- Çoklu para birimi, senaryo projeksiyonu (v3).
- On-prem kurulum.
- Mobilde giriş ekranları (v1'de yalnız karne responsive).
