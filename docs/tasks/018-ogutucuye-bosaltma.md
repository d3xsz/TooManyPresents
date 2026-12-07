# 018 — Öğütücüye boşaltma yarıda kesilsin (hata)

**Durum:** Bitti (Play onayı bekliyor)

## Hata
Oyuncu çantayı öğütücüye boşaltmaya başlayıp uzaklaşınca oyuncaklar atılmaya devam ediyor; bu sırada kutu açabiliyor.

## Neden
`ToyGrinder.Feed()` bir kez başlayınca çanta boşalana veya makine dolana kadar sürüyor. Oyuncunun uzaklığına bakmıyor.

## Yapılacak
- Oyuncu makineden uzaklaşınca boşaltma dursun; atılmayan oyuncaklar çantada kalsın. Geri gelip tekrar tıklayınca kaldığı yerden sürsün.
- Boşaltma sürerken kutu alınamasın ve açılamasın.
- Uzaklık `GrinderConfig`'te dursun.
- Test: uzaklaşınca durur, oyuncak kaybolmaz veya iki kez sayılmaz.

## Varsayım (başlarken sor)
Makinenin içine girmiş oyuncakların öğütülmesi oyuncu uzaktayken de sürer; kesilen sadece boşaltma. Öğütme de dursaydı oyuncu her yükte makinenin başında beklerdi.

## Notlar
- Oyuncu tıkladığı yerden makineden 1,5 m daha uzaklaşınca boşaltma durur (`GrinderConfig._leaveDistance`).
- Boşaltırken `GiftInteractor` hiçbir şeye bakmaz; basılan `Open` boşa gider.
- Makineye giren oyuncakların öğütülmesi sürer, varsayımdaki gibi.
- Testler: `ToyLoopTests.WalkingAway_…`, `ToyLoopTests.EmptyingTheBag_…`.
