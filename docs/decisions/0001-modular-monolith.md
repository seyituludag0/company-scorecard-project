# ADR 0001 — Modüler monolit

- Status: Accepted
- Date: 2026-12-12

## Context
Şirket Karnesi'nin değeri tek bir zincirden gelir: teklif kazanılır → iş açılır → gelir planı
oluşur → tahsilat → hedef gerçekleşmesi. Zincirin halkaları aynı işlemde tutarlı kalmalıdır
(BR-5, BR-7). Yük küçüktür: kurum başına ≤10 kullanıcı, ≤2.000 teklif/yıl, karne < 2 sn.
Ekip küçüktür ve hedef 4 haftalık bir pilottur.

## Decision
Tek deploy edilen bir ASP.NET Core (.NET 10) modüler monolit kuruyoruz: modüller
(`docs/architecture.md`) tek süreçte, tek PostgreSQL veritabanında çalışır ve birbirleriyle yalnız
`<Modül>.Contracts` üzerinden konuşur. Sınırlar NetArchTest mimari testleriyle `scripts/check`'te zorlanır.

## Consequences
- Kazanılan: zincir tek transaction'da tutarlı; tek deploy, tek gözlem noktası; düşük işletim maliyeti.
- Kazanılan: sınırlar testle korunduğu için bir modül ileride ayrıştırılabilir.
- Bedel: modüller aynı veritabanını paylaşır; şema sahipliği disiplini (bir modül başkasının
  tablolarına dokunmaz) yalnız mimari testlerle korunur.
- Bedel: bir modüldeki ağır yük tüm süreci etkiler; ölçeklenme yalnız dikey veya tüm uygulama kopyasıyla.

## Alternatives considered
- **Mikroservisler:** zincir dağıtık transaction ya da saga gerektirirdi; bu yükte yalnız işletim
  maliyeti getirir.
- **Katmanlı, modülsüz monolit:** başlangıçta daha hızlı, ama sınırlar zamanla aşınır ve test edilemez.

## Revisit triggers
- Bir modülün ölçeklenme ihtiyacı diğerlerinden belirgin biçimde ayrışırsa.
- Kurum başına yük hedefin 10 katını aşarsa ya da karne < 2 sn hedefi tutmazsa.
- v2 entegrasyonları (Paraşüt/Logo, public API) bağımsız deploy döngüsü gerektirirse.
