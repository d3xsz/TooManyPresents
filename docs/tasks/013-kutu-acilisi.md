# 013 — Kutunun içi ve açılışı

**Durum:** Bitti (3 Aralık 2026; kullanıcı Play sonrası onayladı)

## Amaç
Kullanıcı: kâğıt kesilince altından düz kahverengi bir renk çıkıyor, kötü duruyor; kutunun içi açılmalı.

## Yapılacaklar
- [x] Kâğıdın altında dokulu, baskılı karton koli ve şeritli koli bandı.
- [x] Menteşeli dört kanat; son vuruşlarda aralanır, son vuruşta açılır.
- [x] Kolinin içi: kırmızı puantiyeli astar, buruşuk kâğıt, dışarı vuran ışık.
- [x] Eldeki kutu oyuncuya eğilir; oyuncak alınana kadar açık durur.
- [x] Kâğıt parçalarının kenarı yırtık.
- [x] Kullanıcı Play'de açılışı beğenir.

## Bitti sayılması için
- Kullanıcı açılışı beğendi.

## Notlar
- **Vuruş sayısı değişmedi.** 4 ve daha çok vuruşta son vuruştan önceki çeyrek kanatlara ayrılır; daha az vuruşta kanatlar son vuruşta açılır (`GiftBoxView.OpennessAfter`).
- **Kutu artık bekler:** `GiftBox.IsKept` oyuncak alınana kadar doğrudur; `GiftPile` kutuyu ancak ondan sonra havuza alır. Elflerin ve patlamaların kutuları kendiliğinden gider.
- **Ayar:** kanat açıları, eğilme ve ışık `GiftBox.prefab` üzerindeki `GiftBoxView`'da; yıldızlı kutu aynı prefab'ın türevidir.
- **Kurulum:** `Noel > Setup > Rebuild Gift Carton` koliyi ve dokusunu yeniden yapar, tekrar çalıştırılabilir.
- **Görünüş** oyun içinde gözle kontrol edilmedi.
- **Testler:** EditMode 128/128. Tam PlayMode koşusunda 58/59; kalan `ElfPaceTests` barutlu kutunun açtığı hediyeleri de elfe sayıyordu, düzeltildi ve tek başına üç kez geçti (2,5–2,7 sn).
