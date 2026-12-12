# Spec 0002 — Kimlik ve giriş: kurum kaydı, giriş/çıkış, oturum

- Status: In progress
- Mode: lite
- Plan: `specs/plans/0002-plan.md`
- Self-critique: done

## Intent
Şirket sahibi kendi kurumunu Şirket Karnesi'nde açabilmeli, kendisi ve ileride ekibi e-posta ve
parolayla güvenle girebilmeli; her kullanıcı yalnız kendi kurumunun verisini görmeli. Başarı:
bir KOBİ dakikalar içinde kurumunu kaydeder, Şirket Sahibi olarak boş karnesine ulaşır; giriş,
çıkış ve oturum süresi beklendiği gibi çalışır; kimliksiz bir istek kontrollü biçimde reddedilir
(bugün 500 dönüyor — B-10). Bilinçli olarak YOK: kullanıcı daveti ve rol yönetimi (spec 0003),
Google/Microsoft ile giriş (spec 0004), e-posta doğrulama ve parola sıfırlama (e-posta altyapısıyla
gelir), bir kullanıcının birden çok kuruma üyeliği.

## Requirements
- R-1 Kimliği olmayan biri ad, kurum adı, e-posta ve parolayla kurumunu kaydedebilir; kurum ve onun Şirket Sahibi kullanıcısı birlikte oluşur ve kullanıcı oturum açmış olur.
- R-2 E-posta sistem genelinde tekildir (büyük/küçük harf ve baştaki/sondaki boşluk fark etmez); bir kullanıcı tek bir kuruma aittir.
- R-3 Kayıtlı kullanıcı e-posta ve parolayla giriş yapar; başarısız girişte mesaj, e-postanın kayıtlı olup olmadığını belli etmez.
- R-4 Tekrarlanan başarısız girişler hesabı geçici olarak durdurur; aşırı deneme oranı sınırlanır.
- R-5 Oturum hareketsizlikle sona erer; kullanıcı isterse daha uzun süre hatırlanır. Kullanıcı çıkış yapabilir.
- R-6 Kimliği doğrulanmamış istekler kontrollü biçimde reddedilir; arayüz kimliksiz kullanıcıya giriş ekranını gösterir.
- R-7 Her istekte kiracı bağlamı yalnız oturumdaki kullanıcının kurumundan gelir; istek içinde gönderilen başka bir kurum kimliği yok sayılır.
- R-8 Arayüz oturumdaki kullanıcının adını, rolünü ve kurumunu gösterir.
- R-9 Parolalar ve e-postalar loglara yazılmaz (KVKK).

## User experience
- Flow:
  - Kayıt: Giriş ekranı → "Kurumunuzu kaydedin" → Kayıt formu (S-4) → "Kurumu oluştur" → Karne (S-5'teki üst bar, menü kapalı).
  - Giriş: uygulama adresi → oturum yoksa Giriş (S-1) → "Giriş yap" → Karne. Hatalı bilgi → S-2. Kilitli → S-3.
  - Çıkış: masaüstünde üst bardaki kullanıcı alanı → menü (S-5) → "Çıkış yap" → Giriş; telefonda menü düğmesi → menü (S-6) → "Çıkış yap" → Giriş.
  - Oturum açıkken giriş veya kayıt adresine gidilirse Karne gösterilir.
- States:
  - Giriş: boş (S-1), gönderiliyor (düğme pasif + "Giriş yapılıyor…"), hatalı bilgi (S-2), geçici kilit (S-3), oran sınırı (S-3 düzeninde: "Çok fazla deneme. Lütfen biraz sonra tekrar deneyin."), sunucuya ulaşılamıyor (S-2 düzeninde: "Sunucuya ulaşılamıyor. Bağlantınızı kontrol edip tekrar deneyin.").
  - Kayıt: boş, alan hataları (S-4), e-posta kullanılamıyor (alan hatası: "Bu e-posta ile kayıt yapılamıyor."), gönderiliyor, oran sınırı, sunucuya ulaşılamıyor.
  - Karne kabuğu: kullanıcı alanı kapalı / menü açık (S-5); telefonda menü açık (S-6).
  - Yetkisiz: kimliksiz kullanıcı hiçbir ekranı göremez → Giriş (S-1).
- Design reference: **Mockup canvas** https://claude.ai/artifact/UZrH5jhyR1rLDUiDk54c2s — onaylanan
  sürüm `1797074107-fd0b` (2026-12-12). Artboard'lar: S-1 Giriş, S-2 Giriş hatalı, S-3 Hesap
  geçici olarak kilitli, S-4 Kurum kaydı alan hataları, S-5 Karne kullanıcı menüsü açık, S-6 Telefon
  menüsü kullanıcı ve Çıkış. Görsel dil `docs/design/tokens.md` (ADR 0003); uyarı (amber) renkleri
  bu spec ile tokens.md'ye eklenir. Giriş ve kayıt ekranları masaüstü önceliklidir; telefonda
  kullanılabilir kalır ama ayrı mockup yoktur (brief §7).
- Accessibility: her alanın görünür etiketi var ve alana bağlı; alan hataları alanla
  ilişkilendirilir ve ekran okuyucuya duyurulur; form hatası/kilit mesajı uyarı olarak duyurulur;
  ilk hatalı alana odak gider; parola alanı parola yöneticisiyle uyumlu (`autocomplete`);
  kullanıcı menüsü klavyeyle açılır, Escape ile kapanır, açık/kapalı durumunu duyurur; yeni
  ekranlardaki metinler WCAG 2.1 AA kontrastını sağlar.

## Constraints & out of scope
- Sensitive area: Kimlik ve yetkilendirme
- Sensitive area: Kiracı izolasyonu
- Sensitive area: Kişisel veri (KVKK)
- Güvenlik kuralları `docs/security.md` (AuthN/AuthZ, Input & output): Identity varsayılan parola
  hash'i; HttpOnly + Secure + SameSite=Lax çerez, token tarayıcı depolamasına konmaz; durum
  değiştiren isteklerde antiforgery; uygulama ve API aynı adresten sunulur (plan 0001 R-7 burada
  kapanır); başka kurumun kaydı → 404.
- Parola: en az 10, en fazla 128 karakter; başka kural yok. Ad ve kurum adı: boş olamaz, en fazla 200 karakter, baştaki/sondaki boşluk kırpılır. Kurum adı tekil değildir.
- Kilit: aynı e-postayla art arda 5 başarısız giriş → 15 dakika; kayıtlı olmayan e-postalar için de
  aynı mesaj ve süre (hesabın varlığı sızmaz); başarılı giriş sayacı sıfırlar.
- Oran sınırı: aynı IP'den giriş ve kayıt için toplam dakikada en fazla 10 deneme.
- Oturum: 8 saat hareketsizlikte biter, her istekte uzar; "Beni hatırla" ile girişten itibaren mutlak 14 gün (uzamaz).
- Bilinçli riskler (self-critique, kabul edildi):
  - Kilit e-postaya bağlıdır; biri başkasının hesabını 15 dakika durdurabilir. Oran sınırı bunu yavaşlatır; IP'ye bağlı kilit dağıtık denemeye karşı korumasızdır.
  - E-posta doğrulanmadığı için biri başkasının e-postasıyla kurum açabilir; o e-posta sahibi sonra kayıt olamaz. Doğrulama e-posta altyapısıyla gelir (backlog).
  - Kayıttaki "Bu e-posta ile kayıt yapılamıyor." mesajı e-postanın kayıtlı olduğunu ima eder; doğrulama e-postası olmadan kaçınılmaz, oran sınırı toplu taramayı yavaşlatır.
  - Oran sınırı bağlantının IP'sini sayar; ters vekil (proxy) arkasında gerçek IP'nin okunması dağıtım işiyle gelir (backlog).
- Rol: kayıt olan kullanıcı Şirket Sahibi'dir. Rol matrisinin uygulanması spec 0003'te.
- E-posta doğrulama ve parola sıfırlama yok: pilotta parolasını unutan kullanıcıyı destek elle
  sıfırlar — bilinçli sınır, backlog'a yazılır.
- OUT OF SCOPE: davet ve kullanıcı/rol yönetimi (0003), Google/Microsoft girişi (0004), SSO (v2),
  e-posta doğrulama, parola sıfırlama/değiştirme, çoklu kurum üyeliği, hesap/kurum silme (B-6),
  sızmış parola kontrolü (B-7), çok faktörlü doğrulama.
- Split: proposed — 0002 / 0003 / 0004 (clarify Q1, seyituludag0); bu spec 12 kriter — kept as one — seyituludag0, oturum, kiracı bağlamı ve kimliksiz red birlikte kanıtlanmadan dilim çalışmaz.

## Acceptance criteria
- [ ] AC-1 — Geçerli ad, kurum adı, e-posta ve parolayla kayıt kurumu ve Şirket Sahibi kullanıcısını tek işlemde oluşturur, kullanıcı oturum açmış olarak Karne'ye gelir; işlemin herhangi bir adımı başarısız olursa ne kurum ne kullanıcı oluşur.
- [ ] AC-2 — Kayıtta boş ad / kurum adı / e-posta, geçersiz e-posta biçimi, 10'dan kısa veya 128'den uzun parola, 200'den uzun ad veya kurum adı alan bazında hata gösterir (S-4) ve hiçbir kayıt oluşturmaz.
- [ ] AC-3 — Kayıtlı bir e-posta (büyük/küçük harf ve boşluk farkı dahil, Türkçe `I/ı/İ/i` karakterleri doğru karşılaştırılarak) ile kayıt denenirse kurum oluşmaz ve "Bu e-posta ile kayıt yapılamıyor." gösterilir; aynı e-postayla eşzamanlı iki kayıttan yalnız biri başarılı olur.
- [ ] AC-4 — Doğru e-posta ve parolayla giriş Karne'yi açar; yanlış parola ve kayıtlı olmayan e-posta aynı yanıtı ve aynı mesajı ("E-posta veya parola hatalı.", S-2) üretir.
- [ ] AC-5 — Aynı e-postayla art arda 5 başarısız girişten sonra 15 dakika boyunca doğru parola da reddedilir ve S-3 mesajı gösterilir; kayıtlı olmayan e-posta için de aynı davranış görülür; 15 dakika sonra giriş yapılabilir; başarılı giriş sayacı sıfırlar.
- [ ] AC-6 — Aynı IP'den dakikada 10'dan fazla giriş/kayıt denemesi reddedilir ve oran sınırı mesajı gösterilir; bir dakika sonra deneme yeniden kabul edilir.
- [ ] AC-7 — Oturum 8 saat hareketsizlikten sonra geçersizdir ve her istekte uzar; "Beni hatırla" seçilirse girişten itibaren 14 gün geçerlidir ve uzamaz; oturum çerezi betiklerden okunamaz, yalnız güvenli bağlantıda gönderilir ve başka sitelerden gelen durum değiştiren isteklerde kabul edilmez.
- [ ] AC-8 — Çıkış (S-5 masaüstü menüsü, S-6 telefon menüsü) oturumu sunucuda sonlandırır ve Giriş'i gösterir; çıkıştan önceki oturum çereziyle yapılan istek kimliksiz sayılır.
- [ ] AC-9 — Kimliksiz bir istek, korumalı uç noktalarda ve tanımsız yollarda 401 ve ayrıntısız hata gövdesi döner (500 değil; logda stack trace yok — B-10); sağlık uç noktası anonim kalır; arayüz kimliksiz kullanıcıya Giriş'i, oturum açıkken giriş/kayıt adresinde Karne'yi gösterir.
- [ ] AC-10 — Her istekte kiracı bağlamı oturumdaki kullanıcının kurumudur; istek URL'sinde, sorgusunda veya gövdesinde başka bir kurum kimliği gönderilse bile yok sayılır; A kurumunun kullanıcısı B kurumunun kurum kaydını okuyamaz (404).
- [ ] AC-11 — Üst bar kullanıcının adını, Türkçe rol adını ve baş harflerinden avatarı gösterir; menü e-postayı ve "Çıkış yap"ı içerir, klavyeyle açılır, Escape ile kapanır ve açık/kapalı durumunu duyurur (S-5); telefonda menü kullanıcı adını, rolünü, kurumunu ve "Çıkış yap"ı gösterir (S-6).
- [ ] AC-12 — Kayıt, giriş, kilit ve çıkış akışlarında üretilen loglarda parola ve e-posta metni bulunmaz.

## Definition of Done
- [ ] Every acceptance criterion mapped to proof (test or reproducible observation)
- [ ] `scripts/check` green
- [ ] Independent review done; real findings fixed, noise rejected with written rationale, deferred ones in `specs/backlog.md`
- [ ] Docs / ADRs updated if behavior or architecture changed
- [ ] Spec moved to `specs/done/` (it becomes immutable there)

## Scorecard (fill at ship — honest numbers make the process improvable)
| Metric | Value |
|---|---|
| Spec revisions | |
| Fix rounds | |
| Review findings: real / noise / deferred | |
| Regressions introduced | |
| Bugs escaped to production | |
