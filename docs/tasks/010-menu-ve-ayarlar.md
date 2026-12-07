# 010 — Ana menü ve ayarlar

**Durum:** Büyük kısmı bitti (Play onayı bekliyor, 2026-12-07); Windows build ayarları ve son tur kaldı

## Amaç
Oyunu editör dışında da baştan sona oynanır hâle getir.

## Yapılacaklar
- [x] Ana menü: Devam et / Yeni oyun / Ayarlar / Çıkış. Kullanıcının ürettiği çatı katı arka planı (`Art/Menu/Background.png`), sağ üstte logo (`Logo.png`), ahşap tabela düğmeler (`ButtonPlank.png`, yazı oyunun dilinde), sakin müzik, karanlıktan açılış. Editörde Factory'de Play'e basılsa da oyun ana menüden başlar (`GameExit`); Çıkış editörde Play'i durdurur. Menü canlı: arka plan yavaşça yakınlaşır, logo zıplayarak iner ve nefes alır, tabelalar sırayla kayarak gelir, fareyle büyüyüp sallanır ve ses çıkarır (`MenuIntro`, `MenuButtonFeel`), üstte kar yağar (`MenuSnow`). Devam Et sadece kayıt varsa görünür; kayıt varken Yeni Oyun önce sorar, eski kayıt `save.json.finished` olarak kenara alınır.
- [x] Esc menüsü: oyun durur (timeScale 0); Devam Et, Ayarlar, Baştan Başla (sorar), Ana Menü (kaydedip döner), Oyundan Çık.
- [x] Ayarlar: ana ses, müzik, efekt, fare hassasiyeti, tam ekran. PlayerPrefs'te, kayıttan ayrı; mixer'de `MasterVolume`, `MusicVolume`, `SfxVolume` açıldı.
- [ ] Windows build ayarları, ikon, oyun adı (çalışma adı). Ad kayıt klasörünün yolunu belirler.
- [ ] Son tur: bütün testler, baştan sona oynanış kontrol listesi.

## Bitti sayılması için
- Build baştan sona oynanıyor.

## Notlar
_(görev bitince doldurulur: ne yapıldı, ne kaldı, hangi tasarım kararı gerekti)_
- Kurulum: `Noel > Setup > Build Menus` (menü prefab'ları, MainMenu sahnesi, Esc menüsü, build sırası: MainMenu, Factory; Boot çıkarıldı). Editörde Factory'de Play'e basınca menüsüz doğrudan oyun başlar.
- Kontroller bölümü henüz yok.
- Ayarlarda **Kontroller** bölümü olacak (sadece klavye ve fare): oyun içinde tuş yazılmıyor, Tab da dahil (kullanıcı, 023).
