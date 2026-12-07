# 011 — Oyuncak döngüsü: eller, çanta, öğütücü

**Durum:** Bitti (3 Aralık 2026; kullanıcı Play sonrası onayladı)

## Amaç
Kullanıcının geri bildirimiyle çekirdek döngüyü değiştir: kutular baştan orada olsun ve bitsin, kutu ekrana gelip elde açılsın, içinden oyuncak çıksın, oyuncaklar büyük makinede öğütülsün, incremental his artsın.

## Yapılacaklar
- [x] Bütün kutular (10.000) baştan yığında; hiçbir şey yeniden doğmaz, yığın erir, kutular düşer ve yuvarlanır.
- [x] Kutuya tıklayınca ekrana gelir; vuruş vuruş açılır.
- [x] Açma ilerlemesi: el → eldiven → açacak → makas → altın makas → değnek; basılı tutma, hızlı eller, mıknatıslı çanta.
- [x] 13 oyuncak; tıklayınca çantaya girer. Çanta 20 ile başlar, büyür.
- [x] Öğütücü: en az 20 oyuncak, Neşe basar; gücü, boyu ve hızı gelişir.
- [x] 10 yükseltme (64 seviye), kilitler, dükkânda şimdiki ve sonraki değer.
- [x] Elfler (6) oyuncağı doğrudan makineye atar.
- [x] Kayıt: yığın, çanta, makine ve eldeki kutu korunur.
- [x] Kullanıcı Play'de döngüyü ve tempoyu onaylar.

## Bitti sayılması için
- Kullanıcı açma hissini ve ilerleme hızını beğendi.

## Notlar
- **Kullanıcının kararları:** çok kutu, uzun ve keyifli oyun; oyuncak tıklanınca çantaya; koli yok, oyuncakları öğüten tek büyük makine.
- **Yığın:** kutular `PileGrid` içinde veri. Sütun başına bir collider, görünen kabuk instancing ile çizilir. Komşusundan 3 kutudan fazla yüksek sütunun üst kutusu yuvarlanır; oyuncunun çok yakınına yuvarlanmaz.
- **Altın Hediye:** kural aynı (son %4–15). Testte üç farklı yerde de yürüyüp kazarak ulaşıldı.
- **Denge:** fiyatlar Python ile yazılmış basit bir simülasyondan: 10.000 kutu 120–131 dk, ilk alım 1. dakikada, ilk elf 8. dakikada, 64 seviyenin 54'ü alınıyor. Simülasyonun varsayımları (tıklama hızı, makineye gidiş süresi) gerçek oyunla ölçülmedi.
- **Ölçüm:** `JuiceTests.BusyStorm_…`, editörde: tam yığın, 6 elf, fırtına, sürekli açma; PlayerLoop ortalama 5,4 ms, en çok 8 aktif parçacık sistemi, 3.741 çizilen kutu. Steam Deck'te ve build'de ölçülmedi.
- **Eski kayıt:** sürüm 2 kaydı eskisiyle uyumsuz; eski dosya `save.json.broken` olur ve oyun baştan başlar.
- **Kurulum sırası:** Build Toys → Gift Boxes → Economy and HUD → Gift Pile → Golden Gift → Shop → Hands → Elf → Grinder → Juice → Decorations → Connect Scene.
- **Kaldırılanlar:** `OpeningRitual`, `PileShape`, `UpgradeContext`, `GlovesEffect`, `ScissorsEffect`, `ElfEffect`, `IAutoOpener`, dağ modeli.
