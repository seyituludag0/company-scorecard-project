# Security

> Ajanların her planda ve review'da uyduğu temel kurallar (bootstrap 2026-12-12).
> Hassas alanlar: kiracı izolasyonu, kimlik ve yetkilendirme, kişisel veri (`docs/domain.md`).

## Secrets
- Secrets never enter the repo, specs, prompts, or chat. `.env` is gitignored; provide `.env.example`.
- Agents never print secret values, even when debugging.
- Yerelde .NET user-secrets, ortamlarda ortam değişkenleri. Bağlantı dizgeleri ve OIDC client secret'ları koda girmez.

## Input & output
- Doğrulama API sınırında; domain tipleri geçersiz durumda oluşturulamaz.
- **Excel içe aktarım:** yalnız `.xlsx`, en fazla 5 MB ve 5.000 satır; formüller değer olarak okunur,
  makro/dış bağlantı çalıştırılmaz; satır bazında hata raporu; hepsi-ya-hiç (tek transaction).
- Excel/CSV dışa aktarımda formula injection'a karşı `= + - @` ile başlayan hücreler escape edilir.
- React escape'i varsayılan; `dangerouslySetInnerHTML` yasak (ESLint).
- Hata yanıtları `docs/conventions.md` Error handling'e uyar: başka kurumun kaydı → 404; stack
  trace, SQL ve iç bilgi sızmaz.
- **KVKK:** loglarda e-posta, parola, müşteri iletişim bilgisi yazılmaz (structured logging + maskeleme).
  Kurum silindiğinde kurumun tüm verisi silinir.

## AuthN / AuthZ
- **Kimlik doğrulama:** ASP.NET Core Identity ile e-posta + parola (Identity varsayılan hash, en az
  10 karakter) ve Google / Microsoft (OIDC). SSO v2.
- **Oturum:** HttpOnly + Secure + SameSite=Lax cookie; token localStorage'a konmaz. SPA ve API aynı
  origin — CORS kapalı; durum değiştiren isteklerde antiforgery token.
- Girişte rate limit ve başarısız denemelerde hesap kilitleme.
- **Varsayılan red:** her endpoint açık bir policy taşır; fallback policy kimliği doğrulanmamışı
  reddeder (mimari test, `docs/architecture.md`).
- **Kiracı bağlamı** yalnız oturumdan gelir; URL'den veya gövdeden alınan `org_id` yok sayılır.
- **Kimlik deposu (ADR 0004):** kullanıcılar `identity` şemasında; yalnız `scorecard_identity` rolü erişir,
  `scorecard_app` erişemez. Bağlantılar: `ConnectionStrings:Scorecard` (uygulama), `ConnectionStrings:Identity` (kimlik).
- **Oturum ayrıntıları (spec 0002):** 8 saat kayan, "Beni hatırla" 14 gün mutlak; güvenlik damgası her
  istekte doğrulanır, çıkışta yenilenir (tüm cihazlar kapanır). Kimliksiz istek 401, yetkisiz 403;
  yönlendirme yok. Giriş/kayıt IP başına dakikada 10 deneme; 5 başarısız denemede 15 dk kilit (kayıtsız
  e-postalar dahil, aynı yanıt). Durum değiştiren istekler `X-XSRF-TOKEN` başlığı taşır.
- **Rol matrisi** (yetki sunucuda zorlanır; UI'daki gizleme kolaylıktır, güvenlik değildir):

| İşlem | Sahip | Satış | Finans | Görüntüleyici |
|---|---|---|---|---|
| Karne ve tüm listeleri görme | ✓ | ✓ | ✓ | ✓ |
| Müşteri ve teklif yönetimi | ✓ | ✓ | — | — |
| İş açma (teklifsiz), gelir planı, tahsilat, gider | ✓ | — | ✓ | — |
| Hedef koyma / değiştirme | ✓ | — | — | — |
| Kullanıcı, rol, kurum ayarları | ✓ | — | — | — |
| Excel içe aktarım | ✓ | müşteri + teklif | gider | — |

Teklifi KAZANILDI yapan Satış kullanıcısı, BR-5 gereği aynı işlemde İş'i de açar.

## Dependencies
- Yeni NuGet/npm paketi plan aşamasında gerekçesiyle önerilir; plan onayıyla kabul edilir.
- Lisans: MIT, Apache-2.0, BSD, ISC, PostgreSQL License (Npgsql; A-1, plan 0001). GPL/AGPL ve ticari lisanslı paket yasak.
- Son 12 ayda bakım görmüş olmalı.
- Bilinen açık: `dotnet list package --vulnerable --include-transitive` ve `npm audit --audit-level=high`
  check'in full profilinde çalışır; yüksek/kritik bulgu check'i kırar.

## Review lens
Security is a mandatory dimension of every independent review (see `prompts/review.md`), not a
separate afterthought phase.
