# 034 — Dev Hediye hissi, koleksiyon kitabı, zor istekler, hissedilen kat olayları

**Durum:** Bitti (Play onayı bekliyor, 2026-12-07)

## İstek
032'nin 3, 4, 5 ve 8. maddeleri. Kullanıcı: "ne kaldıysa yap, en son test ederim".

## Yapılanlar
- [x] **Dev Hediye:** her vuruşta sarsıntı, ses perdesi ve kıvılcım büyür, tok bir gümleme gelir; kurdele kopunca patlama sesi, kıvılcım ve ışık; açılışta gümbürtü, fanfar, kıvılcım, toz ve parlama. Oyuncak yağmuru 100 oyuncak (her biri 3 kat değerli), 2,4 sn.
- [x] **Koleksiyon:**
  - Yeni oyuncak bulununca "Yeni oyuncak!" / "Altın oyuncak!" kartı: adı, gözün önünde dönen oyuncak, zil sesi (2,6 sn). Haber şeridi artık bunu yazmıyor.
  - Rafın solunda kürsüde **koleksiyon defteri** (kürsü odaya bakar): açılınca gerçek bir defter, iki sayfa yan yana. İlk sayfa koleksiyonun nasıl işlediğini anlatır; sonraki her sayfa bir set: adı, ödülü, beş oyuncağın resmi ve adı. Bulunmayanlar karanlık gölge ve "???", rafa konmayı bekleyenlerde yeşil "Rafa koy!" etiketi, altınlar altın çerçeveli; dolan sette "Tamam!" damgası. Sayfalar Geri/İleri düğmeleri, sağ/sol ok tuşları veya gamepad ile çevrilir (açılarak döner, kâğıt sesi); X, Esc veya gamepad doğu kapatır. Defter açıkken oyuncu yürümez.
  - Rafa koyma: uçuşta ışıltı izi, varışta konfeti ve "pop", set dolunca çok daha büyük konfeti.
- [x] **İstekler:** miktarlar 2–4 kat arttı (oyuncak 150–300, kombo 50–120, eller 80–160, yükseltme 2–4, patlama 60–120, altın 4–8, kilitli 3–5, kaçak 3–5); alınan isteğin yerine yenisi 90 sn sonra gelir; ödül 200 / 260 / 350 oyuncak değerinde Neşe.
- [x] **Kat olayları:** yakalanan her hedef anında Neşe verir (25, buzda 35 oyuncak değerinde; hedefte "+" yazısı). Olay bitince: hepsi yakalandıysa "Kusursuz Yakalayış" kartı (60 sn oyuncak değeri ×2), kaçırılan olduysa "Kaçan Fırsat" (45 sn ×0,7), buzlarda "Donmuş Ayaklar" (45 sn yürüme ×0,7, öğütme 1,4 kat yavaş). Haber: "Olay bitti: X / Y yakalandı, +Z Neşe". Coşan kazanda bedel yok.
- [x] **İkinci tur (kullanıcı: olaylar hâlâ düz, oyuncak bulmak olay değil, çöpler hep top):**
  - Olay başlarken ortada büyük kart (adı ve ne yapılacağı), olay boyunca üstte "Uçan Hediyeler: 3 / 8 yakalandı · 24 sn", her yakalayışta tonu bir öncekinden yüksek ses, hafif kamera sarsıntısı. Hedeflerin arkasında altın ışıltı izi. Bitişte sonuç kartı: "Kusursuz!" ya da "Olay bitti", kaç tane yakalandığı, kazanılan ya da kaybedilen kart, Neşe sayarak artar. Haber şeridi artık olayları yazmıyor.
  - Yeni oyuncak kartı 3,6 sn: oyuncağın etrafında ışıltı patlaması, altında setin adı ve doluluğu ("Ağaç Süsleri 2 / 5") ve setin beş oyuncağının küçük resimleri; yenisi yerine zıplayarak oturur.
  - Çöp 12 görünüm: buruşuk top (kırmızı, yeşil, beyaz), yırtık ambalaj kâğıdı (altın, mavi, kırmızı), kıvrık kurdele (kırmızı, altın), ezilmiş kutu (karton, yeşil), kâğıt şeritleri (beyaz, pembe).
- [x] **Üçüncü tur (kullanıcı: olayın oyuna etkisi az, yazılar üst üste biniyor, arayüz büyük):**
  - Yakalanan hedef yığına dalar (yay çizip takla atarak) ve düştüğü yerde yığını patlatır: rüzgârda ve askerde 12, buzda 18, yıldızda 10 hediye açılır, oyuncakları makineye uçar. Neşe de anında ödenmeye devam eder.
  - Yazılar ayrı şeritlerde: üstte kar fırtınası çubuğu, altında olay sayacı, onun altında olay kartı (haber şeridinin yeri; kart ekrandayken haberler bekler, olayın kendi kart haberi tekrar yazılmaz). Yeni oyuncak kartı ekranın ortasında, nişangâhın altında.
  - Bütün arayüz yaklaşık %15 küçük: bütün canvas'ların referans çözünürlüğü 1920×1080 yerine 2240×1260 (`Noel > Setup > Apply UI Scale`).
- [x] Fiyatlar yeniden yayıldı (simülasyon: ölçülen oyuncu yaklaşık 132 dk, en uzun bekleme 5 dk).
- [ ] Kullanıcı Play'de baksın.

## Notlar
- Yeni olaylar: `CollectionBookToggled`, `CollectionBookTurned`, `EventTargetPaid`, `EventTargetLanded`, `FloorEventScored`. Olay patlamaları katı hızlandırır; simülasyona henüz eklenmedi (Play'de tempo bakılacak). `FloorEventDefinition`'a `AllBoost` ve `MissBoost` eklendi; olay ödülü artık öğütücüye oyuncak değil, doğrudan Neşe.
- Kurulum: `Noel > Setup > Reset Upgrades`, `Bake Toy Icons`, `Build Extras`, `Connect Scene` (çalıştırıldı). Oyuncak resimleri `Art/ToyIcons/`; yeni oyuncak eklenince `Bake Toy Icons` yeniden çalıştırılır.
- 032-6 (şömine hep harlı) sadece Play'de bakılacak.
- Testler: EditMode 154/154, PlayMode 113/113, defter düzeltmesinden sonra EditMode 154/154 ve ExtrasTests 10/10 (yeni defter testi), ShopTests 7/7, PlayerControllerTests 5/5 (olay testi artık öğütücü yerine Neşe artışına bakıyor). Metin sığma kontrolü temiz.
- İkinci turdan sonra tam set: EditMode 154/154, PlayMode 114/114.
- Üçüncü turdan sonra tam set: EditMode 154/154, PlayMode 114/114.
