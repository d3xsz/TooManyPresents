# 012 — Katlar, baca ve geliştirme ağacı

**Durum:** Bitti (3 Aralık 2026; kullanıcı Play sonrası onayladı)

## Amaç
Oyunu Türkçeye çevir ve çok büyüt: oyuncu en üst katta başlasın, hediyeler bitince altlarından çıkan baca kapağından bir alt kata atlasın; on kartlık dükkân dev bir geliştirme ağacına dönsün.

## Yapılacaklar
- [x] Bütün oyun metinleri Türkçe.
- [x] 5 kat (1.200 → 10.000 hediye), her biri kendi kaplaması, ışığı, kâğıtları ve yeni oyuncaklarıyla.
- [x] Baca kapağı, içine zıplama, bacadan düşüş, alt katın tavanından iniş. Neşe, çanta, makine ve yükseltmeler taşınır.
- [x] Geliştirme ağacı: 60 yükseltme, 357 seviye, 5 dal; fare ile gezme ve yakınlaştırma, gamepad ile dolaşma.
- [x] Yeni güçler: hediye patlaması, barutlu kutu, altın oyuncak, fırtına çağırma, yürüme hızı, kol uzunluğu ve diğerleri.
- [x] Denge simülasyonu.
- [x] Kullanıcı Play'de inişi, ağacı ve tempoyu onaylar.

## Bitti sayılması için
- Kullanıcı baca inişini ve ağacı beğendi; katların temposu sıkmıyor.

## Notlar
- **Kullanıcının kararları:** kat kat iniş ve baca fikri; bant yok, yardımcılar elfler; dev ağaç; menü en sona.
- **Katlar aynı sahnedir.** `FloorSystem.Leave` kaydı bir alt kat için yazar, `LoadNext` aynı sahneyi yeniden yükler. Düşerken çıkılırsa oyun alt katta sürer.
- **Kapak** %4 hediye kalınca açılabilir; kalanlar yukarıda bırakılır. Kapağın üstündeki kutular önce alınmalıdır.
- **Denge** Python ile yazılmış basit bir simülasyondan: 102–107 dk, 357 seviyenin yaklaşık 350'si, en uzun bekleme 2,5–3 dk. Varsayımları gerçek oyunla ölçülmedi. En hızlı elflerin temposu testte ölçüldü: elf başına 2,4–2,7 sn'de bir hediye (simülasyon 2,5 varsayıyor).
- **Ölçüm:** `JuiceTests.BusyStorm_…`, editörde: son kat dolu, 6 hızlı elf, fırtına, patlamalar; PlayerLoop ortalama 5,6–6,3 ms, en çok 12 aktif parçacık sistemi. Steam Deck'te ve build'de ölçülmedi.
- **Eski kayıt:** kayıt sürümü 3 oldu; eski dosya `save.json.broken` olur ve oyun çatı katından başlar.
- **Kurulum sırası:** Build Toys → Gift Boxes → Economy and HUD → Gift Pile → Floors → Golden Gift → Shop → Hands → Elf → Grinder → Chimney → Juice → Decorations → Connect Scene. `Reset Upgrades` ağaç tablosunu dosyalara geri yazar (elle yapılan ayarları siler).
- **Bakmak için kısa yol:** `Noel > Save > Jump to the Hatch` kapağın açılmasına üç hediye kala bırakır; `Restore Backup` geri alır.
- **Kaldırılanlar:** `ShopPanel`, `UpgradeCard`, `Data/PileConfig.asset`.
- **Testler:** EditMode 123/123, PlayMode 59/59. Altın Hediye'ye yürüyen test botu dibindeki alçak kutuyu görmeyip takılıyordu; takılınca artık aşağı da bakıyor. Oyun kodu değişmedi.
