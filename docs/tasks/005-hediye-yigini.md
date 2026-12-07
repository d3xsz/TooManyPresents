# 005 — Hediye yığını

**Durum:** Bitti (2 Aralık 2026, Play'de onaylandı)

## Amaç
Odadaki dev yığın: kalan sayıyı tutar, öndeki kutuları doldurur ve gözle eriyerek küçülür.

## Yapılacaklar
- [x] `PileConfig` SO: toplam hediye (mini sürüm 5.000), aynı anda etkileşilebilir kutu sayısı (en fazla 40), kutu türü ağırlıkları.
- [x] `GiftPile`: yığının önündeki yuvalara havuzdan kutu yerleştirir; açılan kutunun yerine yenisini koyar; `PileProgressChanged` yayınlar.
- [x] Dağ görseli: yer tutucu bir yığın modeli, kalan orana göre yüksekliği/ölçeği küçülür. Ön yüzdeki kutular dağın yüzeyine oturur.
- [x] Kayıt: kalan hediye sayısı ve kutu türü dağılımı `SaveData`'ya girer; `SaveService` (JSON, 30 sn otomatik kayıt, çıkışta kayıt).

## Bitti sayılması için
- 5.000 hediye bitene kadar yığın kutu üretiyor.
- Kaydet-yükle sonrası kalan sayı korunuyor (PlayMode test).

## Notlar
- **Sayım:** her hediye ya görünen bir yuvadadır ya da dağın içindedir. Kutu açılınca kalan sayı düşer; 0,6 sn sonra yuvaya dağdan yeni kutu gelir ve dağ küçülür. Son 40 hediyede dağ bitmiştir.
- **Biçim:** dağ modeli, collider'ı ve kutuların yeri tek formülden gelir (`PileShape`). Yığın küçüldükçe kutular dağın yanlarına ve arkasına yayılır.
- **Ağırlıklar** `PileConfig`'de tekrar edilmedi; her `GiftBoxType` kendi ağırlığını taşır, `PileConfig` yalnızca hangi türlerin yığında olduğunu listeler.
- **Kayıt:** kalan sayı, yuvalardaki kutu türleri ve Neşe. Kombo ve fırtına kaydedilmez. Yarım açılmış kutu kapalı döner. 30 sn'de bir, sahneden çıkarken ve oyun kapanırken yazılır. Bozuk veya bilinmeyen sürümlü dosya `save.json.broken` olarak yedeklenir, yeni oyun başlar.
- **Baştan başlamak:** `Noel > Save > Delete Save File` (Play kapalıyken). "Yeni oyun" düğmesi 010'da.
- **Dikkat (010):** kayıt yolu Player Settings'teki şirket ve oyun adına bağlı (şu an `DefaultCompany/NoelGame`). İsimler yayından önce kesinleşmeli; sonra değişirse eski kayıtlar bulunamaz.
- **Testler** ayrı bir geçici kayıt dosyası kullanır (`SaveService.PathOverride`). Yığının tamamını açan test zamanı 20 kat hızlandırır ve kutuları `IOpenable` üzerinden açar.
- Yeni kutular büyüyerek belirir (`GiftBoxView`).
- 003'ün `TestGifts` kutuları ve 002'nin yerdeki `PileArea` işareti kaldırıldı.
- Dağın biçim değerleri değişince `Noel > Setup > Build Gift Pile` yeniden çalıştırılır; iki dağ mesh'i yeniden üretilir, diğer asset'ler değişmez.
