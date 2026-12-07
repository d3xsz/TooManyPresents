# 007 — İlk Elf (otomasyon)

**Durum:** Bitti (2 Aralık 2026, Play'de onaylandı)

## Amaç
Oyuncunun yerine kutu açan ilk yardımcı.

## Yapılacaklar
- [x] `IAutoOpener` ve `ElfHelper`: belli aralıkla oyuncuya en yakın açılmamış kutuyu seçer, yanına gider (basit NavMesh veya doğrudan lerp), açar.
- [x] İlk Elf yükseltmesi (5 seviye): elfin gelişi, sonra açma hızı artar. Değerler SO'da.
- [x] Elf görseli: yer tutucu küçük figür; kapının altından süzülerek gelme anı (basit animasyon).
- [x] Elfin açtığı kutular da aynı `GiftOpened` olayını yayınlar ama komboya katkı vermez (elle açmak değerli kalsın).

## Bitti sayılması için
- Elf kendi başına kutu açıyor ve Neşe kazandırıyor.
- Elle açmak elfe göre hâlâ daha kârlı (kombo).

## Notlar
- **Hedef seçimi:** oyuncuya en yakın, dokunulmamış kutu. Oyuncunun baktığı kutuya ve 1,8 m yakınındakilere dokunmaz.
- **Yıldızlı kutular oyuncuya kalır** (GDD §7: yıldızlı kutular elle açılınca daha iyidir). Elf yalnız bırakılırsa yığının önünde yıldızlılar birikir.
- **Kombo:** elfin kutusu komboyu artırmaz, süresini uzatmaz ve çarpanını almaz; Kar Fırtınası ×2'si geçerlidir. Son adımı kim yaptıysa kutu onundur (`GiftBox.WasOpenedByHand`).
- **Tempo (tahmin, denge 010'da):** seviye başına kutu arası 4 / 3 / 2,2 / 1,5 / 1 sn (`FirstElfEffect`). Fiyat 150 → 240 → 384 → 614 → 983 Neşe.
- **Hareket:** NavMesh yok; dağın yüzeyini `PileShape` formülünden izler (`GiftPile.GroundAt`). Collider'ı yoktur, oyuncuyu ve bakışı engellemez. Değerler `ElfConfig`'te.
- **Geliş:** kapının altından yassı süzülür, zille kabarır, dağın üstünden zıplayarak oyuncunun tarafına geçer. Kayıt yüklenince de aynı şekilde gelir.
- **`IAutoOpener`** tek metottur (`SetWorking`): yükseltme yalnızca tempoyu bilir, kutuyu nasıl açtığını açıcı bilir.
- **Sayı pop-up'ları** rengini ve boyunu artık ödülün kendisinden alır; yoksa elfin çarpansız ödülü de kombolu görünürdü.
