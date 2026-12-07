# 027 — Oyuncak rafı

**Durum:** Bitti (Play onayı bekliyor, 2026-12-05)

## İstek
Her oyuncağın ilki rafa çıksın ve küçük kalıcı bir ödül versin.

## Yapılanlar
- [x] Arka duvarda 35 yerli raf; bulunmayanlar koyu gölge olarak durur.
- [x] Her yeni oyuncak, bütün oyuncakların değerini %1 artırır. Altın hâli de bulunursa %2 daha.
- [x] Rafa bir kopya uçar; oyuncağın kendisi her zamanki gibi çantaya gider.
- [x] Katlar arasında ve kayıtta korunur.
- [ ] Kullanıcı Play'de baksın.

## Notlar
- Sayılar ve metinler `Scripts/Editor/ExtrasData.cs` içinde. Değiştirince `Noel > Setup > Build Extras`, sonra `Connect Scene`.
