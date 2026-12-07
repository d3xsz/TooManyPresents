# 028 — Kat olayları

**Durum:** Bitti (Play onayı bekliyor, 2026-12-05)

## İstek
Birkaç dakikada bir, o kata özgü kısa bir olay.

## Yapılanlar
- [x] İlki 2 dakika sonra, sonra 2,5–4 dakikada bir; 40 saniye sürer.
- [x] Çatı katı: rüzgârda uçan hediyeler. Atölye: kaçışan kurmalı oyuncaklar. Buz mahzeni: kırılan buz blokları. Kazan dairesi: kazan coşar, öğütücü iki kat hızlı ve iki kat verimli. Zemin kat: yere düşen yıldızlar.
- [x] Yakalananlar öğütücüye uçar; hepsi yakalanırsa anahtar verir.
- [ ] Kullanıcı Play'de baksın.

## Notlar
- Yeni olay = yeni `FloorEventDefinition` SO'su ve bir hedef prefab'ı.
- Beş özellik bittikten sonra fiyatlar yeniden ayarlandı (`tools/balance/simulate.py`): ölçülen oyuncu için yaklaşık 2 saat 28 dakika, en uzun bekleme 3–5 dakika. Hiç duraksamayan oyuncu 1 saat 45 dakikada bitirir ve sonlarda 15 dakika kadar alacak geliştirme bulamaz. Bunlar hesap, gerçek oyunla ölçülmedi.
- Sayılar ve metinler `Scripts/Editor/ExtrasData.cs` içinde. Değiştirince `Noel > Setup > Build Extras`, sonra `Connect Scene`.
- 030: anahtar ödülü kaldırıldı (değer 0); anahtar yalnızca hediyelerden çıkar.
