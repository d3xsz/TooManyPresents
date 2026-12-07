# 003 — Hediye açma ritüeli

**Durum:** Bitti (2 Aralık 2026, açma hissi Play'de onaylandı)

## Amaç
Oyunun kalbi: bir kutuya bakıp 3 adımda açmak ve her adımda tatmin edici geri bildirim.

## Yapılacaklar
- [x] `GiftBoxType` SO: ad, adım sayısı, ödül, ağırlık (spawn şansı), vuruş sayısı (dev kutu), görsel prefab, renk.
- [x] `IOpenable` ve `GiftBox`: Kapalı → Kavrandı → Kurdele → Açıldı durumları; `GiftOpenStepped` ve `GiftOpened` olayları.
- [x] `GiftInteractor`: raycast ile bakılan kutuyu bulur, vurgular, `Open` komutunu iletir.
- [x] Her adım için yer tutucu animasyon (kapak kalkması, kurdelenin kopması, kâğıdın dağılması) — DOTween yok, basit coroutine/tween yardımcıları.
- [x] 4 kutu SO'su: Küçük, Kurdeleli, Dev (5 vuruş), Yıldızlı. Değerler `docs/gdd.md` §5'ten.
- [x] Test için sahnede 10 kutu elle dizilir (yığın 005'te).

## Bitti sayılması için
- Her kutu GDD'deki adım sayısıyla açılıyor.
- Olaylar doğru sırayla yayınlanıyor (EditMode/PlayMode test).
- Kullanıcı açma hissini Play'de onayladı.

## Notlar
- **Adım mantığı:** son adım her zaman açar, sondan bir önceki kurdeleyi keser, öncekiler kavrama/vuruştur (`GiftBox.StateAfter`). Eldivenle 3 → 2 → 1 inmesi (006) bu kuralla çalışır.
- **Dev kutu:** "5 vuruş" toplam 5 `Open` komutu olarak yorumlandı (kavra, 2 vuruş, kurdele, yırt).
- **Hızlı tıklama:** adım sürerken gelen bir tıklama hatırlanır ve adım bitince uygulanır.
- Kutu türleri `Assets/_Project/Data/GiftBoxTypes/` içinde. Ödüller ve yıldızlının %1 şansı GDD'den; diğer ağırlıklar (70/24/5), boyutlar ve süreler başlangıç tahmini.
- SO'daki "ad" alanı görünen isim değil, sabit bir anahtar (`Id`); görünen isim gerekince metin tablosuna eklenir.
- Ödül şimdilik çarpansız yayınlanır; `RewardCalculator` 004'te gelecek.
- Mimari belgedeki listeye `OpenableFocused(IOpenable)` olayı eklendi (vurgulama için).
- Oyuncu `Ignore Raycast` katmanında; yoksa aşağı bakınca ışın oyuncunun kendi kapsülüne çarpıyor.
- **His:** adım animasyonları `GiftBoxView`, ses ve parçacık `GiftFeedback` içinde. Sesler kodla üretilmiş yer tutucu (`Audio/Placeholder/`), 009'da değişecek.
- **005 için:** `GiftBox` etkinleşince sıfırlanır; havuz, kutu pasifken `SetType` çağırıp sonra etkinleştirmeli (türsüz prefab etkin hâlde `Instantiate` edilmemeli). `TestGifts` prefab'ı 005'te sahneden kaldırılacak; `GiftOpeningTests` şu an bu kutuları kullanıyor.
- Her şey `Noel > Setup > Build Gift Boxes` ile kurulur; var olan asset'ler değişmez.
