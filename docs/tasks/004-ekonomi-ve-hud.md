# 004 — Ekonomi, kombo ve HUD

**Durum:** Bitti (2 Aralık 2026, Play'de onaylandı)

## Amaç
Açılan kutular Neşe kazandırsın, kombo ve Kar Fırtınası çalışsın, oyuncu bunu ekranda görsün.

## Yapılacaklar
- [x] `Wallet` (Neşe; Altın Süs alanı hazır ama mini sürümde kullanılmıyor), `CurrencyChanged` olayı.
- [x] `ComboTracker`: hızlı ardışık açılışlarda ×2/×5/×10, 3 sn sonra söner. Eşikler `EconomyConfig` SO'da.
- [x] `SnowstormController`: yıldızlı kutu açılınca 10 sn ×2.
- [x] `RewardCalculator`: taban ödül × kombo × fırtına; saf C#, EditMode testleri ile.
- [x] HUD (UGUI): Neşe sayacı, kombo göstergesi, kalan hediye sayacı, fırtına süresi. Sayılar `NumberFormatter` ile.
- [x] Sayı pop-up'ları: kutunun üstünden yükselen "+3" yazıları (havuzdan).

## Bitti sayılması için
- Ödül hesabı testleri geçiyor.
- HUD olaylarla güncelleniyor; Presentation Gameplay'i doğrudan çağırmıyor.

## Notlar
- **Olay akışı:** kutu açılınca `GiftUnwrapped(box)` yayınlar; `EconomySystem` ödülü hesaplar, cüzdana ekler ve çarpanlı son ödülle `GiftOpened` yayınlar. Kutu ekonomiyi tanımaz. `GiftUnwrapped` olay listesine eklendi.
- **Kombo:** 5 kutuda ×2, 15'te ×5, 30'da ×10. Eşikler GDD'de yok, başlangıç tahmini. 3 sn açılış olmazsa sayı 3 sn içinde sıfıra iner; sönerken açılan kutu kalan sayıdan devam eder.
- **Kar Fırtınası:** 10 sn ×2. Fırtınayı başlatan yıldızlı kutunun kendisi ikiye katlanmaz (zaten fırtına varsa katlanır). Fırtına sırasında yeni yıldızlı kutu süreyi 10 sn'ye tazeler, üstüne eklemez.
- Bütün değerler `Assets/_Project/Data/EconomyConfig.asset` içinde. Hangi kutunun fırtına başlattığı `GiftBoxType`'taki `Starts Snowstorm` alanında.
- **Kalan hediye sayacı** hazır ama ilk `PileProgressChanged` gelene kadar gizli; yığın 005'te yayınlayacak.
- `GameBootstrap` geldi: `Awake`'te sistemleri kurar, `Start`'ta başlangıç değerlerini yayınlar. Yeni sistemler buraya sırayla eklenir.
- Oyun metinleri `Assets/_Project/Data/Text/TextTable.asset` içinde, anahtarla okunur.
- HUD'a küçük bir nişan noktası eklendi.
- TextMeshPro temel kaynakları (`Assets/TextMesh Pro`) kurulu `ugui` paketinden içe aktarıldı; yeni paket eklenmedi.
- Pop-up'lar 24 hazır yazıyı sırayla kullanır; `RewardPopups`'ın kamerası sahnedeki HUD örneğinde bağlıdır.
- Her açılışta Neşe ve pop-up metni için küçük bir string oluşur; Steam'in yüksek temposunda Profiler gösterirse ele alınır.
- PlayMode testleri gerçek fare ve klavyeyi test süresince kapatır; aksi hâlde fareyi oynatmak testi bozuyordu.
- Kurulum: `Noel > Setup > Build Economy and HUD`.
