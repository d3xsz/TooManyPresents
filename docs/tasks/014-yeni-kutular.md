# 014 — Yeni kutu türleri

**Durum:** Kısmen (3 Aralık 2026; kod, sahne ve testler hazır, Play onayı bekliyor)

## Amaç
Her kat farklı oynansın. Kullanıcı bu öneriyi onayladı.

## Yapılacaklar
- [x] **Matruşka** (2. kattan itibaren): üç kutu iç içe, en içte değerli oyuncak.
- [x] **Kilitli kutu** (3. kattan itibaren): anahtar ister; anahtar başka hediyelerden çıkar.
- [x] **Kaçan kutu** (4. kattan itibaren): bakınca zıplar, yorulunca yakalanır.
- [ ] Kullanıcı Play'de üç kutuyu beğenir.

## Bitti sayılması için
- Üç kutu da kendi katında çıkıyor ve kullanıcı Play'de beğendi.

## Notlar
- **Kurallar** `docs/gdd.md` §5'te. Yeni kural alanları `GiftBoxType`'ta: `InnerBoxes`, `NeedsKey`, `Hops`.
- **Bakmak için:** `Noel > Save > Show Special Gifts` 4. katta üstü bu kutularla dolu 4.500 hediyelik bir yığın kurar ve 3 anahtar verir; `Restore Backup` geri alır.
- **Takılma yok:** kaçan kutu yorulur; yalnızca kilitli kutu kaldıysa kilit anahtarsız açılır; elfler oyuncuya ait kutuların altındakini alır (4 kutu derine kadar).
- **Kayıt:** sürüm 3 kaldı, `keys` ve `giftsUntilKey` eklendi. Başlanmış bir kat eski yığınıyla sürer; yeni kutular bir sonraki katta çıkar.
- **Denge:** yeni kutular bir hediyenin ortalama değerini hesapla 2. katta yaklaşık %13, 3. katta %25, 4. ve 5. katta %31 artırır. Tempo simülasyonu yeniden koşulmadı.
- **Kurulum:** `Build Floors` ve `Build Chimney`'den sonra `Noel > Setup > Build Special Gifts`, sonra `Connect Scene`.
- **Görünüş** gözle kontrol edilmedi; sesler yer tutucu.
