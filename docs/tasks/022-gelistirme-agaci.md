# 022 — Geliştirme ağacını sadeleştirme

**Durum:** Bitti (Play onayı bekliyor, 2026-12-04)

## İstek
Geliştirmeler çok uzun sürüyor ve ne yaptıkları anlaşılmıyor. Kullanıcı kararı: 61 kutu 27'ye insin, her etki tek kutu olsun, üst seviyeler yeni katlarda açılsın, oyun süresi aynı kalsın (2–2,5 saat).

## Yapılanlar
- [x] 61 yükseltme → 27, 361 seviye → 171. Son seviyedeki güç eskisiyle yaklaşık aynı, adımlar daha büyük.
- [x] Fiyat ve kat artık seviye seviye yazılı (`UpgradeDefinition` içindeki `_levels`); eski `taban × artış^seviye` formülü kalktı.
- [x] Fiyatlar simülasyonla yeniden ayarlandı: 128–136 dakika.
- [x] Ağaç küçüldü, kutular birbirine yaklaştı. Şans makinesi artık Kızgın Motor'dan sonra geliyor.
- [x] Eski yükseltme dosyaları ve metinleri silindi.
- [ ] Kullanıcı Play'de baksın.

## Notlar
- Kayıt sürümü değişmedi ama eski kayıtların seviyeleri yeni ağaçta başka güce denk gelir. Karar: yeni oyun. Eski kayıtlar silinmedi, kayıt klasöründe `save_eski_oyun_4kat.json` ve `save_eski_oyun_5kat.json` adıyla duruyor.
- Anahtarlar birikiyor: kullanıcının kaydında 174 anahtar var. 40–80 hediyede bir anahtar çıkıyor, kilitli hediye ise yüzde 1 ve çoğunu patlama açıyor. Ayrı karar.
