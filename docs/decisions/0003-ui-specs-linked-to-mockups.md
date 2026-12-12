# ADR 0003 — UI spec'leri onaylı bir mockup'a bağlanır

- Status: Accepted
- Date: 2026-12-12

## Context
Arayüzü olan her spec, "User experience" bölümünde ekran durumlarını yazıyla tarif ediyor. Yazı
tek başına görsel dili (yerleşim, renk, yoğunluk) taşımıyor ve brief'teki ekran örnekleri
(Alan Tanım Dokümanı v1.0, Ekran 1–3) ile tutarlılık her spec'te yeniden yorumlanıyordu. Proje
sahibi, spec 0001'den başlayarak her UI spec'inin brief'in görsel diline uygun bir mockup ile
ilişkilendirilmesini ve mockup'ların Claude artifact olarak gösterilmesini istedi. ANEW'in spec
şablonu tasarımın repoya kopyalanmasını yasaklıyor; sabit, sürümlü bir bağlantı istiyor.

## Decision
Arayüzü olan her spec'in "User experience" bölümü bir mockup'a bağlanır. Mockup, Claude artifact
olarak (Design canvas) hazırlanır; her ekran durumu bir artboard'dur (S-1, S-2, …) ve spec'teki
her durum bir artboard'a karşılık gelir. Spec, artifact bağlantısını ve onaylanan **sürüm
kimliğini** yazar; repoda mockup kopyası tutulmaz. Mockup spec ile aynı onay gate'inde onaylanır;
sonradan değişirse spec değişikliğidir (R-08) ve yeni sürüm kimliği yazılır. Görsel dil
`docs/design/tokens.md`'de tutulur; mockup'lar ve `web/src/theme.css` ondan beslenir.

## Consequences
- Kazanılan: her UI spec'i onaylanmış, sürümü sabit bir görsel referansa karşı doğrulanır;
  VERIFY ekran görüntüleri artboard'larla yan yana karşılaştırılır.
- Kazanılan: görsel dil tek kaynakta (tokens.md); ekranlar arası tutarlılık korunur.
- Bedel: her UI spec'inde ANALYZE bir mockup üretir; onay gate'i biraz uzar.
- Bedel: mockup repoda değil, Claude artifact'ta durur; erişim artifact paylaşımına bağlıdır
  (artifact'lar özeldir, ekip üyeleri için paylaşılmalıdır).

## Alternatives considered
- **Mockup HTML'ini repoda tutmak:** sürümlenir ama ANEW'in "tasarım repoda kopyalanmaz"
  kuralını (spec şablonu, docs/testing.md Evidence policy) çiğner; bootstrap R-10 kararıyla reddedildi.
- **Yalnız yazılı UX tarifi:** görsel tutarlılığı her spec'te yeniden yoruma açar.

## Revisit triggers
- Ekip bir tasarım aracına (Figma vb.) geçerse.
- Artifact paylaşımı ekip için yetersiz kalırsa.
