# 021 — Arayüz görünüşü ve fontlar

**Durum:** Bitti (Play onayı bekliyor)

## İstek
Menüden önce arayüzün görünüşüne ve fontlara karar vermek; oyuna uygun bir font bulup indirmek.

## Karar (kullanıcı, 2026-12-04)
Üç görünüşten **Noel masalı**: koyu yeşil kâğıt, altın çerçeve, köşeleri içe kıvrık eski bilet biçimi. Başlıklar **Lobster**, kalan her şey **Grandstander Bold**. *(Sonra değişti: kullanıcı Lobster'ı beğenmedi, bütün yazılar Grandstander.)*

## Yapılanlar
- [x] Font (`Art/Fonts/`, Grandstander, OFL lisanslı, lisans dosyası yanında). Türkçe harflerin hepsi var.
- [x] Paneller, düğmeler ve çubuklar (`Art/UI/`, koddan üretilir).
- [x] HUD, geliştirme ağacı, baca ve Altın Hediye mesajları, bitiş ekranı, öğütücü ve şans makinesi yazıları.
- [x] Paneli olmayan yazıların koyu kenarı var; kalabalık salonun önünde okunsun.
- [x] Geliştirme ağacında üç durum: alınabilir parlak ve altın çerçeveli, parası yetmeyen koyu, kilitli soluk.
- [x] İkinci tur denendi ve geri alındı: HUD parçaları için çizdiğim resimleri kullanıcı beğenmedi. HUD ilk görünüşe döndü.
- [x] Hazır paketler araştırıldı; kullanıcı vazgeçti: şimdiki görünüş kendi içinde geliştirilecek, başka şey aranmayacak.
- [x] **Üçüncü tur:** çubuklar altın kenarlı, parlak ve yeni boya kayarak doluyor (`UiBar`). Kalan hediyede de çubuk var. Neşe kırmızı, kar fırtınası mavi panelde; panel kenarları ışıklı altın.
- [x] **Tab ekranı:** geliştirmelerde seviye çubuğu, fiyat şeridi ve seçili olanda krem çerçeve; ayrıntı panelinde dal renginde başlık, seviye çubuğu ve alınabilince altına dönen fiyat düğmesi.
- [ ] Kullanıcı Play'de baksın.

## Notlar
- Kurulum: `Noel > Setup > Apply UI Theme` (`UiTheme`). Yeni arayüz `UiSetupUtility` ile kurulunca görünüşü kendiliğinden alır.
- İnce parçalar (çubuk, renkli panel, ağaç) `UiPolish` içinde; `Apply UI Theme` bunu da çalıştırır, tekrar çalıştırılabilir.
- HUD'a yeni resim veya simge çizilmez (kullanıcı beğenmedi).
- Tab ekranının arkası saydam değil: arkadaki HUD yazıları ağacı okunmaz yapıyordu. Kilitli geliştirmeler saydamlıkla değil koyu renkle gösterilir.
- Steam Deck için en küçük yazı büyütüldü (ağaçtaki seviye yazısı 18 → 22). Valve en az 9 piksel istiyor, 12 öneriyor.
- Menü ve ayarlar (010) aynı görünüşü kullanacak.
