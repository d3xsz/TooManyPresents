# 002 — Birinci şahıs kontrol ve fabrika odası taslağı

**Durum:** Bitti (2 Aralık 2026, Play'de onaylandı)

## Amaç
Noel Baba'nın dolaşabileceği basit bir oda (blockout) ve birinci şahıs kontrol.

## Yapılacaklar
- [x] `PlayerController`: CharacterController, yürüme, bakış, fare hassasiyeti ayarı (SO), gamepad desteği. Zıplama yok.
- [x] `Factory` sahnesinde gri kutularla blockout: yaklaşık 20×30 m Paketleme hattı salonu, bir uçta kapalı büyük kapı, ortada yığın için alan.
- [x] İmleç kilidi ve `Pause` ile serbest bırakma.
- [x] Basit sıcak ışık kurulumu (URP), görsel cila yok.

## Bitti sayılması için
- Oda içinde rahat dolaşılıyor (kullanıcı Play'de test eder).
- Ekran görüntüsü alınmadı; raporda Play kontrol listesi var.

## Notlar
- Yürüme ve bakış değerleri `Assets/_Project/Data/PlayerConfig.asset` içinde.
- `PlayerInputGate`, `Player` action map'inin ve imleç kilidinin tek sahibi. Duraklatınca `Pause` dışındaki bütün `Player` action'ları kapanır; `Open` ve `ToggleShop` dinleyen sistemlerin ayrıca kontrol yapması gerekmez.
- Duraklatma zamanı durdurmaz (`timeScale` değişmez) ve henüz menü açmaz.
- Salonun iç ölçüsü 20×30×10 m; kapı +Z ucunda, oyuncu -Z ucunda başlar, ortada 10×12 m yığın alanı işaretli (collider'sız).
- `Noel > Setup > Build Factory Blockout` oyuncu, oda ve ışık prefab'larını kurup sahneye koyar. Var olanı değiştirmez; yeniden üretmek için ilgili prefab silinir.
- Build hâlâ boş `Boot` sahnesiyle başlar; bu görevde `Factory` sahnesinden Play'e basılır.
