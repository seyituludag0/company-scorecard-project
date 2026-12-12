# Design tokens — görsel dil

> Kaynak: Alan Tanım Dokümanı v1.0, Ekran 1–3 (`sirket-karnesi-domain-brief.pdf` s. 3–4).
> Mockup'lar (ADR 0003) ve `web/src/theme.css` bu tablodan beslenir; bir değer değişirse üçü birlikte değişir.

## Renkler
| Token | Değer | Kullanım |
|---|---|---|
| `--color-sidebar` | `#0F172A` | Kenar çubuğu, telefon üst barı, birincil kahraman kart zemini |
| `--color-sidebar-border` | `#1E293B` | Kenar çubuğu ayraçları |
| `--color-sidebar-text` | `#CBD5E1` | Kenar çubuğu metni |
| `--color-sidebar-muted` | `#64748B` | Pasif menü öğesi, alt bilgi |
| `--color-accent` | `#2563EB` | Etkin menü öğesi, birincil eylem, gerçekleşme serisi, ilerleme |
| `--color-accent-soft` | `#EFF6FF` | Vurgu ikon zemini |
| `--color-brand-accent` | `#3B82F6` | Logodaki "KARNESİ" |
| `--color-page` | `#F1F5F9` | Sayfa zemini |
| `--color-surface` | `#FFFFFF` | Kart / panel zemini |
| `--color-border` | `#E2E8F0` | Kart / panel kenarlığı, ayraçlar |
| `--color-text` | `#0F172A` | Ana metin |
| `--color-text-muted` | `#64748B` | İkincil metin, alt başlık |
| `--color-danger-*` | `#FEF2F2` / `#FECACA` / `#991B1B` / `#DC2626` | Hata paneli, GECİKTİ rozeti |
| `--color-danger-field` / `-field-text` | `#DC2626` / `#B91C1C` | Hatalı alan kenarlığı ve alan hata metni |
| `--color-warning-bg` / `-border` / `-text` | `#FFFBEB` / `#FDE68A` / `#92400E` | Uyarı paneli (geçici kilit, oran sınırı) |
| `--color-text-secondary` | `#475569` | İkincil metin — açık zeminde AA (spec 0002 ekranları; B-11) |
| `--color-control-border` | `#CBD5E1` | Form alanı kenarlığı |

Durum rozetleri (brief Ekran 2–3, ilgili spec'lerde kullanılacak): TASLAK gri, GÖNDERİLDİ mavi,
REVİZYONDA amber, KAZANILDI / TAHSİL EDİLDİ yeşil, KAYBEDİLDİ / GECİKTİ kırmızı, BEKLİYOR açık mavi.

## Tipografi
- Yazı ailesi: Inter, yoksa sistem sans-serif.
- Sayfa başlığı 22 px / 700 (telefonda 20 px); panel başlığı 16 px / 600; gövde 13 px; ikincil 12 px; etiket 10–11 px büyük harf.
- Kahraman sayılar (ilgili spec'te): 24–28 px / 700.

## Boşluk ve biçim
- Kenar çubuğu 220 px; üst bar 56 px; içerik dolgusu 28 px (telefonda 16 px); en fazla 1100 px içerik genişliği.
- Kart köşesi 8 px, kontrol köşesi 6 px; kartlar 1 px kenarlık, gölge yok.
- Telefon kırılımı: 768 px altı (spec 0001).

## Erişilebilirlik
- Etkin metin/zemin çiftleri WCAG 2.1 AA kontrastını sağlar; pasif öğeler muaftır.
- Hareket: `prefers-reduced-motion` ve test derlemesinde animasyon kapalı (docs/testing.md, Determinism).
