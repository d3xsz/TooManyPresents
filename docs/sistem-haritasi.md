# Sistem haritası

Her görevde güncellenir. Bir sistem eklendiğinde, değiştiğinde veya kaldırıldığında buraya bir satır yazılır.

| Sistem | Ne yapar | Nerede | Dinlediği / yayınladığı olaylar | Durum |
| --- | --- | --- | --- | --- |
| GameEvents | Tüm oyun olayları ve `Raise…` metotları; Play başında dinleyicileri sıfırlar | `Scripts/Gameplay/GameEvents.cs` | Bütün olayların tanımı | Hazır |
| CurrencyId | Para birimi kimlikleri (`Joy`; `GoldenOrnament` sadece Steam) | `Scripts/Gameplay/CurrencyId.cs` | — | Hazır |
| GiftBox | Yığından alınmış kutu: Kapalı → Kurdele kesik → Yırtık → Açıldı; vuruş sayısı aletin gücünden | `Scripts/Gameplay/GiftBox.cs`, `Prefabs/GiftBox.prefab`, `Prefabs/GiftBox_Star.prefab` | Yayınlar: `GiftOpenStepped`, `GiftUnwrapped` | Hazır, testli |
| GiftHands | Kutuyu yığından ele getirir, tıklama veya basılı tutmayla açar, oyuncağı çantaya koyar | `Scripts/Gameplay/GiftHands.cs`, `Prefabs/Player.prefab` | Dinler: `GiftOpened`; yayınlar: `HandsChanged`, `ToyCollected`, `BagRefused` | Hazır, testli |
| ToyBag | Çantadaki oyuncaklar ve değerleri | `Scripts/Gameplay/ToyBag.cs` | Yayınlar: `BagChanged` | Hazır, testli |
| ToyGrinder (IOpenable) | Çantayı boşaltır (oyuncu uzaklaşınca durur, o sırada eller kutu alamaz), en az 20 oyuncakla öğütür, Neşe basar; Otomatik Öğütme ile oyuncu yanına gelince çanta kendiliğinden boşalır, Şanslı Paket'in ikinci oyuncağını alır; yığın bitince ne varsa öğütür | `Scripts/Gameplay/ToyGrinder.cs`, `Prefabs/Grinder.prefab` | Dinler: `PileProgressChanged`, `UpgradePurchased`, `BonusToyFound`; yayınlar: `ToyThrown`, `GrinderChanged`, `GrindStarted`, `GrindFinished` | Hazır, testli |
| ToyConveyor, ConveyorView | Konveyör Bant: çanta dolunca çantayı demetler hâlinde öğütücüye taşır (`ConveyorRate`); banttaki oyuncaklar öğütücüdeymiş gibi kaydedilir. Görünüm bandı yükseltme alınınca gösterir, merdaneleri döndürür, oyuncakları çizer | `Scripts/Gameplay/ToyConveyor.cs`, `Scripts/Presentation/ConveyorView.cs`, `Prefabs/Conveyor.prefab`, `Scripts/Editor/ConveyorSetup.cs` | — (`ToyGrinder.Load`) | Hazır, Play onayı bekliyor |
| SlotMachine, SlotBetButton (IOpenable) | Ağaçtan alınan şans makinesi: düğmeyle seçilen bahsi alır, sonucu belirler, makaralar durunca öder; kar küresi fırtına başlatır. Dönerken çıkılırsa kazanç kayda geçer | `Scripts/Gameplay/SlotMachine.cs`, `SlotSpin.cs`, `SlotBetButton.cs`, `Prefabs/SlotMachine.prefab` | Dinler: `UpgradePurchased`; yayınlar: `SlotBetChosen`, `SlotSpun`, `SlotFinished`, `SlotRefused` | Hazır, testli |
| FloorSystem | Hangi katta olunduğu, bir alta geçiş (kaydeder, aynı sahneyi yeni katla yükler), toplam açılan hediye | `Scripts/Gameplay/FloorSystem.cs`, `Prefabs/GameSystems.prefab` | — | Hazır, testli |
| ChimneyHatch (IOpenable) | Yığının altındaki baca kapağı; odadaki bütün hediyeler açılınca Dev Hediye düşer, o açılınca kapak açılır | `Scripts/Gameplay/ChimneyHatch.cs`, `Prefabs/Chimney.prefab` | Dinler: `PileProgressChanged`; yayınlar: `HatchUnlocked`, `HatchRefused`, `HatchOpened` | Hazır, testli |
| ChimneyHatchView, ChimneyFall | Kapağın ışığı ve açılması; kapağa zıplama, bacadan düşüş, alt kata iniş ve kat başlığı | `Scripts/Presentation/`, `Prefabs/Chimney.prefab` | Dinler: `HatchUnlocked`, `HatchRefused`, `HatchOpened` | Hazır, testli |
| HallTheme | Salonu bulunulan kata göre giydirir; son kat dışında kapıyı tahtalarla kapatır | `Scripts/Presentation/HallTheme.cs`, `Prefabs/Chimney.prefab` | — | Hazır, testli |
| FloorHud | Katın adı ve kapağın mesajları | `Scripts/Presentation/FloorHud.cs`, `Prefabs/Chimney.prefab` | Dinler: `HatchUnlocked`, `HatchRefused` | Hazır, testli |
| GiftBlast | Patlayan kutu yığındaki en yakın kutuları açar, oyuncaklar makineye uçar; zincirlenir | `Scripts/Gameplay/GiftBlast.cs`, `Prefabs/GameSystems.prefab` | Dinler: `GiftOpened`; yayınlar: `GiftBlasted` | Hazır, testli |
| MagicFeedback | Patlamanın sesi, ışığı ve kıvılcımı; altın oyuncağın pırıltısı | `Scripts/Presentation/MagicFeedback.cs`, `Prefabs/Magic.prefab` | Dinler: `GiftBlasted`, `GoldenToyFound` | Hazır |
| KeyRing | Kilitli kutuların anahtarları: yalnızca kilitli kutusu olan katlarda 70–110 hediyede bir çıkar, kutu alınırken harcanır, kutu açılmadan çıkılırsa geri gelir | `Scripts/Gameplay/KeyRing.cs`, `Prefabs/GameSystems.prefab` | Dinler: `GiftUnwrapped`; yayınlar: `KeyFound`, `KeysChanged` | Hazır, testli |
| RunawayGifts | Kaçan kutu bakılınca zıplar, üç zıplamadan sonra yorulur | `Scripts/Gameplay/RunawayGifts.cs`, `Prefabs/GameSystems.prefab` | Dinler: `PileFocused`; yayınlar: `GiftRanAway` | Hazır, testli |
| SpecialGiftFeedback, KeyHud | Anahtar, kilit, iç kutu ve zıplama sesleri ve pırıltısı; anahtar sayacı | `Scripts/Presentation/`, `Prefabs/Magic.prefab`, `Prefabs/Hud.prefab` | Dinler: `KeyFound`, `KeysChanged`, `LockRefused`, `InnerBoxFound`, `GiftRanAway`, `GiftOpenStepped` | Hazır |
| SpecialBoxSetup | `Build Special Gifts` menüsü: matruşka, kilitli ve kaçan kutu, katlara dağıtımı | `Scripts/Editor/SpecialBoxSetup.cs` | — | Hazır |
| FloorSetup, ChimneySetup | `Noel > Setup` menüleri: katlar, kutuları ve yığınları; baca, kaplamalar, patlama efektleri | `Scripts/Editor/` | — | Hazır |
| GameStats, StatId | Yükseltmelerin değiştirdiği bütün sayılar: (başlangıç + eklenenler) × çarpanlar | `Scripts/Gameplay/` | — | Hazır, testli |
| GiftInteractor | Bakılan kutuyu veya `IOpenable`'ı bulur, `Open` komutunu ona ya da dolu ellere iletir | `Scripts/Gameplay/GiftInteractor.cs`, `Prefabs/Player.prefab` | Yayınlar: `OpenableFocused`, `PileFocused` | Hazır, testli |
| GiftBoxView | Eldeki kutu: kurdele uçar, kâğıt parça parça yırtılır, koli bandı kopar, dört kanat açılır, içinden ışık çıkar; oyuncak alınana kadar açık durur | `Scripts/Presentation/GiftBoxView.cs` | Dinler: `GiftOpenStepped` | Hazır, testli |
| ToolView | Noel Baba'nın kolları ve aletin seviyesine göre değişen modeli. Sol el kutunun yanına düz yaslanır, sağ elin ucu her vuruşta ön yüze değer; ikisi de kutunun boyuna uyar ve içine girmez | `Scripts/Presentation/ToolView.cs`, `Prefabs/Player.prefab` | Dinler: `HandsChanged`, `GiftOpenStepped`, `UpgradePurchased` | Hazır, testli |
| ToyShow | Eldeki, çantaya ve makineye uçan oyuncakları çizer (nesne yok) | `Scripts/Presentation/ToyShow.cs`, `Prefabs/Player.prefab` | Dinler: `HandsChanged`, `ToyCollected`, `ToyThrown` | Hazır |
| PileView | Yığının görünen kabuğunu instancing ile çizer, düşen ve yuvarlanan kutuları oynatır, bakılan kutuyu parlatır | `Scripts/Presentation/PileView.cs`, `Prefabs/GiftPile.prefab` | Dinler: `PileBoxTaken`, `PileBoxRolled`, `PileFocused` | Hazır, testli |
| GrinderView | Silindirler, dişliler, sarsıntı, buhar, gösterge, çağıran lamba, sesler | `Scripts/Presentation/GrinderView.cs`, `Prefabs/Grinder.prefab` | Dinler: `GrinderChanged`, `GrindStarted`, `GrindFinished`, `ToyThrown`, `BagChanged` | Hazır; yeni model Play onayı bekliyor |
| SlotMachineView | Makaralar, kol, ampuller, bahis göstergesi, ödül tablosu, kazanç sesleri; alınana kadar gizli | `Scripts/Presentation/SlotMachineView.cs`, `Prefabs/SlotMachine.prefab` | Dinler: `SlotSpun`, `SlotFinished`, `SlotRefused`, `UpgradePurchased`, `CurrencyChanged` | Hazır, testli; görünüşü Play onayı bekliyor |
| GiftFeedback | Adım sesleri ve parçacıkları, fırtınada konfeti, komboyla artan kâğıt (paylaşılan kaynaklar) | `Scripts/Presentation/GiftFeedback.cs`, `Prefabs/GiftFeedback.prefab` | Dinler: `GiftOpenStepped`, `ComboChanged`, `SnowstormStarted`, `SnowstormEnded` | Hazır, testli |
| ComboChime | Komboda kutu başına tırmanan nota | `Scripts/Presentation/ComboChime.cs`, `Prefabs/Juice.prefab` | Dinler: `ComboChanged` | Hazır, testli |
| WinSounds | Büyük kutunun son vuruşlarında tizleşen tıkırtı, oyuncağın değerine göre küçük, orta veya büyük kazanç sesi | `Scripts/Presentation/WinSounds.cs`, `Prefabs/Juice.prefab` | Dinler: `GiftOpenStepped`, `GoldenToyFound`, `GiftOpened` | Hazır, testli |
| MusicPlayer | Sakin, kombo ve fırtına için ayrı müzik; snapshot'larla aralarında geçer, fırtına müziği hep baştan başlar | `Scripts/Presentation/MusicPlayer.cs`, `Prefabs/Juice.prefab`, `Audio/GameMixer.mixer` | Dinler: `ComboChanged`, `SnowstormStarted`, `SnowstormEnded` | Hazır, testli |
| SnowstormSnow | Fırtınada oyuncunun çevresine yağan kar | `Scripts/Presentation/SnowstormSnow.cs`, `Prefabs/Juice.prefab` | Dinler: `SnowstormStarted`, `SnowstormEnded` | Hazır, testli |
| CameraFeel | Dev kutuda ve Altın Hediye'de sarsıntı, fırtınada görüş açısı dalgası | `Scripts/Presentation/CameraFeel.cs`, `Prefabs/Player.prefab` | Dinler: `GiftOpenStepped`, `GiftBlasted`, `GoldenGiftStepped`, `SnowstormStarted`, `SnowstormEnded` | Hazır, testli |
| HallWarmth | Kalan orana göre lambaları ve ortam ışığını ısıtır | `Scripts/Presentation/HallWarmth.cs`, `Prefabs/FactoryLighting.prefab` | Dinler: `PileProgressChanged` | Hazır, testli |
| LightString | Her %10'da bir yanan ağaç ve duvar ışıkları | `Scripts/Presentation/LightString.cs`, `Prefabs/HallDecor.prefab` | Dinler: `PileProgressChanged` | Hazır, testli |
| FireFlicker | Şömine ışığının titremesi | `Scripts/Presentation/FireFlicker.cs`, `Prefabs/HallDecor.prefab` | — | Hazır |
| FloorDecor | Her katın kendi süsleri: sadece bulunulan katınki açık | `Scripts/Presentation/FloorDecor.cs`, `Prefabs/HallDecor.prefab` | — | Hazır, testli |
| DecorSetup | `Noel > Setup` menüsü: salonun kaplaması, ağaçlar, ışıklar, şömine ve oyuncaklar (Poly Christmas modelleri, kendi URP malzemelerimizle) | `Scripts/Editor/` (`DecorSetup`, `HallSetup`, `ChristmasPack`) | — | Hazır |
| SoundSetup | `Noel > Setup > Rebuild Sounds`: kazanç sesleri, müzik ruh hâlleri. Ses dosyalarını `tools/audio/build_sounds.py` karıştırır | `Scripts/Editor/SoundSetup.cs`, `Audio/Sounds/` | — | Hazır |
| JuiceSetup | `Noel > Setup` menüsü: mixer, müzik, konfeti, kar, kamera ve ışık | `Scripts/Editor/` (`JuiceSetup`, `MixerSetup`) | — | Hazır |
| Ease | Küçük animasyonlar için eğriler | `Scripts/Presentation/Ease.cs` | — | Hazır |
| GameBootstrap | Tek giriş noktası: kaydı yükler, sistemleri sırayla kurar, başlangıç değerlerini yayınlar | `Scripts/Gameplay/GameBootstrap.cs`, `Prefabs/GameSystems.prefab` | — | Hazır |
| EconomySystem | Kutudaki oyuncağı ve değerini belirler (kombo ve altın oyuncak sadece elle açılanda), öğütücünün Neşe'sini cüzdana koyar; kombo ve fırtına saatleri | `Scripts/Gameplay/EconomySystem.cs`, `Prefabs/GameSystems.prefab` | Dinler: `GiftUnwrapped`, `GrindFinished`, `UpgradePurchased`; yayınlar: `GiftOpened`, `GoldenToyFound` | Hazır, testli |
| Wallet | Para birimleri; ekleme ve harcama tek yerden | `Scripts/Gameplay/Wallet.cs` | Yayınlar: `CurrencyChanged` | Hazır, testli |
| ComboTracker | Art arda açılışları sayar, çarpanı ve sönmeyi hesaplar | `Scripts/Gameplay/ComboTracker.cs` | Yayınlar: `ComboChanged` | Hazır, testli |
| SnowstormController | Kar Fırtınası süresi ve çarpanı | `Scripts/Gameplay/SnowstormController.cs` | Yayınlar: `SnowstormStarted`, `SnowstormEnded` | Hazır, testli |
| RewardCalculator | Oyuncak: değer × kombo × fırtına; yük: değer × güç × yük bonusu | `Scripts/Gameplay/RewardCalculator.cs` | — | Hazır, testli |
| HUD | Neşe, kalan hediye, çanta, ne yapılacağını söyleyen ipucu, kombo, fırtına süresi, nişan noktası | `Scripts/Presentation/` (`JoyCounter`, `GiftsLeftCounter`, `BagHud`, `HandsHint`, `ComboDisplay`, `SnowstormDisplay`, `UiPunch`, `UiBar`), `Prefabs/Hud.prefab` | Dinler: `CurrencyChanged`, `PileProgressChanged`, `BagChanged`, `BagRefused`, `HandsChanged`, `PileFocused`, `OpenableFocused`, `ComboChanged`, `SnowstormStarted`, `SnowstormEnded` | Hazır, testli |
| RewardPopups | Çıkan oyuncağın adı, patlamanın büyüklüğü, öğütücüden ve şans makinesinden gelen Neşe | `Scripts/Presentation/RewardPopups.cs`, `Prefabs/Hud.prefab` | Dinler: `GiftOpened`, `GoldenToyFound`, `GiftBlasted`, `ComboChanged`, `SnowstormStarted`, `SnowstormEnded`, `GrindFinished` | Hazır, testli |
| EconomySetup | `Noel > Setup` menüsü: ekonomi ayarı, metin tablosu, sistemler ve HUD | `Scripts/Editor/EconomySetup.cs` | — | Hazır |
| GiftPile | Yığının sahnedeki yüzü: colliderlar, kaymalar, alınan kutular için havuz, elfler için kutu seçimi, kayıt | `Scripts/Gameplay/GiftPile.cs`, `Prefabs/GiftPile.prefab` | Dinler: `GiftUnwrapped`; yayınlar: `PileProgressChanged`, `PileBoxTaken`, `PileBoxRolled` | Hazır, testli |
| PileGrid, PileCell, PileStand | Katın kutularının sütun sütun verisi (yükseklikler metre olarak) ve her kutunun hücresindeki duruşu: doldurma, alma, yuvarlanma, kayda yazma | `Scripts/Gameplay/PileGrid.cs`, `PileCell.cs` | — | Hazır, testli |
| SaveService, SaveData | JSON kayıt dosyasını güvenli yazar ve okur | `Scripts/Core/SaveService.cs`, `Scripts/Core/SaveData.cs` | — | Hazır, testli |
| AutoSave | 30 sn'de bir ve çıkışta kaydeder | `Scripts/Gameplay/AutoSave.cs`, `Prefabs/GameSystems.prefab` | — | Hazır, testli |
| UpgradeService, UpgradeSystem | Yükseltme seviyeleri, kilitler, kat şartı, maliyet, satın alma ve kayıt; satılanların listesi prefab'da | `Scripts/Gameplay/UpgradeService.cs`, `UpgradeSystem.cs`, `Prefabs/GameSystems.prefab` | Yayınlar: `UpgradePurchased` | Hazır, testli |
| IUpgradeEffect, StatEffect | Bir yükseltmenin neyi değiştirdiği; `StatEffect` seviyeye göre bir `StatId` değerini belirler, ekler veya çarpar | `Scripts/Gameplay/` | — | Hazır, testli |
| Geliştirme ağacı | Dallanan yükseltmeler, sürükleme ve yakınlaştırma, seçilenin ayrıntısı, alma ve ret sesi; HUD'da alınabilir olunca parlayan ipucu | `Scripts/Presentation/` (`UpgradeTreePanel`, `UpgradeNode`, `TreeZoom`, `ShopHint`), `Prefabs/Shop.prefab`, `Prefabs/UpgradeNode.prefab` | Dinler: `ShopToggled`, `CurrencyChanged`, `UpgradePurchased` | Hazır, testli |
| ShopSetup, UpgradeTable | `Noel > Setup` menüleri: yükseltmeler ve ağaç ekranı; `Reset Upgrades` tabloyu bütün yükseltme dosyalarına yazar, tabloda olmayanları siler | `Scripts/Editor/ShopSetup.cs`, `UpgradeTable.cs`, `UiSetupUtility.cs` | — | Hazır |
| UiTheme | `Noel > Setup > Apply UI Theme`: font (Grandstander), yeşil-altın paneller, yazı kenarları; çubuklar ve ağacın ince parçaları (`UiPolish`); bütün arayüz prefab'larına uygular | `Scripts/Editor/UiTheme.cs`, `Scripts/Editor/UiPolish.cs`, `Art/Fonts/`, `Art/UI/` | — | Hazır; görünüş Play onayı bekliyor |
| ElfHelper | Yığına tırmanır, kutu açar, oyuncağı makineye atar; oyuncuya yakın ve yıldızlı kutulara dokunmaz; sahnede altı elf | `Scripts/Gameplay/ElfHelper.cs`, `Prefabs/Elf.prefab` | Dinler: `GiftOpened` | Hazır, testli |
| TrashElf | Çöpçü Elf: `SweeperSpeed` alınınca şöminenin yanında belirir, en yakın kâğıt topuna gider, on kâğıt toplayınca şömineye atar (`Stove.Burn`) | `Scripts/Gameplay/TrashElf.cs`, `Prefabs/Sweeper.prefab` | — (`PaperTrash.Pick`) | Hazır, Play onayı bekliyor |
| ElfView | Elfin (ve çöpçü elfin) gelişi, zıplaması ve çalışma hareketi; çöpçünün çuvalı kâğıtla büyür | `Scripts/Presentation/ElfView.cs`, `Prefabs/Elf.prefab`, `Prefabs/Sweeper.prefab` | — (`ElfHelper.State`, `TrashElf.State`) | Yer tutucu model |
| ElfSetup | `Noel > Setup` menüsü: elf ve altı kişilik takım | `Scripts/Editor/ElfSetup.cs` | — | Hazır |
| ToySetup, HandsSetup, GrinderSetup | `Noel > Setup` menüleri: oyuncaklar (Poly Christmas modellerinden), eller ve aletler, öğütücü | `Scripts/Editor/` | — | Hazır |
| FloorDecorSetup, FloorDecorParts | Çelenkler, tavan süsleri, halılar ve katlara özel eşyalar; `Build Decorations` çalıştırır | `Scripts/Editor/` | — | Hazır |
| SlotSetup, ModelBuilder, MachineParts, ToolModels | `Noel > Setup > Build Slot Machine`: şans makinesi. `ModelBuilder` yuvarlak kenarlı kutu, tornalanmış parça, bant ve borulardan model kurar; `MachineParts` iki makinenin ortak parçaları, `ToolModels` eldeki aletler | `Scripts/Editor/`, `Art/Machines/`, `Art/Tools/` | — | Hazır |
| SceneWiring | `Noel > Setup > Connect Scene`: sahnedeki bütün referansları bağlar, her kurulumdan sonra en son çalışır | `Scripts/Editor/SceneWiring.cs` | — | Hazır |
| GoldenGiftController, GoldenPlan | Altın Hediye'nin sırasını, yerini ve kurdele parçalarını tohumdan türetir; zamanı gelince hediyeyi çıkarır | `Scripts/Gameplay/`, `Prefabs/GoldenGift.prefab` | Dinler: `PileProgressChanged`; yayınlar: `GoldenRibbonCollected`, `GoldenGiftAppeared` | Hazır, testli |
| GoldenGift (IOpenable) | Yedi adımlı özel açılış | `Scripts/Gameplay/GoldenGift.cs`, `Prefabs/GoldenGift.prefab` | Yayınlar: `GoldenGiftStepped`, `GoldenGiftOpened` | Hazır, testli |
| GoldenSigns, GoldenFeedback, GoldenGiftView | Işık, pırıltı, zil; kurdele ve açılış sesleri, kıvılcım; hediye ve anahtar animasyonu | `Scripts/Presentation/`, `Prefabs/GoldenGift.prefab` | Dinler: `GoldenRibbonCollected`, `GoldenGiftAppeared`, `GoldenGiftStepped`, `GoldenGiftOpened`, `GiftOpenStepped`, `OpenableFocused` | Yer tutucu model |
| GoldenHud | Kurdele sayacı ve buluş mesajları | `Scripts/Presentation/GoldenHud.cs`, `Prefabs/GoldenHud.prefab` | Dinler: `GoldenRibbonCollected`, `GoldenGiftAppeared`, `GoldenGiftOpened` | Hazır |
| EndingSequence, FactoryDoor | Kapıya yürüyüş, kapının açılması, Noel sabahı, teşekkür ekranı, oyuna dönüş | `Scripts/Presentation/`, `Prefabs/Ending.prefab`, `Prefabs/FactoryDoor.prefab` | Dinler: `GoldenGiftOpened` | Hazır, testli; yer tutucu manzara (009) |
| PlayTime | Toplam oyun süresi | `Scripts/Gameplay/PlayTime.cs`, `Prefabs/GameSystems.prefab` | — | Hazır, testli |
| GoldenSetup, EndingSetup | `Noel > Setup` menüleri: Altın Hediye; kapı ve bitiş | `Scripts/Editor/` | — | Hazır |
| PileSetup | `Noel > Setup` menüsü: yığın prefab'ı | `Scripts/Editor/PileSetup.cs` | — | Hazır |
| SaveMenu | `Noel > Save` menüsü: kaydı sil, klasörü göster, Altın Hediye'ye, baca kapağına veya özel kutulara atla (yedekli), yedeği geri yükle | `Scripts/Editor/SaveMenu.cs` | — | Hazır |
| CartonSetup | `Rebuild Gift Carton` menüsü: kâğıdın altındaki koli (gövde, kanatlar, bant, iç kâğıt, ışık) ve yırtık kenarlı kâğıtlar; dokusunu `CartonTexture` çizer | `Scripts/Editor/CartonSetup.cs`, `CartonTexture.cs` | — | Hazır |
| GiftShapeSetup, GiftMeshBuilder, GiftPapers | `Rebuild Gift Shapes` menüsü: Poly Christmas hediyelerinden her boyda kutu, kâğıt desenleri ve renkleri; biçim ve kâğıt tabloları burada | `Scripts/Editor/` | — | Hazır, testli |
| HandMeshes | Poly Christmas'taki kişinin kolunu keser, parmak kemiklerini büküp üç duruşu mesh yapar (`Rebuild Arms and Tools`) | `Scripts/Editor/HandMeshes.cs`, `HandsSetup.cs` | — | Hazır |
| GiftSetup | `Noel > Setup` menüsü: kutular, türler ve geri bildirim | `Scripts/Editor/GiftSetup.cs`, `GameAudio.cs`, `SetupUtility.cs` | — | Hazır |
| NumberFormatter | Büyük sayıları kısaltır, aşağı yuvarlar: Türkçede 1.200, 12,3 bin, 3,4 milyon; İngilizcede 1,200, 12.3K, 3.4M | `Scripts/Core/NumberFormatter.cs` | — | Hazır, testli |
| ObjectPool&lt;T&gt; | Genel nesne havuzu, önceden doldurulabilir | `Scripts/Core/ObjectPool.cs` | — | Hazır, testli |
| NoelInput | `Player` ve `UI` action map'leri, klavye/fare + gamepad | `Input/NoelInput.inputactions` | — | Hazır, testli |
| PlayerController | Birinci şahıs yürüme ve bakış (CharacterController) | `Scripts/Gameplay/PlayerController.cs`, `Prefabs/Player.prefab` | — (`Move`, `Look` action'ları) | Hazır, testli |
| PlayerInputGate | `Player` map'ini ve imleç kilidini yönetir; oyun, dükkân, duraklatma, ara sahne ve bitiş ekranı kipleri | `Scripts/Gameplay/PlayerInputGate.cs`, `Prefabs/Player.prefab` | Yayınlar: `ShopToggled` (`Pause`, `ToggleShop`, `UI/Cancel` action'ları) | Hazır, testli |
| FactorySetup | `Noel > Setup` menüsü: oyuncu, oda ve ışık prefab'larını kurar | `Scripts/Editor/FactorySetup.cs` | — | Hazır |
| ProjectSetup | `Noel > Setup` menüsü: eksik sahneleri ve build listesini kurar | `Scripts/Editor/ProjectSetup.cs` | — | Hazır |

Yollar `Assets/_Project/` altındadır. Testler: `Tests/EditMode`, `Tests/PlayMode`.
| BoostSystem, BoostDefinition | Geçici etkiler: süreyle veya hediye sayısıyla biter, `GameStats`'ta ayrı katman, kayda geçer; rafın ödülünü de uygular | `Scripts/Gameplay/`, `Prefabs/GameSystems.prefab` | Yayınlar: `BoostStarted`, `BoostEnded`, `StatsChanged` | Hazır, testli |
| GiantGift (IOpenable) | Kapağın üstüne düşen Dev Hediye; açılmadan baca açılmaz | `Scripts/Gameplay/`, `Prefabs/Chimney.prefab` | Yayınlar: `GiantGiftFell`, `GiantGiftLanded`, `GiantGiftStepped`, `GiantGiftOpened` | Hazır, testli |
| RequestBoard, RequestNote (IOpenable) | Panodaki üç elf isteği: seçer, sayar, öder | `Scripts/Gameplay/`, `Prefabs/RequestBoard.prefab` | Dinler: oyun olayları; yayınlar: `RequestChanged`, `RequestDone`, `RequestClaimed` | Hazır, testli |
| ToyShelf, ShelfPlace (IOpenable) | Koleksiyon: bulunan oyuncak bekler, oyuncu raftaki yerine koyar; her oyuncak değer artışı, dolan sıra (set) kalıcı ödül | `Scripts/Gameplay/`, `Prefabs/ToyShelf.prefab` | Dinler: `GiftOpened`, `GoldenToyFound`; yayınlar: `ToyFound`, `ToyShelved`, `ShelfSetCompleted` | Hazır, testli |
| FloorEventSystem, EventTarget (IOpenable) | Kata özgü olay: zamanı, hedefleri; yakalanan hedef başına Neşe ve hedef yığına dalıp `GiftBlast.Strike` ile hediyeleri patlatır, sonunda hepsi yakalandıysa `AllBoost`, kaçırıldıysa `MissBoost` kartı | `Scripts/Gameplay/`, `Prefabs/FloorEvents.prefab` | Yayınlar: `FloorEventStarted`, `FloorEventEnded`, `EventTargetHit`, `EventTargetPaid`, `FloorEventScored` | Hazır, testli |
| CollectionBook (IOpenable) | Rafın yanındaki kürsüde defter; açılınca `PlayerInputGate` kitap moduna geçer (yürüme yok, sağ/sol sayfa çevirir, Esc / gamepad doğu kapatır) | `Scripts/Gameplay/`, `Prefabs/ToyShelf.prefab` | Yayınlar: `CollectionBookToggled`, `CollectionBookTurned` | Hazır, testli |
| CollectionBookHud, BookPageView, BookToySlot, ToyFoundCard | Açık defter: kırmızı kapak, iki krem sayfa; ilk sayfa anlatım, sonra her sayfada bir set, her oyuncağın resmi (bulunmayan karanlık gölge), sayfa çevirme animasyonu ve sesi; yeni oyuncak kartı | `Scripts/Presentation/`, `Prefabs/Hud.prefab` (`Editor/BookSetup.cs` kurar) | Dinler: `CollectionBookToggled`, `CollectionBookTurned`, `ToyFound` | Hazır |
| ToyIconBaker (Editor) | `Noel > Setup > Bake Toy Icons`: her oyuncağın resmini çeker, `Art/ToyIcons/`, `ToyType.Icon` | `Scripts/Editor/ToyIconBaker.cs` | — | Hazır |
| GiantGiftView, RequestBoardView, ToyShelfView, EventTargetView, FloorEventFeedback | Dördünün görünüşü, parçacıkları ve sesleri | `Scripts/Presentation/` | Dinler: yukarıdaki olaylar | Hazır |
| MainMenu, PauseMenu, SettingsPanel, ConfirmPanel, SettingsApplier | Ana menü (kapak, devam/yeni oyun), Esc menüsü (oyunu durdurur), ayarlar (ses, fare, tam ekran, dil; PlayerPrefs; dil değişince sahne yeniden yüklenir), onay penceresi; `LocalizedText` sabit etiketleri seçili dilde yazar | `Scripts/Presentation/`, `Prefabs/MainMenu.prefab`, `Prefabs/PauseMenu.prefab`, `Scenes/MainMenu.unity` | Dinler: `PauseToggled`; yayınlar: `RestartRequested` | Hazır |
| FloorEventHud | Olay kartı (başlangıç, sonuç ve sayan Neşe) ve üstteki canlı sayaç | `Scripts/Presentation/`, `Prefabs/Hud.prefab` | Dinler: `FloorEventStarted`, `FloorEventScored`, `FloorEventEnded` | Hazır |
| RequestHud, BoostHud, NewsBanner | Ekrandaki istekler, süren etkiler ve olaylar, kısa haberler | `Scripts/Presentation/`, `Prefabs/Hud.prefab` | Dinler: yukarıdaki olaylar | Hazır |
| ExtrasSetup, ExtrasData, GiantGiftSetup | `Build Extras` menüsü: beş özelliğin verisi ve prefab'ları | `Scripts/Editor/` | — | Hazır |
| PaperTrash, TrashHeap (IOpenable) | Elde açılan her hediyenin kâğıdı yerde bir top olur; her topa bakıp tıklayınca çuvala girer (Kâğıt Mıknatısı çevresindekileri de alır, çuval `SackCapacity` kadar); yerde çok kâğıt yürümeyi yavaşlatır | `Scripts/Gameplay/`, `Prefabs/Trash.prefab`, `Prefabs/TrashHeap.prefab` | Dinler: `GiftOpened`; yayınlar: `TrashChanged`, `TrashHeapChanged`, `TrashCollected`, `SackRefused`, `TrashMessChanged` | Hazır, testli |
| Stove (IOpenable) | Sol duvardaki şöminede, öğütücünün yanında. Çuvalı yakar; harlıyken öğütücüyü güçlendiren geçici etkiyi uzatır (`StoveSeconds` süreyi, `StovePower` Neşe çarpanını büyütür) | `Scripts/Gameplay/Stove.cs`, `Prefabs/Stove.prefab` | Yayınlar: `StoveFed`, `StoveRefused` | Hazır, testli |
| TrashHeapView, TrashFeedback, StoveView, SackHud | Düşen kâğıt topları, çuvala ve ateşe uçan toplar (giderek incelen ses), şöminedeki ateş (kor, iki katman alev, kıvılcım, ışık) adım adım büyür, çuval sayacı | `Scripts/Presentation/` | Dinler: yukarıdaki olaylar | Hazır |

## Veri (ScriptableObject'ler)

| SO | Ne tutar | Nerede |
| --- | --- | --- |
| PlayerConfig | Yürüme hızı, ivme, yerçekimi, fare ve gamepad hassasiyeti, bakış sınırı, açma mesafesi | `Data/PlayerConfig.asset` |
| EconomyConfig | Kombo eşikleri ve süreleri, fırtına süresi ve çarpanı | `Data/EconomyConfig.asset` |
| FactoryConfig | Katların listesi, yukarıdan aşağı | `Data/Floors/FactoryConfig.asset` |
| FloorConfig | Katın adı, yığını, oyuncak çarpanı, kâğıt sertliği | `Data/Floors/` (5 kat) |
| PileConfig | Toplam hediye, kutu türleri, hücre boyu, yığının biçimi, kayma, havuz | `Data/Floors/…_Pile.asset` |
| GiftShape | Bir kutu biçiminin eni, boyu, derinliği ve mesh'leri | `Data/GiftShapes/` |
| SpecialGiftsConfig | Anahtarların sıklığı; kaçan kutunun tepki süresi ve zıplama uzaklığı | `Data/SpecialGiftsConfig.asset` |
| BlastConfig | Elden çıkan patlamanın büyüklüğü, hızı, aynı anda açık kutu sınırı | `Data/BlastConfig.asset` |
| BoostDefinition | Geçici etkiler: ocak ve kazan | `Data/Boosts/` |
| GiantGiftConfig | Dev Hediye'nin düşüşü, vuruşları, ödülü | `Data/GiantGiftConfig.asset` |
| RequestConfig, RequestDefinition | Elf isteklerinin sıklığı, miktarları, ödülleri | `Data/RequestConfig.asset`, `Data/Requests/` |
| ShelfConfig | Raftaki oyuncakların sırası ve ödülü | `Data/ShelfConfig.asset` |
| FloorEventDefinition | Kat olayının süresi, hedefleri, ödülü | `Data/Events/` |
| TrashConfig | Kâğıdın topları, dağınıklığın yavaşlatması, ocağın kâğıt başına süresi (çuvalın kapasitesi ağaçtan: `sack`) | `Data/TrashConfig.asset`, `Data/Boosts/Stove.asset` |
| TextTable | Oyuncunun okuduğu bütün metinler, anahtarla; Türkçe ve İngilizce (`Localization.Current`). İngilizceler `Data/Text/English.json`'dan `Noel > Setup > Import English Texts` ile gelir | `Data/Text/TextTable.asset` |
| GiftBoxType | Ağırlık, vuruş sayısı, oyuncaklar ve şansları, fırtına başlatma, patlama, prefab, biçimler, görünüşler, boyutlar, melodi | `Data/GiftBoxTypes/` (Star ve Blast ortak; Small, Ribboned ve Giant her katta ayrı) |
| ToyType | Kimlik, değer, mesh ve malzemeler | `Data/Toys/` (35 oyuncak) |
| HandsConfig | Eldeki kutunun boyu ve açısı, tıklama aralığı, oyuncağın gösterilme süresi | `Data/HandsConfig.asset` |
| GrinderConfig | En az oyuncak, yük bonusu, bekleme, atma hızı | `Data/GrinderConfig.asset` |
| SlotConfig | Bahis baremleri, ödüller ve ağırlıkları, makaraların sırası, dönme süreleri | `Data/SlotConfig.asset` |
| UpgradeDefinition | Kimlik, seviye seviye fiyat ve kat şartı, etki, kilit, daldaki yeri | `Data/Upgrades/` (27 yükseltme) |
| StatEffect | Hangi değer, nasıl (belirle, ekle, çarp), seviye seviye kaç | `Data/Upgrades/…Effect.asset` |
| GoldenGiftConfig | Belirme aralığı, yer, kurdele sayısı, açılış adımları, parıltı ve zil eğrileri | `Data/GoldenGiftConfig.asset` |
| ElfConfig | Geliş süresi, yürüme ve tırmanma hızı, vuruş gücü, oyuncuya bırakılan alan | `Data/ElfConfig.asset` |

## Sahneler

| Sahne | İçinde ne var |
| --- | --- |
| Boot | Boş (build sırası 0) |
| MainMenu | Boş (build sırası 1) |
| Factory | `FactoryBlockout`, `FactoryLighting`, `Player`, `GameSystems`, `Hud`, `GiftFeedback`, `GiftPile`, `Grinder`, `Shop`, `Elf_1`–`Elf_6`, `GoldenGift`, `GoldenHud`, `FactoryDoor`, `Ending`, `HallDecor`, `Juice`, `Chimney`, `Magic` prefab'ları (build sırası 2) |