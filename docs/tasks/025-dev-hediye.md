# 025 — Dev Hediye

**Durum:** Bitti (Play onayı bekliyor, 2026-12-05)

## İstek
Her katın sonunda kapağın üstüne oda boyunda bir hediye düşsün, kâğıdı parça parça yırtılsın.

## Yapılanlar
- [x] Kapak serbest kalınca ve oyuncu uzaklaşınca 2,4 m'lik hediye yukarıdan düşer, yer sarsılır.
- [x] Tıklayarak veya basılı tutarak yırtılır; 80 kâğıt parçası uçar. En iyi aletle bile en az 24 vuruş sürer.
- [x] Açılınca 60 oyuncak (her biri 5 ortalama oyuncak değerinde) öğütücüye uçar, 3 anahtar verir. Baca kapağı ancak bundan sonra açılır.
- [x] Açıldığı kayda geçer, aynı katta bir daha düşmez.
- [ ] Kullanıcı Play'de baksın.

## Notlar
- `Chimney.prefab` içinde, `GiantGiftSetup` her seferinde baştan yapar.
- Sayılar ve metinler `Scripts/Editor/ExtrasData.cs` içinde. Değiştirince `Noel > Setup > Build Extras`, sonra `Connect Scene`.
- 030: anahtar ödülü kaldırıldı (değer 0); anahtar yalnızca hediyelerden çıkar.
