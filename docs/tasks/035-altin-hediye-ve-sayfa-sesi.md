# 035 — Altın Hediye'nin açılışı, defterin sayfa sesi

**Durum:** Bitti (Play onayı bekliyor, 2026-12-07)

## İstek
Kullanıcı: oyun sonundaki altın kutu güzelleşsin, hediye kutularındaki gibi içi belli olsun ve açılış daha etkili olsun; defterde sayfa çevirme sesi olsun.

## Yapılanlar
- [x] Altın Hediye normal hediye kutusunun parçalarından kurulur: altın yıldız desenli kâğıt (10 parça), altındaki karton, dört kapak, kırmızı kurdele.
- [x] 7 adım: ilk adımda kurdele kesilip uçar; sonraki adımlarda kâğıt parça parça yırtılıp savrulur, karton görünür; son adımlardan önce kapaklar aralanır, içeriden ışık sızar; son adımda kapaklar fırlar, 6 kutu boyu ışık sütunu yükselir, içeriden altın ışık parlar, anahtar ışığın içinde dönerek yükselir.
- [x] Sesler: kurdele kesme, kâğıt yırtılma, her adımda yükselen zil; açılışta gümbürtü, fanfar ve altın açılış sesi. 450 kıvılcım, daha güçlü kamera sarsıntısı.
- [x] Defter: sayfa çevirince gerçek sayfa sesi (`tools/audio/page_flip.py`, PageFlip_1–3).
- [ ] Kullanıcı Play'de baksın.

## Notlar
- Kurulum: `Noel > Setup > Rebuild Golden Gift`, ardından `Connect Scene`.
