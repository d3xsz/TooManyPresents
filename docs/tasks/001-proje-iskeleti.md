# 001 — Proje iskeleti

**Durum:** Bitti (2 Aralık 2026)

## Amaç
Klasör yapısını, assembly definition'ları, temel Core sınıflarını ve boş sahneleri kur.

## Yapılacaklar
- [x] `docs/mimari-ilkeler.md`'deki klasör yapısını oluştur (`Assets/_Project/...`, `Assets/ThirdParty/`).
- [x] Assembly definition'lar: `Noel.Core`, `Noel.Gameplay` (→ Core), `Noel.Presentation` (→ Gameplay, Core), `Noel.Editor` (editör), `Noel.Prototype`; ayrıca `Noel.Tests.EditMode` ve `Noel.Tests.PlayMode`.
- [x] `Noel.Core`: `GameEvents` (olay listesi mimari belgedeki gibi, şimdilik boş gövdeler), `NumberFormatter.Short(double)`, basit `ObjectPool<T>`.
- [x] `NumberFormatter` için EditMode testleri (0, 999, 1.200 → 1.2K, 3.400.000 → 3.4M, 5.6e9 → 5.6B).
- [x] Sahneler: `Boot`, `MainMenu`, `Factory` (boş, Build Settings'e ekli). Varsayılan `SampleScene` ve `TutorialInfo` kaldırılır (silmeden önce kullanıcıya sor).
- [x] `NoelInput.inputactions`: `Player` (Move, Look, Open, ToggleShop, Pause) ve `UI` map'leri, klavye/fare + gamepad.

## Bitti sayılması için
- Proje hatasız derleniyor.
- EditMode testleri geçiyor.
- `docs/sistem-haritasi.md` güncel.

## Notlar
- **Karar:** `GameEvents` Core yerine `Noel.Gameplay`'de. İmzaları Gameplay tiplerini (`GiftBox`, `GiftBoxType`, `UpgradeDefinition`) kullanıyor, Core ise Gameplay'i göremiyor. `mimari-ilkeler.md` güncellendi.
- `GiftBox`, `GiftBoxType` (003) ve `UpgradeDefinition` (006) şimdilik boş; kendi görevlerinde doldurulacak.
- `CurrencyId` içinde yalnızca `Joy` var; Altın Süs Steam sürümünde eklenecek.
- `NumberFormatter` aşağı yuvarlar (999.999 → 999.9K) ve sistem dilinden bağımsız olarak nokta kullanır.
- Sahneler ve build listesi `Noel > Setup > Create Scenes and Build List` menüsüyle kurulur; var olan sahnelerin üzerine yazmaz.
- `NoelInput` proje geneli input asset'i olarak atandı.
- Şablon dosyaları Geri Dönüşüm Kutusu'na taşındı. `Assets/Settings/SampleSceneProfile.asset` kaldı, çünkü PC ve Mobile URP asset'leri onu kullanıyor.
- `Presentation` ve `_Prototype` içindeki `AssemblyInfo.cs` yalnızca "script yok" uyarısını önler; ilk gerçek script gelince silinebilir.
