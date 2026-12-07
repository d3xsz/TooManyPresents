# 036 — İngilizce dil desteği

**Durum:** Bitti (Play onayı bekliyor, 2026-12-07)

## İstek
Kullanıcı: oyuna İngilizce dil desteği.

## Yapılanlar
- [x] `TextTable` her metin için Türkçe ve İngilizce tutar; `Get` seçili dili verir, çevirisi olmayan metinde Türkçeye düşer.
- [x] Dil `Localization.Current` (Core). Ayarlarda saklanır (`settings.language`); ilk açılışta sistem dili Türkçeyse Türkçe, değilse İngilizce.
- [x] Ayarlar paneline "Dil" satırı: düğme o anki dili kendi adıyla gösterir (Türkçe / English), tıklayınca öbürüne geçer. Geçişte sahne yeniden yüklenir (oyun kaydedilir), bütün yazılar yeni dilde gelir.
- [x] Kurulumda bir kez yazılan etiketler (menü düğmeleri, ayar satırları, defterin Geri/İleri, "Tamam!", "Rafa koy!") `LocalizedText` ile her açılışta seçili dilde yazılır.
- [x] Sayılar İngilizcede 1,234 / 12.3K / 3.4M / 5.6B biçiminde; Türkçede eskisi gibi 1.234 / 12,3 bin.
- [x] 363 metnin İngilizcesi `Data/Text/English.json`'da; `Noel > Setup > Import English Texts` tabloya yazar. Yeni metin eklenince bu dosyaya da eklenir, menü yeniden çalıştırılır.
- [x] Testler: her metnin İngilizcesi var ve aynı sayıda boşluk ({0}) taşıyor; yazı tipinde bütün harfler var; İngilizce seçilince metin ve sayı İngilizce. Testler her zaman Türkçe koşar.
- [ ] Kullanıcı Play'de baksın.

## Notlar
- Dil değişince sahne yeniden yüklendiği için eldeki açılmamış kutu yığına döner (kayıttan yükleme gibi).
- Unity bir kez `EnglishTexts.cs` adlı yeni dosyayı derlemeye almadı; dosya `EnglishTextImport.cs` adıyla yeniden oluşturulunca derlendi.
