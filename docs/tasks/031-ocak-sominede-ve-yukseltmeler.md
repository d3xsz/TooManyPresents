# 031 — Ocak şömineye taşındı, öğütücü barı, çöp ve ocak yükseltmeleri

**Durum:** Bitti (Play onayı bekliyor, 2026-12-05)

## İstek
Sobanın görüntüsü ve efekti kötü: ya güzelleşsin ya da öğütücünün yanındaki şömine geliştirilsin. Öğütücünün altındaki bar dolarken kırmızıdan yeşile yanmıyor. Ocak ve çöp toplama ağaca yükseltme olarak eklensin.

## Yapılanlar
- [x] Arka duvardaki tuğla soba kalktı; ocak artık sol duvardaki şöminede, öğütücünün yanında. Şöminenin kendi ateşi kaldırıldı, yerine ocağın ateşi geldi.
- [x] Yeni ateş: parlayan kor yatağı, iki katman yumuşak alev (dış turuncu, iç sarı-beyaz), dalgalanan kıvılcımlar, bacaya giden hafif duman. Isıyla alev boyu, hızı, sayısı, korun parlaklığı ve ışık büyür; her düşen kâğıt topu alevi zıplatır.
- [x] Öğütücü barı: lambaların ışıma anahtarı Unity'nin içe aktarmasında kayboluyordu, lambalar hiç yanmıyordu. Lambalar ışıksız (unlit) malzemeye geçti; renk doğrudan ışık. Renk kırmızıdan sarıya, yeşile kesintisiz geçer.
- [x] Ağaca dört yükseltme: Büyük Çuval (Çabuk Eller'den), Kâğıt Mıknatısı ve Uzun Yanan Ocak (Büyük Çuval'dan), Körük (Uzun Yanan Ocak'tan).
- [x] Metinlerde "soba" yerine "ocak".
- [x] Simülasyon: ölçülen oyuncu için yaklaşık 155 dakika, en uzun bekleme 5 dakika civarı.
- [ ] Kullanıcı Play'de baksın.

## Notlar
- Yeni istatistikler: `SackCapacity`, `TrashSweep`, `StoveSeconds`, `StovePower`. Körük, ocağın etkisindeki "ölçekli" değişiklikleri büyütür (`BoostChange.IsScaled`, `BoostDefinition._power`): 1 + 0,5 × güç.
- Kurulum: `Noel > Setup > Reset Upgrades`, `Noel > Setup > Fix Grinder Bar Glow`, `Noel > Setup > Build Extras`, sonra `Connect Scene`.
