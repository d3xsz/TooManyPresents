# 023 — Geniş öğütücü ve süslü katlar

**Durum:** Bitti (Play onayı bekliyor, 2026-12-04)

## İstek
Yeni oyuna başlamak; öğütücünün barını güzelleştirmek ve makineyi genişletmek; iki makineyi kenara almak; boş duran odaları süslemek; kalan hediye barının dolu başlayıp azalması; geliştirme açıklamalarının daha ayrıntılı olması; "Kalan Hediye" ve "Altın Kurdele" yazımı; oyun kolu ve Tab yazılarının kalkması.

## Yapılanlar
- [x] Öğütücü 1,7 m yerine 2,5 m geniş; merdaneleri de uzadı. Ön kenarında ampuller var.
- [x] Öğütücünün barı 12 şeker gibi lambadan oluşuyor: kırmızı, sarı, yeşil. Oyuncak düştükçe sırayla yanar, öğütürken makinenin hızında söner ve üstünden ışık geçer.
- [x] Öğütücü sol duvarda, şans makinesi sağ duvarda, karşılıklı. Önlerinde halı, yanlarında dev şeker bastonlar.
- [x] Her katta: çelenkler, tavandan sarkan toplar ve yıldızlar, halılar, çoraplar, Noel Baba'nın köşesi.
- [x] Kata özel: çatıda geyikli kızak ve sandıklar, atölyede tezgâh ve oyuncak rafları, mahzende buz kristalleri ve kardan adamlar, kazan dairesinde kazanlar ve borular, zemin katta şölen masası ve zencefil köyü.
- [x] Kalan hediye barı dolu başlar, azalır.
- [x] 27 geliştirmenin açıklaması yeniden yazıldı; ayrıntı paneli büyüdü ve "Şimdi / Sonraki seviye" yazıyor.
- [x] Oyun kolu ve Tab yazıları kalktı.
- [ ] Kullanıcı Play'de baksın.

## Notlar
- Süsler `FloorDecorSetup` ve `FloorDecorParts` içinde; `Noel > Setup > Build Decorations`, sonra `Connect Scene`. `HallDecor.prefab` her seferinde baştan yapılır, elle değiştirme.
- Yan duvarlarda katı eşya en fazla 1,4 m derin: son katta yığın 14 m geniş. Çatıdaki kızak daha derin, çünkü oradaki yığın küçük.
- Oyun kolu girdisi kodda duruyor (testler onu kullanıyor), sadece yazısı yok. Tuşlar ayarlar ekranında (010) gösterilecek; o zamana kadar geliştirmelerin Tab ile açıldığı oyunda yazmıyor.
