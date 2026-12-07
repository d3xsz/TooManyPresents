# 029 — Kâğıt çöpü, çuval ve soba; öğütücünün barı ve sesi

**Durum:** Bitti (Play onayı bekliyor, 2026-12-05)

## İstek
Yırtılan paketlerin çöpü olsun, çuvala doldurulup atılsın. Öğütücünün barı dolarken yavaşça kırmızıdan yeşile yükselsin. Öğütücüye giren her oyuncağın sesi çıksın.

## Yapılanlar
- [x] Elde açılan her hediyenin kâğıdı yere düşer; yakındaki kâğıtlar bir yığında toplanır (yığın başına en çok 12).
- [x] Yığına bakıp tıklayınca kâğıt çuvala girer. Çuval 60 kâğıt alır; dolunca daha fazlasını almaz.
- [x] Arka duvardaki sobaya tıklayınca çuval boşalır. Her kâğıt sobayı 4 saniye harlar, en çok 4 dakika. Soba harlıyken öğütücü %25 daha kısa sürede öğütür ve 1,5 kat Neşe verir.
- [x] Yerde 40'tan fazla kâğıt olunca yürüme yavaşlar; 160 kâğıtta %75 hıza iner.
- [x] Çuval sayacı çantanın üstünde, ilk kâğıtla görünür. Yerdeki ve çuvaldaki kâğıt kayda geçer; alt kata inince yerdekiler orada kalır, çuvaldaki seninle gelir.
- [x] Öğütücünün barı artık hep makinenin kapasitesine göre dolar ve yavaşça yükselir; lambaları kırmızıdan sarıya, yeşile gider.
- [x] Öğütücüye düşen her oyuncağın sesi, düştüğü anda çalar (çok hızlı gelenler birleşir).
- [x] Fiyatlar yeniden ayarlandı: ölçülen oyuncu için yaklaşık 2 saat 33 dakika.
- [ ] Kullanıcı Play'de baksın.

## Notlar
- Sayılar `Data/TrashConfig.asset` içinde, sobanın etkisi `ExtrasData` içinde ("stove"). Kurulum `Noel > Setup > Build Extras` (`TrashSetup`), sonra `Connect Scene`.
- Elflerin ve patlamanın açtığı hediyeler kâğıt bırakmaz.
- Önceki ses hatası: üç ses kaynağı her oyuncakta yarım saniye sonrasına kuruluyordu ve hızlı gelen oyuncaklar bekleyen sesi siliyordu.
