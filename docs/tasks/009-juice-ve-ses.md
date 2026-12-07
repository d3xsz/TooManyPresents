# 009 — His, ses ve görsel cila

**Durum:** Kısmen (3 Aralık 2026; kod hazır, Play onayı ve ses dosyaları kullanıcıda)

> Açma ritüeli 011 ile değişti; buradaki ses, müzik, ışık ve salon işleri geçerli. Ölçümün güncel hâli 011'de.

## Amaç
Mini sürümü tatmin edici yapan katman.

## Yapılacaklar
- [x] Asset Store'dan low-poly Noel paketi seçimi için kullanıcıya 2–3 öneri sun; kullanıcı indirir (`Assets/ThirdParty/`).
- [x] Parçacıklar: kâğıt parçaları, kurdele kopuşu, konfeti, kar (Kar Fırtınası'nda yoğun). Havuzdan.
- [ ] (kod hazır, dosyalar yer tutucu) Ses: kâğıt yırtma (3–4 çeşit, rastgele perde), kurdele, zil, yıldızlı kutu melodisi, kombo yükselince artan ton. Ses dosyaları kullanıcıyla seçilir.
- [x] Kamera: dev kutuda küçük sarsıntı, fırtınada hafif FOV dalgası.
- [x] Müzik: sakin döngü + fırtınada ek katman (AudioMixer snapshot).
- [x] Işık: kalan orana göre salonun ısınması (renk sıcaklığı, ağaç ışıkları).

## Bitti sayılması için
- Kullanıcı Play'de açma hissini "tatmin edici" buldu.
- Performans bütçesi aşılmıyor (Profiler).

## Notlar
- **Parçacık:** konfeti (fırtına başlarken ve fırtınada açılan her kutuda), oyuncuyu izleyen yoğun kar, kombo çarpanıyla artan kâğıt. Hepsi paylaşılan sistemler.
- **Ses:** dördüncü yırtma sesi; kombo için pentatonik dizide tırmanan nota (`ComboChime`). Bütün sesler `GameMixer`'dan geçer (`Sfx`, `Music`).
- **Müzik:** aynı uzunlukta üç sentez katman (sakin, ritim, fırtına); `Calm`, `Combo`, `Storm` snapshot'ları. Ritim katmanı GDD §10'daki "kombo da katman ekler" cümlesinden geldi, ×5'te girer.
- **Kamera:** sarsıntı yalnızca yerel konumu, fırtına yalnızca görüş açısını değiştirir; bakış `PlayerController`'da kalır. Elfin açtığı kutu sarsmaz.
- **Işık:** lambalar ve ortam ışığı kalan orana göre ısınır; 4 ağaç ve 6 ışık dizisi her %10'da bir sırayla yanar.
- **Ölçüm:** `JuiceTests.BusyStorm_…`, editörde, fırtına sırasında saniyede 10 tıklama: PlayerLoop ortalama 3,1 ms, aynı anda en çok 5 aktif parçacık sistemi. Steam Deck'te ve build'de ölçülmedi.
- **Kurulum:** önce `Noel > Setup > Build Juice`, en son `Noel > Setup > Build Decorations`.
- **Model paketi:** kullanıcı polyperfect **Poly Christmas**'ı indirdi (`Assets/ThirdParty/polyperfect`). Malzemeleri Built-in hattı için; pakete dokunulmadı, modeller `Materials/Pack_*` ve `Hall_*` URP malzemelerini kullanıyor. İçindeki `URP_PolyChristmas.unitypackage` açılmadı, gerek yok.
- **Salon:** kırmızı-yeşil duvar kâğıdı, ahşap döşeme, tavan kirişleri, yeşil lambri, lamba şapkaları, çelenkli ahşap kapı, yanan şömine, oyuncak masası, kapıda iki fındıkkıran, dışarıda iki kardan adam. Duvar koyulaştığı için lambalar parlatıldı.
- **Bilerek kullanılmayanlar:** paketteki insan ve Noel Baba modelleri (özgün tasarım kuralı); hediye modelleri (yerde durursa açılabilir sanılır, kurdelesi de kapaktan ayrılmadığı için açma ritüeline uymaz).
- **Gerçek müzik gelince:** üç katman aynı uzunluk ve tempoda olmalı. Tek parça seçilirse yalnızca sakin katman değişir; ritim ve fırtına katmanları ona göre yeniden yapılır.

### Asset önerileri (model seçimi yapıldı, müzik bekliyor) (sayfaları 2 Aralık 2026'da kontrol edildi)
| Paket | Fiyat, lisans | Not |
| --- | --- | --- |
| [Kenney Holiday Kit](https://kenney.nl/assets/holiday-kit) (öneri) | Ücretsiz, CC0 | 100 model; ağaç, kulübe. Asset Store'da değil |
| [Low Poly Christmas & Winter Props](https://assetstore.unity.com/packages/3d/props/exterior/low-poly-christmas-winter-props-423484) | 4,99 $, Asset Store EULA | URP uyumlu, tek doku |
| [Low Poly Christmas Pack Free](https://assetstore.unity.com/packages/3d/props/low-poly-christmas-pack-free-184483) | Ücretsiz, Asset Store EULA | 2020 paketi; URP malzemeleri çevrilmeli. İçindeki Noel Baba ve elf kullanılmayacak (özgün tasarım kuralı) |

Müzik: [Winter Lofi, HoliznaCC0](https://freemusicarchive.org/music/holiznacc0/winter-lofi) (CC0, 5 parça). Kâğıt yırtma için uygun bir CC0 dosya henüz doğrulanmadı.
