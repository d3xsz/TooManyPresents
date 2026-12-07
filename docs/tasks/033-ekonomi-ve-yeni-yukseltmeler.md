# 033 — Ekonomi: anlaşılır sayılar, yeni yükseltmeler, bacanın kuralı

**Durum:** Bitti (Play onayı bekliyor, 2026-12-07)

## İstek
032'nin 1. ve 9. maddeleri. Kullanıcının cevapları: oyuncu hep bir sonraki katı bekliyor; ağaç daha çeşitli olsun; sayılar anlamsızca büyüyor, daha anlaşılır olsun. Yeni yükseltmeler: Şanslı Paket, Çift El, Dev Makas, Otomatik Öğütme, Noel'e uygun görünümlü bir konveyör bant ve ayrı bir çöpçü elf. Baca, odadaki bütün hediyeler açılmadan açılmasın.

## Yapılanlar
- [x] Sayılar Türkçe kelimelerle: 9.999'a kadar tam sayı (nokta ile gruplu), sonra "12,3 bin", "3,4 milyon", "5,6 milyar", "1,2 trilyon".
- [x] Ekonomi sıkıştırıldı: kat çarpanları 1 / 2 / 4,4 / 9,8 / 23 (eskiden 2500'e kadar), para çarpanı veren yükseltmelerin değerleri (oyuncak değeri, öğütücü gücü, elf değeri, altın değeri, Sıkı Pres, fırtına gücü, kombo gücü) aynı oranda küçüldü. En pahalı seviye yaklaşık 4 trilyon (eskiden 10²⁴).
- [x] Fiyatlar simülasyonla yeniden dağıtıldı: ölçülen oyuncu için yaklaşık 145 dakika, en uzun bekleme 5–7 dakika; her katta alacak bir şey kalır. Üst seviyelerin çoğu bir kat önce satışa çıkar (son katta yeni kilit yok).
- [x] Baca ancak odadaki bütün hediyeler açılınca açılır; Dev Hediye son hediyeyle birlikte düşer.
- [x] Yeni yükseltmeler (37 yükseltme, 203 seviye):
  - **Şanslı Paket** (Çanta): elde açılan hediyeden bazen ikinci oyuncak çıkar, doğrudan öğütücüye uçar.
  - **Çift El** (Eller): elde bir hediye açılınca bazen yığındaki en yakın hediye de açılır.
  - **Dev Makas** (Eller): Dev Hediye'ye vuruşlar kat kat güçlü.
  - **Otomatik Öğütme** (Makine): öğütücünün yanına gelince çanta kendiliğinden boşalır.
  - **Konveyör Bant** (Makine): sol duvarda, şömine ile öğütücü arasında; kırmızı kurdeleli bir hediye kutusundan çıkan yeşil bant, şeker çubuğu korkuluklar, renkli ampuller, pirinç merdaneler. Çanta dolunca bant çantayı oyuncu nerede olursa olsun tek yükte öğütücüye taşır (saniyede 20 / 50 / 120 / 300 oyuncak).
  - **Çöpçü Elf** (Elfler): kırmızı önlüklü, sırtında çuvalı olan bir elf yerdeki kâğıtları toplar, on kâğıt olunca şömineye atar; şömine kendiliğinden harlı kalır.
- [ ] Kullanıcı Play'de baksın.

## Notlar
- Otomatik Öğütme: öğütücü zaten kendiliğinden çalışıyordu, bu yüzden yükseltme "çantayı kendiliğinden boşaltma" olarak yorumlandı.
- Bant küçük yükler göndermesin diye çanta dolunca çalışır: gelirin büyük kısmı büyük yüklerin ek Neşesinden (Sıkı Pres) gelir; damla damla besleyen bir bant oyuncuyu yavaşlatıyordu.
- Yeni istatistikler: `LuckyChance`, `TwinChance`, `GiantPower`, `AutoFeed`, `ConveyorRate`, `SweeperSpeed`. Yeni olay: `BonusToyFound`.
- Simülasyon (`tools/balance/simulate.py`) yeni yükseltmeleri, bandı ve çöpçü elfi modelliyor; baca kuralı için katın bütün hediyeleri açılıyor.
- Kurulum: `Noel > Setup > Reset Upgrades`, `Noel > Setup > Build Extras`, sonra `Connect Scene`.
- Oyunun kaydı eski ekonomiden kalan Neşe ile devam eder; yeni bir oyunla bakmak en doğrusu.
