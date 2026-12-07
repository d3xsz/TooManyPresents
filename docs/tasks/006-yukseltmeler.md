# 006 — Yükseltmeler ve dükkân

**Durum:** Bitti (2 Aralık 2026, Play'de onaylandı)

## Amaç
Neşe ile alınan ilk iki yükseltme ve dükkân arayüzü.

## Yapılacaklar
- [x] `UpgradeDefinition` SO: ad, açıklama, maksimum seviye, taban maliyet, maliyet çarpanı (1.6), etki türü.
- [x] `IUpgradeEffect` + `UpgradeService`: seviye ve maliyet hesabı, `UpgradePurchased` olayı, kayıt.
- [x] Noel Eldivenleri (3 seviye): açma adımlarını 3 → 2 → 1'e indirir ve açma hızını artırır.
- [x] Sihirli Makas (1 seviye): bakılan kutunun kurdele adımı kendiliğinden geçilir.
- [x] Dükkân paneli (`ToggleShop`): kartlar, maliyet, alınamıyorsa sönük. Açıkken oyun durmaz, bakış kilitlenir.
- [x] Maliyet eğrisi için EditMode testleri.

## Bitti sayılması için
- İki yükseltme alınabiliyor ve etkisi hissediliyor.
- Seviyeler kayıtla korunuyor.

## Notlar
- **Eldivenler:** her seviye bütün kutulardan bir adım düşer ve adımları hızlandırır (×1,25 / ×1,5 / ×2). Normal kutu 3 → 2 → 1 → 1, dev kutu 5 → 4 → 3 → 2. Üçüncü seviye yalnızca dev kutuda hissedilir.
- **Makas:** bakılan kutuda sıra kurdeleye gelince 0,1 sn sonra kendisi keser ve oyuncunun tıklamasını harcamaz. Tek adımda açılan kutularda işi yoktur; eldiven 2. seviyeden sonra yalnızca dev kutuda etkilidir.
- **Maliyetler (tahmin, denge 010'da):** eldiven 60 → 96 → 154, makas 40 Neşe. `Data/Upgrades/` içinden ayarlanır; tam sayıya yuvarlanır.
- **Yeni yükseltme eklemek:** `Noel > Upgrade` asset'i + etki asset'i (yeni bir davranışsa `IUpgradeEffect` uygulayan yeni sınıf), metin tablosuna `upgrade.<id>.name` ve `.description`, `GameSystems` prefab'ındaki `UpgradeSystem` listesine ekleme. Kart kendiliğinden çıkar.
- **Etkiler mutlaktır:** `Apply(context, level)` o seviyenin tam etkisini kurar; kayıt yüklenince aynı metot çağrılır.
- **Girdi:** `PlayerInputGate` artık üç kipli (oyun, dükkân, duraklatma). Dükkânı `Tab` / gamepad batı açıp kapatır, `Esc` / gamepad doğu kapatır; `Esc` dükkândayken duraklatmaz.
- **Kayıt:** `SaveData.upgrades` eklendi, sürüm 1 kaldı; eski kayıtlar yükseltmesiz açılır.
- **Testler:** `Walls_StopPlayer` süresi 1,5 sn'den 2,5 sn'ye çıktı; sınırdaydı ve yükleme sonrası yavaş bir karede kalıyordu.
- `EventSystem` şimdilik `Shop` prefab'ının içinde; menü gelince (010) ortak bir yere taşınabilir.
