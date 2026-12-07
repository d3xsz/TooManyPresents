# 026 — Elf istekleri

**Durum:** Bitti (Play onayı bekliyor, 2026-12-05)

## İstek
Duvardaki panoda kısa görevler; ödülü Neşe veya anahtar.

## Yapılanlar
- [x] Sol duvardaki panoda üç not. 9 istek türü: belli bir oyuncağı bul, kombo yap, elinle aç, büyük yük öğüt, geliştirme al, patlat, altın oyuncak bul, kilitli kutu aç, kaçan kutuyu yakala.
- [x] İlerleme ekranın kenarında görünür. Biten istek panoya tıklayınca ödenir; yenisi 25 saniye sonra gelir.
- [x] Yapılamayacak istek gelmez (örneğin patlama geliştirmesi yokken patlama isteği).
- [ ] Kullanıcı Play'de baksın.

## Notlar
- Sayılar ve metinler `Scripts/Editor/ExtrasData.cs` içinde. Değiştirince `Noel > Setup > Build Extras`, sonra `Connect Scene`.
- 030: anahtar ödülü kaldırıldı (değer 0); anahtar yalnızca hediyelerden çıkar.
