# 030 — Oyuncak koleksiyonu, tek tek toplanan çöp, açık ocak; Anahtar Sandığı kalktı

**Durum:** Bitti (Play onayı bekliyor, 2026-12-05)

## İstek
Oyuncak rafı koleksiyona dönsün, oyuncakları oyuncu yerleştirsin. Çöp tek tek toplansın; toplamanın ve sobaya atmanın hissi artsın, ateşin büyüdüğü görülsün (açık ocak). Anahtar Sandığı kalksın; anahtar bu kadar çok çıkmasın. Oyun süresini her eklemede kısaltmak gerekmiyor.

## Yapılanlar
- [x] Koleksiyon: yeni oyuncak (ve sonra altın hâli) oyuncunun yanında bekler, raftaki yeri parlar. Yere bakıp tıklayınca oyuncak rafa uçar (`ShelfPlace`).
- [x] Raf 7 sıra (set); dolan sıra kalıcı bir ödül verir, konfeti ve büyük kazanç sesiyle. Sıraların adları raftaki pirinç levhalarda.
- [x] Çöp: elde açılan her hediye bir kâğıt topu düşürür. Her top tek tek toplanır, çuvala uçar; art arda toplananların sesi gamda yükselir.
- [x] Açık ocak (tuğla şömine): çuval boşalınca toplar tek tek ateşe uçar, her biri alevi zıplatır ve ateşi bir adım büyütür; ışık, kıvılcım, duman ve çıtırtı ısıya göre büyür, yavaşça söner.
- [x] Anahtar Sandığı, kartları ve sandığın kartlarından gelen geçici etkiler kaldırıldı (kod, prefab, `ChestConfig`, kart varlıkları, metinler).
- [x] Anahtar yalnızca kilitli kutusu olan katlarda çıkar, 70–110 hediyede bir (önce her katta 40–80). İstekler, kat olayları ve Dev Hediye artık anahtar vermez; istekler hep Neşe verir.
- [x] Simülasyon güncellendi: ölçülen oyuncu için yaklaşık 170 dakika (önce 155), en uzun bekleme 5–6 dakika. Fiyatlara dokunulmadı.
- [ ] Kullanıcı Play'de baksın.

## Notlar
- Setler `ExtrasData.ShelfSets`, sayılar `Data/ShelfConfig.asset`. Kurulum `Noel > Setup > Build Extras`, sonra `Connect Scene`; Build Extras sahnede eski bir `KeyChest` varsa onu ve varlıklarını siler.
- Anahtar sayıları `Data/SpecialGiftsConfig.asset`; ödüllerdeki anahtar alanları duruyor ama 0 (`RequestConfig._keyShare`, `GiantGiftConfig._keys`, olayların `_keysForAll`).
- Eski kayıtlardaki kart etkileri ve sandık teklifi yüklenirken yok sayılır.
