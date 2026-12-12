# Domain

> Ortak dil: iş, insanlar ve ajanlar aynı kelimeyi aynı anlamda kullanır. Kaynak: Alan Tanım
> Dokümanı v1.0 (`sirket-karnesi-domain-brief.pdf`) + bootstrap kararları (2026-12-12).

## Ürün
Şirket Karnesi (Company Scorecard), 5–100 kişilik KOBİ'ler için sektör bağımsız, çok kiracılı bir
SaaS yönetim karnesidir: **Teklif → İş → Gelir Planı → Tahsilat → Hedef** zincirini tek yerde tutar.
Kurucu ilke: hedef gerçekleşmesi elle girilmez, zincirden akar; kullanıcıya çift veri girişi
yaptıran her tasarım reddedilir. Ürün bir CRM değildir (iletişim geçmişi, aktivite, pazarlama yok)
ve bir muhasebe programı değildir (fatura, KDV, resmi defter yok).

- **Personalar:** Şirket Sahibi / GM (karneyi okur, hedef koyar) · Satış Sorumlusu (teklif hattı)
  · Finans / Operasyon (gelir planı, tahsilat, gider) · Görüntüleyici (salt okunur).
- **v1 kapsamı:** 5 ekran (Karne, Teklif Hattı, İşler ve Gelir, Giderler, Hedefler), zincirin
  tamamı, Excel'den içe aktarım (müşteri, açık teklif, gider — zorunlu), 4 rol, haftalık karne
  e-postası. Kapsam dışı: muhasebe entegrasyonu, çoklu para birimi, teklif PDF, aktivite takibi, API.
- **v1 başarı ölçütü:** pilot şirkette 4 hafta canlı kullanım; tekliflerin ≥%80'i sistemde; aylık
  kapanış ≤30 dk; GM karneyi haftada ≥2 kez açıyor; "hedefin neresindeyiz" Excel'siz cevaplanıyor.
- **Performans hedefi v1:** kurum başına ≤10 kullanıcı, ≤2.000 teklif/yıl; karne < 2 sn.

## Ubiquitous language

| Terim | Kod adı | Anlam | Karıştırılmasın |
|---|---|---|---|
| Kurum | `Organization` | Kiracı. Tek para birimi, mali yıl başlangıcı, saat dilimi, gider kategorileri | Müşteri ile |
| Kullanıcı / Rol | `User` / `Role` | Kurum üyesi; rol: `Owner` (Sahip), `Sales` (Satış), `Finance` (Finans), `Viewer` (Görüntüleyici) | — |
| Müşteri | `Customer` | Hafif kart: unvan, iletişim, etiketler. Teklif ve işlerin bağlandığı çapa | CRM kaydı değildir |
| Teklif | `Quote` | `TKF-YYYY-NNN` kimlikli, sürümlü teklif | — |
| Revizyon | `QuoteRevision` | Aynı teklifin sürüm zinciri halkası (R0, R1, …); yalnız eklenir | Ayrı teklif değildir |
| Teklif Hattı | `Pipeline` | Sonuçlanmamış (TASLAK/GÖNDERİLDİ/REVİZYONDA) tekliflerin son sürüm tutarları toplamı | — |
| Kayıp nedeni | `LostReason` | `Price` (fiyat) / `Competitor` (rakip) / `Timing` (zamanlama) / `Other` (diğer) | — |
| İş (sözleşme) | `Job` | `İŞ-NNN` kimlikli sözleşme; kazanılan tekliften ya da doğrudan açılır | Görev/aktivite değildir |
| Sözleşme tutarı | `ContractAmount` | İşin tutarı; tekliften geliyorsa son revizyonun tutarı | — |
| Dağıtım şablonu | `AllocationTemplate` | `OneOff` (tek seferlik) / `EqualInstallments` (N eşit taksit) / `MonthlyRecurring` (aylık tekrarlı, bitişli/süresiz) / `Manual` (elle) | — |
| Gelir Planı Satırı | `RevenueLine` | İşin bir döneme (YYYY-AA) düşen planlı tutarı; durum `Pending` (BEKLİYOR) / `Collected` (TAHSİL EDİLDİ) / `Cancelled` (İPTAL) | — |
| Tahsilat | `Collection` | Satırın TAHSİL EDİLDİ işaretlenmesi (tarih + isteğe bağlı not) | Fatura değildir |
| Geciken tahsilat | `Overdue` | BEKLİYOR ve vadesi geçmiş satır — hesaplanır, saklanmaz (BR-8) | Ayrı durum değildir |
| Gider | `Expense` | Tarih, kategori (kurum tanımlı), tutar, açıklama, isteğe bağlı tekrar kuralı | — |
| Dönem | `Period` | Takvim ayı, YYYY-AA | Mali yıl ile |
| Hedef | `Target` | Dönem (ay) × metrik × tutar; v1 metriği: tahsil edilen gelir | — |
| Gerçekleşme | `Actual` | Bir dönemde tahsil edilen gelir (nakit esası, BR-16) | Planlanan gelir ile |
| Roll-up | `Rollup` | Çeyrek/yıl hedefi = ay hedeflerinin toplamı | Elle çeyrek hedefi ile |
| Projeksiyon | `Projection` | İleriye dönük görünüm: BEKLİYOR satırlar + tekrarlı giderler | — |
| Karne | `Scorecard` | Hesaplanan görünüm (varlık değil): hedef vs gerçekleşme, teklif hattı, gelir−gider, geciken tahsilat, projeksiyon | — |
| Kazanma oranı | `WinRate` | Kazanılan / (kazanılan + kaybedilen) — adet ve tutar bazında ayrı; VAZGEÇİLDİ sayılmaz | — |
| Olay kaydı | `EventLog` | Durum geçişi, revizyon, hedef değişikliği, geçmiş ay düzeltmesi; yalnız eklenir | Uygulama logu değildir |

Teklif durumları: TASLAK `Draft` · GÖNDERİLDİ `Sent` · REVİZYONDA `InRevision` · KAZANILDI `Won` ·
KAYBEDİLDİ `Lost` · VAZGEÇİLDİ `Withdrawn`. İş durumları: AKTİF `Active` · TAMAMLANDI `Completed` ·
İPTAL `Cancelled`.

## Business rules

- **BR-1** Teklif no `TKF-YYYY-NNN` kurum içinde yıl bazında sıralı ve tekildir; İş no `İŞ-NNN` kurum içinde tekildir.
- **BR-2** Teklif geçişleri: TASLAK → GÖNDERİLDİ ⇄ REVİZYONDA; GÖNDERİLDİ/REVİZYONDA → KAZANILDI | KAYBEDİLDİ | VAZGEÇİLDİ. Bu üç durum terminaldir; başka geçiş reddedilir.
- **BR-3** Revizyonlar yalnız eklenir; silinmez, değiştirilmez. Teklifin geçerli tutarı son revizyonun tutarıdır.
- **BR-4** KAYBEDİLDİ'ye geçişte kayıp nedeni zorunludur.
- **BR-5** KAZANILDI'ya geçiş tek işlemde İş'i açar: sözleşme tutarı = son revizyon tutarı; gelir planı satırları seçilen dağıtım şablonuyla oluşur; teklif işe bağlanır.
- **BR-6** Teklifsiz İş açılabilir (doğrudan sözleşme).
- **BR-7** Bir İş'in İPTAL olmayan gelir planı satırlarının toplamı sözleşme tutarına eşittir. N eşit taksitte küsurat son satıra yazılır; elle düzenleme bu eşitliği bozacak kaydı reddeder.
- **BR-8** GECİKTİ ayrı durum değildir: BEKLİYOR satır, döneminin son günü kurumun saat diliminde geçtiyse GECİKTİ gösterilir; gecikme günü o günden sayılır.
- **BR-9** Hedef gerçekleşmesi elle girilemez; yalnız TAHSİL EDİLDİ satırlardan hesaplanır.
- **BR-10** Çeyrek ve yıl hedefi ay hedeflerinin toplamıdır. Elle çeyrek hedefi girilebilir; roll-up'tan farkı uyarıyla gösterilir.
- **BR-11** Her hedef değişikliği tarihçeye yazılır (kim, ne zaman, eski değer, yeni değer).
- **BR-12** Tekrarlı gider gelecek aylara projeksiyon üretir; gerçek gider kaydı yalnız kullanıcı onayıyla oluşur.
- **BR-13** Durum geçişleri, revizyonlar, hedef değişiklikleri ve geçmiş ay düzeltmeleri EventLog'a yazılır; EventLog yalnız eklenir.
- **BR-14** Tutarlar KDV hariç yönetim rakamlarıdır ve kurumun tek para biriminde tutulur.
- **BR-15** İş İPTAL olunca BEKLİYOR satırları İPTAL olur ve projeksiyondan düşer; TAHSİL EDİLDİ satırlara dokunulmaz; hiçbir satır silinmez.
- **BR-16** Gerçekleşme nakit esasıdır: tahsil edilen tutar, **tahsilat tarihinin** dönemine yazılır (satırın plan dönemine değil). Satırın plan dönemi plan bilgisi olarak gösterilir.
- **BR-17** Kısmi tahsilat satırı böler: tahsil edilen kısım TAHSİL EDİLDİ olur, kalan aynı dönemde yeni bir BEKLİYOR satırı olur. Toplam değişmez (BR-7).
- **BR-18** Geçmiş aylar v1'de kilitlenmez; geçmiş döneme dokunan her değişiklik EventLog'a yazılır.
- **BR-19** Süresiz aylık tekrarlı işler için satırlar 12 aylık kayan ufukta üretilir; bitişli olanlar sözleşme sonuna kadar.

## Key domain invariants
- **Kiracı izolasyonu:** bir kurumun verisi başka kuruma hiçbir yoldan görünmez ve değişmez.
- **Çift veri girişi yok:** zincirde bir kez girilen bilgi (tutar, tarih, durum) başka yerde tekrar istenmez.
- **Gerçekleşme elle girilmez:** yalnız tahsilattan hesaplanır (BR-9).
- **Yalnız-ekleme kayıtlar** (QuoteRevision, EventLog, hedef tarihçesi) hiçbir zaman değişmez ve silinmez.
- **Karne toplamları saklanmaz:** aylık toplamlar her zaman kaynak kayıtlardan sorguyla hesaplanır.
- **Para kesin aritmetikle hesaplanır** (`docs/conventions.md`, Data rules).

## Sensitive areas
- **Kiracı izolasyonu** — kurumlar arası veri erişimi: sorgu filtresi, RLS, kiracı bağlamı.
- **Kimlik ve yetkilendirme** — giriş (parola, Google/Microsoft), oturum, rol matrisi (`docs/security.md`).
- **Kişisel veri (KVKK)** — kullanıcı e-postaları, müşteri iletişim bilgileri; loglama, silme, dışa aktarım.

Para hesapları ve Excel içe aktarım hassas alan değildir (bootstrap kararı): para BR testleri ve
Data rules ile, içe aktarım `docs/security.md` girdi kurallarıyla korunur; kiracıya veya yetkiye
dokunan kısımları yukarıdaki alanlara girer.
