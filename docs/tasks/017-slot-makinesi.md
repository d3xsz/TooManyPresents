# 017 — Şans makinesi (slot)

**Durum:** Bitti (Play onayı bekliyor, 2026-12-04)

## İstek
Odanın bir köşesinde bir slot makinesi dursun. Oyuncu isterse Neşe'siyle oynasın; oynamak zorunlu değil.

## Kararlar (kullanıcı, 2026-12-04)
- Makine geliştirme ağacından alınır.
- Sadece Neşe ile oynanır; gerçek para yok.
- Makaralarda oyunun kendi simgeleri döner.

## Nasıl çalışıyor
- **Noel Şansı** yükseltmesi (Makine dalı, *Keskin Dişler* 4'ten sonra, 1. kattan beri, 1.500 Neşe). Alınınca makine öğütücünün karşı köşesinde belirir ve her katta durur. Sonraki üç seviye ödülleri x1,03 / x1,06 / x1,1 yapar.
- Bir tıklama bir çekiş. Bahsi oyuncu makinenin önündeki düğmelerden seçer (kullanıcı isteği, 2026-12-04): Neşe'nin %1, %5, %10, %25, %50'si veya hepsi; en az 10, hepsi dışında iki haneye yuvarlanır. Düğmeye bakıp tıklanır, seçim kayda geçer. Baremler yüzdedir, çünkü Neşe oyun boyunca 10'dan 10^20'ye çıkar; değerler `SlotConfig._betShares`'te.
- Üç aynı oyuncak kazandırır. 1000 çekişte yaklaşık: yıldız kurabiye x2 (110), şeker baston x3 (70), ayıcık x5 (36), çan x10 (14), kar küresi = kar fırtınası ve bahis geri (22), Noel Baba şapkası x50 (2,5).
- Ortalama geri dönüş bahsin %90'ı, son seviyede %99'u: hiçbir seviyede kutu açmanın yerini tutmaz (test korur).
- Sonuç önce belirlenir, makaralar ona göre durur. Kaybeden çekişin durağı rastgeledir; bilerek "az kalsın" gösterilmez. İlk iki makara aynıysa üçüncüsü yavaşlayarak durur.
- Dönerken oyundan çıkılırsa kazanç kayda geçer.

## Yapılacaklar
- [x] Bahis, oranlar ve ödüller `SlotConfig`'te
- [x] Makine: yuvarlatılmış kasa, şeker baston sütunlar, karlı tabela, yanıp sönen ampuller, kol, gerçek oyuncaklı makaralar, ödül tablosu
- [x] Sesler: kol, dönme, durma (yeni); kazançlar mevcut slot tarzı seslerden
- [x] Bahis düğmeleri
- [x] Testler
- [ ] Kullanıcı Play'de baksın: görünüş, sesler, bahis ve ödüllerin hissi

## Notlar
- `Noel > Setup > Build Slot Machine` prefab'ı ve mesh'leri baştan kurar, `SlotConfig`'i korur; ardından `Connect Scene`.
- Kasa `ModelBuilder` ile kuruldu (yuvarlak kenarlı kutu, tornalanmış parça, bant). 020'de öğütücü için de kullanılabilir.
- Kullanıcının kitaplığında "Casino FREE - Low Poly Asset Pack" (ithappy) var; içinde hazır slot makineleri bulunuyor. Bizimkinin görünüşü beğenilmezse bakılabilir.
- Steam'in içerik anketinde simüle kumar sorulursa belirtilecek; yaş sınırına etkisi yayından önce kontrol edilecek.
