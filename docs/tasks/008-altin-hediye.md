# 008 — Altın Hediye avı ve bitiş

**Durum:** Bitti (2 Aralık 2026, Play'de onaylandı)

## Amaç
Oyunun hedefi: yığının en derinindeki tek Altın Hediye'yi bulmak.

## Yapılacaklar
- [x] `GoldenGiftConfig` SO: hangi derinlikte belireceği (mini sürüm: son %15), kurdele parçası sayısı (5), parıltı ve zil şiddeti eğrileri.
- [x] `GoldenGiftController`: oyun başında Altın Hediye'nin sırasını seçer ve kaydeder; altın kurdele parçalarını rastgele kutulara dağıtır; `GoldenRibbonCollected` yayınlar.
- [x] Parıltı: yığının içinden sızan ışık, parça topladıkça güçlenir; zil sesi yaklaştıkça yükselir.
- [x] Altın Hediye kendi `IOpenable`'ı: daha uzun, özel bir açılış; içinden anahtar çıkar, `GoldenGiftOpened` yayınlanır.
- [x] Bitiş: Noel Baba kapıya yürür, kapı açılır, dışarıda Noel sabahı; kısa teşekkür ekranı ve istatistikler (açılan hediye, süre).
- [x] Bitişten sonra kalan hediyeleri açmaya devam edebilme seçeneği.

## Bitti sayılması için
- Altın Hediye her oyunda farklı sırada ama hep son katmanda.
- Bitiş akışı baştan sona çalışıyor (PlayMode test).

## Notlar
- **Tek tohum:** belirme sırası, yer ve kurdele parçaları `goldenSeed`'den türer (`GoldenPlan`); kayda yalnız tohum girer. `GoldenGiftConfig` değişirse devam eden oyunlarda da yerler değişir.
- **Sıra:** yığının %15'i ile %4'ü arasında kaldığında belirir. 5.000 hediyeye dahil değildir, sayaçtan düşmez.
- **Kurdele parçaları** yol boyunca eşit aralıklı beş bölümün her birinde bir tane; hepsi Altın Hediye'den önce çıkar. Elfin açtığı kutudan da çıkabilir.
- **İşaretler:** ışık, yüzeyde altın pırıltı ve 3B zil. Parça buldukça ışık güçlenir, zil sıklaşır, pırıltı alanı 3 m'den 0,5 m'ye daralır. Eğriler SO'da.
- **Açılış:** 7 adım; eldiven ve makas kısaltmaz, elf dokunmaz.
- **Bitiş:** anahtar → kararma → kapının önünde belirme → kapı açılır, yürüyüş → Noel sabahı → teşekkür ekranı. Oyuncu yığının her yanında olabildiği için yürüyüş kapıdan başlar.
- **Devam:** "Keep opening gifts" oyuncuyu içeri döndürür; kapı açık kalır, görünmez bir engel dışarı çıkarmaz. Bitiş yarıda bırakılırsa Altın Hediye yeniden kapalı gelir (`finished` teşekkür ekranında yazılır).
- **Süre** bütün oturumların toplamıdır (`PlayTime`); duraklatmada da akar, çünkü duraklatma henüz oyun saatini durdurmuyor (010).
- **Bitişi gözle denemek için:** `Noel > Save > Jump to the Golden Gift` (kaydı yedekler), dönüş `Restore Backup`. Test ve denge ölçümünde kullanılmaz.
- `FactoryBlockout`'taki düz kapı duvarı gerçek açıklıkla değişti; kanatlar `FactoryDoor` prefab'ında.
