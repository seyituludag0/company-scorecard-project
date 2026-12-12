# ADR 0004 — Kimlik deposu ayrı şemada ve rolde; oturum çerezi, damga ile iptal

- Status: Accepted
- Date: 2026-12-12

## Context
Giriş, kullanıcıyı kurumu bilinmeden e-postayla bulmalıdır; oysa kiracı verisi RLS ile yalnız
kiracı bağlamında görünür (ADR 0002). Kayıt ise kurumu ve Şirket Sahibi'ni tek işlemde
oluşturmalıdır (spec 0002, AC-1). Çıkış, oturumu sunucuda geçersiz kılmalıdır (AC-8). Bunlar kiracı
izolasyonu, kimlik ve KVKK hassas alanlarına dokunur.

## Decision
Kullanıcılar ASP.NET Core Identity ile ayrı `identity` şemasında tutulur; bu şemaya yalnız
`scorecard_identity` veritabanı rolü erişir, `scorecard_app` erişemez. Kayıt tek bir
`scorecard_identity` bağlantısında ve transaction'da kurum satırını (RLS altında, `app.org_id` = yeni
kurum) ve kullanıcıyı yazar; bu rolün `organizations` üzerinde yalnız SELECT/INSERT yetkisi vardır.
Oturum HttpOnly + Secure + SameSite=Lax bir çerezdir (8 saat kayan; "Beni hatırla" 14 gün mutlak);
güvenlik damgası her istekte doğrulanır ve çıkışta yenilenir. Kiracı bağlamı oturumdaki `org_id`
talebinden kurulur.

## Consequences
- Kazanılan: uygulama rolü hiçbir kullanıcı kaydını okuyamaz; RLS'i atlayan tek yol, yalnız kimlik
  uç noktalarının kullandığı ayrı bir roldür.
- Kazanılan: çıkış eski çerezleri anında geçersiz kılar; e-posta tekilliği veritabanı indeksiyle garanti.
- Bedel: çıkış, kullanıcının **tüm cihazlardaki** oturumlarını kapatır (plan 0002, R-3).
- Bedel: her kimlikli istek kullanıcı tablosunu bir kez okur (damga doğrulaması).
- Bedel: Identity'nin hesap kilidi sistem saatini kullanır; kayıtsız e-posta kilidi bellektedir
  (tek örnek; plan 0002, R-4).
- Bedel: iki bağlantı dizgesi ve üç veritabanı rolü işletilir; migration sırası: önce Organizations, sonra Identity.

## Alternatives considered
- **Kullanıcılar `public` şemasında RLS ile:** girişte kiracı bilinmediği için RLS'i bilerek aşan bir politika gerekirdi; aynı yetki daha görünmez bir yerde dururdu.
- **Sunucu tarafı oturum deposu:** oturum başına çıkış sağlar, ama v1 için ek depo ve kod; damga yeterli.
- **Token (JWT) tabanlı oturum:** SPA ve API aynı origin'de; çerez XSS'e karşı daha güvenli ve iptali kolay.

## Revisit triggers
- Birden çok uygulama örneği (kayıtsız e-posta kilidi paylaşılan depoya taşınır).
- Oturum başına çıkış veya "tüm cihazlardan çıkış" ayrımı istenirse.
- SSO / Google-Microsoft girişi (spec 0004) harici şemaları eklediğinde.
