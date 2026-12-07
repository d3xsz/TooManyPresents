# 024 — Anahtar Sandığı

**Durum:** Bitti (Play onayı bekliyor, 2026-12-05)

> 030 ile kaldırıldı: sandık, kartları ve anahtar ödülleri artık yok.

## İstek
Biriken anahtarlar bir işe yarasın: birkaç anahtarla açılan bir sandık üç kart göstersin, oyuncu birini seçsin.

## Yapılanlar
- [x] Sandık sağ duvarda. Fiyatı katlara göre 2, 4, 7, 10 ve 12 anahtar.
- [x] Üç farklı kart çıkar; seçilmeden çıkılırsa kartlar kayıtta kalır.
- [x] 9 kart: altın dokunuş, elf çılgınlığı, patlama, fırtına, çift öğütücü, dev güç, kombo, yıldız tozu, dolu kese.
- [x] Süren kartlar ekranda kalan süre veya hediye sayısıyla görünür, kayda geçer.
- [x] Anahtar artık her katta çıkar; sayaç ilk anahtara kadar gizlidir.
- [ ] Kullanıcı Play'de baksın.

## Notlar
- Geçici etkiler `GameStats`'ta yükseltmelerden ayrı bir katmandadır, çünkü her satın alma yükseltmeleri baştan hesaplar.
- Elf kartı elf yokken çıkmaz.
- Sayılar ve metinler `Scripts/Editor/ExtrasData.cs` içinde. Değiştirince `Noel > Setup > Build Extras`, sonra `Connect Scene`.
