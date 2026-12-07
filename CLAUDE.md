# CLAUDE.md — NoelGame (oyunun adı: Too Many Presents)

Bu dosya her Claude Code oturumunda otomatik yüklenir. Kısa tut; ayrıntılar `docs/` altında.

## Proje
- Unity 6000.6.9f1, URP, C#, Input System, UGUI. Hedef: PC (Steam). itch.io sürümü ve takvim yok; amaç oyunu en hızlı şekilde yapmak.
- Birinci şahıs, cozy ama sayıların giderek patladığı, sonlu bir incremental oyun. Oyuncu, Noel arifesinde hediye fabrikasında kilitli kalan **Noel Baba**. Çatı katında başlar; her katın hediyeleri bitince altından çıkan **baca kapağından** bir alt kata atlar (5 kat). Kutuları yığından alıp elinde açar, çıkan oyuncakları çantasıyla büyük öğütücüye taşır, öğütücünün verdiği Neşe ile güçlenir. Çıkmak için en alt kattaki yığının dibindeki **Altın Hediye**'yi (içinde kapının anahtarı) bulmalı.
- Tek kişilik geliştirme; kodu ve sahneleri Claude Code + Unity-MCP (IvanMurzak) üretir, kullanıcı Play modunda test eder.
- Aşama: oyunun bütünü oynanabilir; 014–028 Play onayı bekliyor. Menü (010) en sona bırakıldı. Kapsam: `docs/gdd.md` §9.

## Dokümanlar
- Mimari kurallar (her zaman geçerli): @docs/mimari-ilkeler.md
- Unity ve MCP çalışma kuralları (her zaman geçerli): @docs/unity-kurallari.md
- Tasarım: `docs/gdd.md` — tasarım sorusu olduğunda oku.
- Sistem haritası: `docs/sistem-haritasi.md` — hangi sistem ne yapar, nerede durur; her görevde güncellenir.
- Görevler: `docs/tasks/` — oturum genelde "`docs/tasks/NNN-...md`'yi oku ve uygula" ile başlar. Sıra: `docs/tasks/README.md`.
- Rapor biçimi: `docs/rapor-sablonu.md`.
- MCP kurulumu: `docs/kurulum-unity-mcp.md`.

## Kurallar
1. **Veri koddan ayrı.** Denge değerleri (kutu ödülleri, maliyetler, süreler) ScriptableObject'lerde; kodda sihirli sayı yok.
2. **Yeni içerik = yeni veri.** Yeni kutu türü, yükseltme veya bölge mevcut sınıfı değiştirmeden yeni bir SO (gerekirse tek yeni sınıf) ile gelir.
3. **Sistemler event ile konuşur.** Hediye açma ve ekonomi; UI, ses, efekt veya Altın Hediye'yi tanımaz.
4. **Önce his.** Açma ritüelinin hissi (ses, parçacık, kamera, sayı pop-up'ı) hiçbir zaman "sonra yaparız"a bırakılmaz.
5. **Erken soyutlama yok.** Interface sadece `docs/mimari-ilkeler.md`'deki genişleme noktalarında. Optimizasyon Profiler gösterince.
6. **Girdi:** Her eylem klavye/fare + gamepad. Oyun kodu anlamlı komutları dinler (`Open`, `Interact`, `ToggleShop`…), tuşları değil.
7. **IP:** Noel Baba görünümü, elfler ve fabrika özgün tasarım; film/marka karakterlerine benzetme yok.
8. **Kod biçimi:** namespace `Noel.*`, `[SerializeField] private`, assembly definition'lar, `sealed` varsayılan, sıcak yollarda allocation yok, editör kodu `Editor` klasöründe veya `#if UNITY_EDITOR` içinde.
9. **Metinler:** Oyun içi metinler Türkçe ve İngilizce, tek yerde (`Assets/_Project/Data/Text/`) tutulur; yeni metnin İngilizcesi `English.json`'a eklenir. Bu dokümanlar ve kullanıcıyla konuşma Türkçe; kod, API ve dosya adları İngilizce.

## Çalışma biçimi (Claude Code + Unity-MCP)
- Script yazdıktan veya değiştirdikten sonra derlemenin bitmesini bekle, MCP ile Console'daki hata/uyarıları oku ve düzelt. Hatasız derlenmeden işi bitmiş sayma.
- **Ekran görüntüsü veya kamera yakalama alma** (kredi harcar). Görsel ve sahne işlerinden sonra kullanıcıya Play modunda neye bakacağını yaz; o test edip bildirir.
- Sahneleri (`.unity`) mümkün olduğunca az değiştir; içerik prefab ve SO olarak gelsin.
- Yeni bir paket eklemeden önce sor.
- Git: kullanıcı istemedikçe commit veya push yapma.
- Tasarım kararı gerektiren yerde varsayım yapma: `docs/gdd.md`'ye bak, orada yoksa sor.
- Görev bitince görev dosyasının "Durum" ve "Notlar" bölümünü ve `docs/sistem-haritasi.md`'yi güncelle, raporu `docs/rapor-sablonu.md` biçiminde ver.
