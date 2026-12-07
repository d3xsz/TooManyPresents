# 015 — Gerçek ses ve müzik

**Durum:** Kısmen (kullanıcı dinleyip onaylayacak)

## Amaç
Yer tutucu sentez seslerin yerine gerçek sesler ve Noel müziği. Kullanıcı istedi.

## Yapılacaklar
- [x] Ses ve müzik paketi önerileri; kullanıcı seçer ve indirir.
- [x] Kâğıt, kurdele, bant, karton, makine, baca, elf ve arayüz sesleri.
- [x] Müzik (katmanlar için bkz. 009 notları).

## Bitti sayılması için
- Yer tutucu ses kalmadı ve kullanıcı Play'de beğendi.

## Notlar
- Kullanıcı ücretsiz sesleri seçti. Kaynaklar ve lisanslar: `tools/audio/CREDITS.md`, hepsi CC0.
- `tools/audio/build_sounds.py` kayıtları ve ürettiği çanları karıştırır; dosyalar eski adlarıyla `Audio/Sounds/` içine konur, bağlantılar bozulmaz.
- Bütün çanlar Do majör, müzikle aynı. Kombo müziği bunun için yarım ton indirildi.
- Sesler kulakla değil, ölçerek ayarlandı (eski seslerin düzeyi).
- Rüzgâr ve ateş hâlâ sentez. Sakin müzik 44 saniyelik tek döngü; uzun oyunda sıkabilir.

## Ses yönü (kullanıcı kararı, 2026-12-04)
Sesler slot oyunu tarzında olacak: ödül hissi güçlü, oyuncuyu devam ettiren sesler.

## Paket önerisi (Aralık 2026, fiyatlar vergisiz)
- Slot: [Casino sound pack v1](https://assetstore.unity.com/packages/audio/sound-fx/casino-sound-pack-v1-145561) 10 $ veya [Arcade Slot Machine SFX](https://assetstore.unity.com/packages/audio/sound-fx/arcade-slot-machine-sfx-299564) 15 $
- Kâğıt, karton, kilit, para, metal: [Interactive Environment SFX Pack 1](https://assetstore.unity.com/packages/audio/sound-fx/foley/interactive-environment-sfx-pack-1-100296) 4,99 $
- Kâğıt yırtma ve makas: [PAPER & SCISSOR Foley](https://assetstore.unity.com/packages/audio/sound-fx/foley/paper-scissor-foley-306130) 4,99 $
- Müzik: [Christmas Music - 111521](https://assetstore.unity.com/packages/audio/music/christmas-music-111521-207469) 5 $

### Geri bildirimden sonra
- Kazanç sesleri beğenildi.
- Öğütücüye düşen her oyuncağın sesi var (`Fill`); makine doldukça nota nota yükselir (`GrinderView._fillScale`).
- Kutudaki tıkırtı sadece en az 8 vuruşluk kutuların son 3 vuruşunda ve daha kısık (`WinSounds`). Öğütücünün makara tıkırtısı yarı sıklıkta ve yumuşak.
