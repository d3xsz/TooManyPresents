# Mimari ilkeler

Amaç: tek kişinin hızla içerik ekleyebildiği, Claude Code'un küçük görevlerle güvenle değiştirebildiği bir kod tabanı.

## Klasör yapısı

```
Assets/_Project/
  Scripts/
    Core/          Noel.Core        — kayıt, sayı biçimlendirme, havuz (pool)
    Gameplay/      Noel.Gameplay    — event'ler (GameEvents), oyuncu, hediyeler, yığın, ekonomi, yükseltmeler, elfler, Altın Hediye
    Presentation/  Noel.Presentation — UI, ses, parçacık, kamera efektleri (juice)
    Editor/        Noel.Editor      — editör araçları, MCP için özel tool'lar
  Data/            ScriptableObject örnekleri (kutu türleri, yükseltmeler, ekonomi, metinler)
  Prefabs/
  Art/  Audio/  Materials/  Scenes/
  _Prototype/      Noel.Prototype   — deneme kodu
Assets/ThirdParty/ Asset Store paketleri (dokunulmaz)
```

Bağımlılık yönü: `Presentation → Gameplay → Core`. `Core` ve `Gameplay`, `Presentation`'ı ve `_Prototype`'ı tanımaz.

## Temel kurallar

1. **Veri SO'da.** `GiftBoxType`, `GiftShape`, `ToyType`, `UpgradeDefinition`, `StatEffect`, `EconomyConfig`, `FactoryConfig`, `FloorConfig`, `PileConfig`, `BlastConfig`, `SpecialGiftsConfig`, `HandsConfig`, `GrinderConfig`, `SlotConfig`, `ElfConfig`, `GoldenGiftConfig`, `BoostDefinition`, `GiantGiftConfig`, `RequestConfig`, `RequestDefinition`, `ShelfConfig`, `FloorEventDefinition`, `TrashConfig`, `TextTable` birer ScriptableObject. Kodda denge sayısı yok.
2. **Event ile iletişim.** Gameplay sistemleri olay yayınlar, Presentation dinler. Örnek olaylar:
   - `OpenableFocused(IOpenable openable)` (bakılan nesne, yoksa null)
   - `PileFocused(PileCell cell)` (bakılan kutu, yoksa `PileCell.None`)
   - `PileBoxTaken(PileCell cell)` / `PileBoxRolled(PileCell from, PileCell to)`
   - `HandsChanged(HandsState state)`
   - `GiftOpenStepped(GiftBox box, int step, int totalSteps)`
   - `GiftUnwrapped(GiftBox box)` (kutu açıldı; ekonomi içindeki oyuncağı seçip `GiftOpened` yayınlar)
   - `GiftOpened(GiftBox box, ToyType toy, double value)`
   - `GoldenToyFound(GiftBox box)` (aynı kutunun `GiftOpened`'ı hemen ardından gelir)
   - `BonusToyFound(GiftBox box, ToyType toy, double value)` (Şanslı Paket'in ikinci oyuncağı; öğütücüye uçar)
   - `GiftBlasted(Vector3 origin, int count)`
   - `InnerBoxFound(GiftBox box)` (elde açılan kutunun içinden daha küçüğü çıktı; `GiftUnwrapped` sadece sonuncuda gelir)
   - `GiftRanAway(PileCell from, PileCell to)`
   - `KeyFound(GiftBox box)` / `KeysChanged(int count)` / `LockRefused()`
   - `ToyCollected(ToyType toy, double value)` / `BagChanged(int count, int capacity)` / `BagRefused()`
   - `ToyThrown(ToyType toy, Vector3 from)` / `GrinderChanged(int loaded, int capacity)`
   - `GrindStarted(int toys, float seconds)` / `GrindFinished(int toys, double joy)`
   - `SlotBetChosen(int choice)`
   - `SlotSpun(SlotSpin spin)` / `SlotFinished(SlotSpin spin)` / `SlotRefused()`
   - `CurrencyChanged(CurrencyId id, double newValue, double delta)`
   - `ComboChanged(int count, float multiplier)`
   - `SnowstormStarted(float duration)` / `SnowstormEnded()`
   - `UpgradePurchased(UpgradeDefinition def, int newLevel)`
   - `ShopToggled(bool isOpen)` / `PauseToggled(bool isPaused)`
   - `PileProgressChanged(int remaining, int total)`
   - `HatchUnlocked()` / `HatchRefused(int giftsMissing)` / `HatchOpened()`
   - `StatsChanged()` / `BoostStarted(BoostDefinition boost)` / `BoostEnded(BoostDefinition boost)`
   - `GiantGiftFell()` / `GiantGiftLanded()` / `GiantGiftStepped(float progress)` / `GiantGiftOpened()`
   - `RequestChanged(int place)` / `RequestDone(int place)` / `RequestClaimed(int place)`
   - `ToyFound(int place, bool isGolden)` / `ToyShelved(int place, Vector3 from)` / `ShelfSetCompleted(int set)`
   - `CollectionBookToggled(bool isOpen)` / `CollectionBookTurned(int spread, int direction)`
   - `FloorEventStarted(FloorEventDefinition e)` / `FloorEventEnded(FloorEventDefinition e)` / `EventTargetHit(EventTarget target)` / `EventTargetLanded(EventTarget target, Vector3 at)`
   - `EventTargetPaid(Vector3 at, double joy)` / `FloorEventScored(int caught, int launched, double joy)`
   - `TrashChanged(int onFloor, int inSack, int capacity)` / `TrashHeapChanged(TrashHeap heap)` / `TrashCollected(Vector3 at, int paper)` / `SackRefused()` / `TrashMessChanged(bool isMessy)`
   - `StoveFed(int paper, bool byPlayer, Vector3 from)` / `StoveRefused()`
   - `GoldenRibbonCollected(int collected, int total)`
   - `GoldenGiftAppeared()`
   - `GoldenGiftStepped(int step, int totalSteps)`
   - `GoldenGiftOpened()`
   Olaylar tek bir statik `GameEvents` sınıfında (`Noel.Gameplay`; imzalar Gameplay tiplerini kullanır), sade C# `event Action<…>` olarak durur.
3. **Tek giriş noktası.** Sahnede bir `GameBootstrap` sistemleri sırasıyla kurar (kayıt yükle → kat → ekonomi → yükseltmeler → yığın → oyuncu ve eller → patlama → öğütücü → şans makinesi → elfler → Altın Hediye → baca kapağı → otomatik kayıt; UI açılış değerlerini olaylardan alır). `FindObjectOfType` ve `Singleton` sınıfları yok; referanslar inspector'dan veya bootstrap'ten gelir.
4. **Havuzlama.** Elde açılan kutular, parçacıklar ve pop-up'lar havuzdan gelir; oyun sırasında `Instantiate`/`Destroy` yapılmaz. Yığındaki kutular ve uçan oyuncaklar hiç nesne değildir: veri olarak durur, doğrudan çizilir.
5. **Büyük sayılar.** Para `double`; gösterim `NumberFormatter.Short(double)` ile (1.2K, 3.4M…).
6. **Kayıt.** `SaveData` düz bir C# sınıfı; JSON olarak `Application.persistentDataPath/save.json`'a yazılır. Sürüm alanı (`version`, şu an 3) her zaman vardır; başka sürümdeki dosya `.broken` adıyla kenara alınır. Otomatik kayıt 30 sn'de bir ve çıkışta.
7. **Zaman.** Oyun mantığı `Time.deltaTime` ile ilerler; çevrimdışı ilerleme yok (sonlu oyun).

## Genişleme noktaları (interface sadece burada)

| Nokta | Interface | Neden |
| --- | --- | --- |
| Açılabilir nesne | `IOpenable` | Altın Hediye, öğütücü, şans makinesi, baca kapağı, pano, raftaki yerler, koleksiyon kitabı, Dev Hediye, olay hedefleri, kâğıt topları ve ocak aynı `Open` komutuna farklı cevap verir |
| Yükseltme etkisi | `IUpgradeEffect` | `StatEffect` bir `StatId` değerini belirler, ekler veya çarpar: sayı değiştiren yeni yükseltme = sadece yeni SO |

Bunların dışında soyutlama, ihtiyaç ikinci kez doğunca eklenir.

## Ana sistemler (ilk hâl)

- **PlayerController:** CharacterController + Input System, birinci şahıs hareket ve bakış.
- **GiftInteractor:** bakılan kutuyu (`PileCell`) veya `IOpenable`'ı bulur, `Open` komutunu iletir; eller doluyken komut ellere gider.
- **FloorSystem:** hangi katta olunduğu ve bir alttakine geçiş. Her kat aynı `Factory` sahnesidir, başka bir `FloorConfig` ile yeniden yüklenir. Yeni kat = yeni SO.
- **ChimneyHatch:** yığının altındaki kapak; hediyelerin %4'ü kalınca üstüne Dev Hediye (`GiantGift`) düşer, o yırtılınca açılır.
- **GiftBlast:** patlayan kutunun komşularını açar, oyuncaklarını makineye atar.
- **KeyRing:** kilitli kutuların anahtarları; hangi hediyeden çıkacağını sayar.
- **RunawayGifts:** bakılan kaçan kutuyu yığında başka bir sütuna zıplatır.
- **PileGrid, GiftPile:** bütün kutular sütunlar hâlinde veri; her kutunun kendi yüksekliği (`GiftShape`) ve duruşu (`PileStand`) vardır. Sütun başına bir collider; alınan kutunun üstündekiler düşer, derin çukura komşular yuvarlanır. Yığın hiç dolmaz.
- **GiftHands:** Boş → Getiriyor → Açıyor → Oyuncağı gösteriyor.
- **GiftBox:** yığından alınmış kutunun durumu (Kapalı → Kurdele kesik → Yırtık → Açıldı); vuruş sayısı `GiftBoxType` ÷ alet gücü.
- **ToyBag, ToyGrinder:** çanta ve oyuncakları Neşe'ye çeviren makine. Elfler oyuncağı doğrudan makineye atar.
- **SlotMachine:** ağaçtan alınan şans makinesi; bahsi alır, sonucu belirler, makaralar durunca öder.
- **BoostSystem:** kartların ve olayların geçici etkileri; `GameStats`'ta yükseltmelerden ayrı katman.
- **PaperTrash, Stove:** yerdeki kâğıt, çuval ve soba.
- **RequestBoard, ToyShelf, FloorEventSystem:** elf istekleri, oyuncak koleksiyonu, kata özgü olaylar.
- **GameStats:** yükseltmelerin değiştirdiği bütün sayılar, `(başlangıç + eklenenler) × çarpanlar`; her alımda baştan hesaplanır, sistemler ihtiyaç duyunca okur.
- **Wallet:** para birimleri; harcama ve ekleme tek yerden.
- **ComboTracker, SnowstormController:** çarpanları hesaplar; değer `RewardCalculator` içinde birleşir.
- **UpgradeService:** seviye, kilit, kat şartı, maliyet ve `IUpgradeEffect` uygulaması.
- **ElfHelper:** belli aralıkla yığından bir kutu seçip açar; oyuncuya yakın ve yıldızlı kutulara dokunmaz.
- **GoldenGiftController:** Altın Hediye'nin yeri, kurdele parçaları, parıltı ve zil şiddeti, bitiş.
- **Presentation:** yığının çizimi (`PileView`), eller ve aletler (`ToolView`), oyuncak uçuşları (`ToyShow`), öğütücü görünümü, HUD, geliştirme ağacı, bacadan düşüş (`ChimneyFall`), katların kaplaması (`HallTheme`), pop-up'lar, ses ve parçacık, kamera sarsıntısı.

Sistemlerin güncel durumu `docs/sistem-haritasi.md`'de tutulur.
