# 020 — Öğütücü ve aletlerin görünüşü

**Durum:** Bitti (Play onayı bekliyor, 2026-12-04)

## İstek (kullanıcı, Aralık 2026)
Öğütücü çok basit görünüyor, güzelleşmeli. Makas ve diğer aletler de çok basit; onlar için hazır modellere bakılacak.

## Bulunan modeller (2026-12-04)
Eldeki 61 pakette makas, değnek, mektup açacağı veya öğütücü yok (indirilmiş olanların içi arandı, diğerlerinin adına bakıldı).

| Parça | Seçenek | Fiyat | Not |
| --- | --- | --- | --- |
| Makas | [Scissors, MilkAndBanana](https://poly.pizza/m/bPoDmWdmdj) | Ücretsiz, kamu malı | Kaynak göstermek gerekmiyor |
| Makas | [3D Low Poly Crafting Tools](https://assetstore.unity.com/packages/3d/props/3d-low-poly-crafting-tools-272898) | 6,99 $ | 6 makas, 3 maket bıçağı; yaklaşık 146 poligon, yakından sade kalır |
| Makas | [Fabric Scissors, Ivney](https://www.fab.com/listings/70d679fb-2044-4aaa-bd63-5b28edcef22e) | 305 TL | Terzi makası |
| Değnek | [magic star wand, Jaxon Minard](https://poly.pizza/m/29cV4Y2tzk-) | Ücretsiz | Yapımcının adı oyunda yazılmalı (CC-BY) |
| Öğütücü | [LowPoly Factory Machine Pack](https://assetstore.unity.com/packages/3d/props/industrial/lowpoly-factory-machine-pack-242586) | 9,99 $ (arama sonucundaki fiyat) | 7 hareketli makine; modern fabrika tarzı, Noel'e uymuyor |

**Karar (kullanıcı, 2026-12-04):** Hazır model alınmadı, kendimiz kurduk. Öğütücüyü ve aletleri şans makinesinin tarzında (`ModelBuilder`: yuvarlak kenar, pirinç, şeker baston) kendimiz kurmak. Parçalar `GrinderView` ve ellerle aynı yerde kalır, stil tek olur.

## Yapılacaklar
- [x] Öğütücü, makas, altın makas, sihirli değnek ve eldiven için hazır model önerileri (ücretsiz ve ücretli); kullanıcı seçer. Önce eldeki paketlere bakılır.
- [x] Öğütücünün yeni gövdesi: silindirler, gösterge, lamba, buhar ve ağız aynı yerde çalışmalı (`GrinderView`).
- [x] Yeni aletler: ucu kutunun ön yüzüne değmeli, `HandTests` geçmeli.
- [ ] Kullanıcı Play'de baksın: öğütücü, mektup açacağı, makas, altın makas, değnek

## Notlar
- Öğütücü: yuvarlatılmış kırmızı kasa, şeker baston silindirler ve çelik dişler, önde iki dönen dişli, yanlarda pirinç borular, karlı huni kenarı, ampullü tabela, baca, lamba. Sahnedeki yeri, çarpışma kutusu ve oyuncakların düştüğü ağız değişmedi.
- Aletler: şeker baston saplı mektup açacağı, kırmızı halkalı çelik makas, kırmızı-beyaz halkalı altın makas, altın sarmallı ve parlayan yıldızlı değnek. Boyları ve uçlarının yeri eskisiyle aynı.
- Eldiven değişmedi; sadece elin rengi ve malzemesi.
- Kurulum: `Noel > Setup > Build Grinder` ve `Rebuild Arms and Tools` prefab'ı ve mesh'leri baştan kurar; ardından `Connect Scene`.
- Ortak parçalar (tabela, kar kenarı, şeker baston sütun, dişli, boru) `MachineParts`'ta, aletler `ToolModels`'ta.
