# 019 — Ekonomi ve oyuncu gelişimi

**Durum:** Fiyatlar ayarlandı (Play onayı bekliyor, 2026-12-04)

## İstek
Oyuncunun gelişimi açısından ekonominin gözden geçirilmesi.

## Bilinenler
- Simülasyona göre oyun 102–107 dakika, en uzun bekleme 2,5–3 dakika. Gerçek oyunla hiç ölçülmedi.
- 014'teki yeni kutular bir hediyenin ortalama değerini 2. katta yaklaşık %13, 3. katta %25, 4. ve 5. katta %31 artırdı; simülasyon o zamandan beri koşulmadı.
- 357 seviyenin yaklaşık 350'si alınıyor: oyuncu neredeyse her şeyi alıyor, seçim yapmıyor.

## İlk gerçek ölçüm (2026-12-04, kullanıcının kaydı)
- 4. katta, 125 dakikada 29.200 hediyenin 16.701'i açılmış (%57), 196 seviye alınmış.
- Simülasyon aynı noktaya yaklaşık 80 dakikada geliyordu; gerçek oyun yaklaşık 1,5 kat uzun. İlk tahmin 2 saat 45 dakikaydı; yeniden kurulan simülasyonda eski fiyatlarla 3 saat.
- Kayıtta boşta durulan süre de sayılıyor, oyun sırasında denge ve kutular da değişti; kat başına süre tutulmuyor. Yani kaba bir tahmin.

## Yapılacaklar
- [x] Gerçek oyunda süre ölçümü: kullanıcının kaydından (kat başına süre tutulmuyor).
- [x] Simülasyonu bugünkü kutular ve slot makinesiyle yeniden koşmak.
- [x] Hedef süreyi kullanıcıyla kararlaştırmak, fiyat ve ödülleri ona göre ayarlamak.
- [ ] Play'de: her katta hissedilir bir güç artışı olduğunu kontrol etmek.

## Notlar
- **Karar (kullanıcı, 2026-12-04):** oyun 2 saat – 2 saat 30 dakika sürsün.
- Kayıtta 4. katın %75'i bitmişti ama o katın hiçbir yükseltmesi alınamamıştı. Eski simülasyon komboyu hiç bozmayan bir oyuncuyu varsayıyordu; alt katların fiyatları gerçek gelire göre çok yüksekti.
- Yeni simülasyon (`tools/balance/simulate.py`) bugünkü kutuları, kat değerlerini ve gerçek oyuncu hızını kullanıyor; kaydın aynı noktasında 132 dakika ve 205 seviye veriyor (gerçek: yaklaşık 125 dakika, 193 seviye, ikisi de şans makinesi hariç).
- Sadece fiyatlar değişti. Başlangıç fiyatı çarpanı kat 1–5: 0,7 · 0,6 · 0,05 · 0,05 · 0,1; fiyat artışı: 0,9 · 1 · 0,95 · 0,9 · 1,1. Şans makinesinin fiyatı, hediye sayıları ve yükseltmelerin gücü aynı.
- Şans makinesi simülasyonda oyun olarak yok; oynayan oyuncu için gelirin %10'u kayıp sayıldı.
- Oyuncu hâlâ sona kadar neredeyse her şeyi alıyor; seçim, alım sırasında.
