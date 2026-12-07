# Unity ve Unity-MCP çalışma kuralları

## Unity-MCP ile çalışma

Bu proje [IvanMurzak/Unity-MCP](https://github.com/IvanMurzak/Unity-MCP) ile kurulur (bkz. `docs/kurulum-unity-mcp.md`).

- Başlıca araçlar: `rql-query` / `rql-mutate` (sahne, nesne, asset ve ayarları okuma/değiştirme), `rql-schema` (sorgu şeması), `csharp-exec` (editörde C# çalıştırma), `tests-run` (EditMode/PlayMode testleri), `package-*` ve `assetstore-*`. Gizli araçlar için önce `unity-tool-list`.
- **`screenshot-*` araçlarını kullanma.** Görsel doğrulamayı kullanıcı Play modunda yapar. Görsel bir işten sonra raporda "Play'de şuna bak" listesi ver.
- Script yaz → derlemenin bitmesini bekle → Console'u oku → hata/uyarı varsa düzelt. Hatasız derlenmeden bitmiş sayma.
- Büyük sahne değişikliği yerine prefab ve SO üret; sahnede sadece yerleştirme ve referans bağlama yap.
- `csharp-exec` kalıcı değişiklik için değil, sorgulama ve tek seferlik kurulum içindir. Kalıcı kurulum adımları bir `Editor` menü komutu olarak yazılır ki tekrar çalıştırılabilsin.
- Özel MCP tool'u gerekirse `[AiToolType]` sınıf + `[AiTool("ad")]` metot olarak `Assets/_Project/Scripts/Editor/` altına yaz.

## Sahne ve asset düzeni

- Ana sahneler: `Scenes/Boot.unity`, `Scenes/MainMenu.unity`, `Scenes/Factory.unity`.
- Her sistem kendi prefab'ında; sahne sadece onları bir araya getirir.
- Malzemeler URP Lit / Simple Lit; özel shader gerekirse Shader Graph.
- Asset Store paketleri `Assets/ThirdParty/` altına; içleri düzenlenmez, gerekirse kopyalanır.

## Girdi

- `Assets/_Project/Input/NoelInput.inputactions`, `Player` ve `UI` action map'leri.
- `Player`: `Move`, `Look`, `Open` (sol tık / gamepad güney), `ToggleShop` (Tab / gamepad batı), `Pause` (Esc / Start).
- Kod action'ları adıyla dinler; tuş ataması sadece asset'te.

## Performans bütçesi (Steam Deck hedefli)

- 60 FPS. Yığındaki kutular (son katta 10.000) nesne değil veridir; sadece görünen kabuk (en fazla yaklaşık 5.500 kutu) `Graphics.RenderMeshInstanced` ile çizilir.
- Kâğıt ve kurdele malzemelerinde GPU instancing açık olmalı; renk farkı malzemeden gelir (`GiftBoxType` içindeki `Looks`), boy farkı mesh'ten (`GiftShape`). Fiyonk sadece üstü açık kutularda çizilir.
- Parçacık sistemleri havuzdan; aynı anda en fazla 20 aktif.
- Sıcak yollarda (`Update`, olay işleyicileri) allocation yok; LINQ yok.

## Doğrulama: kısa yol yok

- Test ve ölçümde geliştirici kısa yolu (hile menüsü, değer zorlama) kullanılmaz; gerçek akış kullanılır.
- Her görevin sonunda `tests-run` ile tam EditMode + PlayMode seti koşar, sonucu rapora girer.
- Saf mantık (ödül hesabı, maliyet eğrisi, kombo, kayıt) EditMode testleriyle; sahne akışı PlayMode testleriyle korunur.

## Kod biçimi

- Namespace `Noel.Core`, `Noel.Gameplay`, `Noel.Presentation`, `Noel.Editor`, `Noel.Prototype`; her biri kendi assembly definition'ında.
- `[SerializeField] private` alanlar, `sealed` sınıflar varsayılan.
- Public API'ler İngilizce isimli; yorumlar kısa ve İngilizce.
