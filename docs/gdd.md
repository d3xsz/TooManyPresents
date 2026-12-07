# GDD — NoelGame (oyunun adı: Too Many Presents)

Kaynak: Claude'da hazırlanan GDD dokümanı (Aralık 2026). Bu dosya, Claude Code'un okuyacağı geliştirme sürümüdür. Tasarım değişirse önce burası güncellenir.

## 1. Özet

Noel arifesinde hediye fabrikasında kilitli kalan Noel Baba olarak, tavana kadar yığılmış teşekkür hediyelerini birinci şahıs bakışla açtığın bir incremental oyun. Oyun çatı katında başlar; bir katın hediyeleri bitince en altlarından baca kapağı çıkar ve Noel Baba bacadan bir alt kata atlar. Kutular ekrana gelir ve elde açılır, içlerinden çıkan oyuncaklar çantaya girer, çanta büyük bir **öğütücüye** boşalır, öğütücü Neşe basar. Neşe ile her şey hızlanır. Hedef: en alt kata inip yığının dibindeki tek **Altın Hediye**'yi bulup içindeki anahtarla dışarı çıkmak.

| Konu | Karar |
| --- | --- |
| Tür | Cozy, birinci şahıs, sonlu incremental |
| Platform | PC (Steam Deck hedefleniyor). itch.io sürümü ve takvim yok: amaç oyunu en hızlı şekilde yapmak |
| Motor | Unity 6000.6.9f1, URP; Claude Code + Unity-MCP ile geliştirilir |
| Ekip | Tek kişi |
| Oyun süresi | Hedef 2 saat – 2 saat 30 dakika; 5 kat, 29.200 hediye (simülasyonda ölçülen oyuncu hızıyla yaklaşık 2 saat 33 dakika) |
| Dil | Oyun içi metinler Türkçe |

## 2. Tasarım sütunları

1. **Her açılış tatmin edici.** Kurdele, kâğıt, koli; her biri ayrı ses, titreşim ve parçacıkla.
2. **Sakin başlar, çılgın biter.** İlk dakikalar yavaş; son bölümde ekran konfeti, çarpanlar ve yüzlerce kutuyla dolu.
3. **Yığın gözle eriyor.** İlerleme önce sayaçta değil, odadaki dağın küçülmesinde görünür.
4. **Ceza yok, sürpriz var.** Kaybetme ve kumar hissi yok; her kutudan bir şey çıkar.
5. **Sonlu ve net hedef.** Altın Hediye bulununca oyun biter; parıltısı ilk dakikadan görünür.

Her özellik bu sütunlardan en az birine hizmet etmeli.

## 3. Hikâye ve dünya

- Noel arifesinde Noel Baba fabrikada son kontrolü yaparken büyülü kapı arkasından kilitlenir.
- Fabrikada yüzyıllardır biriken çocukların teşekkür hediyeleri (kurabiye kutuları, çizimler, el örgüsü atkılar) tavana kadar yığılmıştır. Kapının anahtarı Altın Hediye'nin içindedir.
- Elfler zamanla kapının altından sızıp yardım eder (otomasyonun hikâyedeki karşılığı).
- Yığın zamana göre dizili: üstte bu yılın hediyeleri, derine indikçe eski yıllarınkiler. Hikâye diyalogla değil, açılan hediyelerle (etiketlerdeki isimler, küçük notlar) anlatılır.
- Altın Hediye, Noel Baba'ya bir çocuğun verdiği ilk hediyedir ve yığının en dibindedir.

**Katlar.** Noel Baba en üstte başlar ve bacadan bacaya aşağı iner. Her kat aynı salonun başka kaplaması, ışığı, hediye kâğıtları ve oyuncaklarıyla gelir:

| Kat | Ad | Hediye | Oyuncak değeri | Kâğıt sertliği | Görünüş |
| --- | --- | --- | --- | --- | --- |
| 1 | Çatı Katı | 1.200 | ×1 | ×1 | Ahşap |
| 2 | Oyuncak Atölyesi | 3.000 | ×6 | ×5 | Yeşil tahta, kırmızı lambri |
| 3 | Buz Mahzeni | 6.000 | ×40 | ×20 | Buz mavisi tuğla, soğuk ışık |
| 4 | Kazan Dairesi | 9.000 | ×300 | ×90 | Koyu kızıl tuğla, turuncu ışık |
| 5 | Zemin Kat | 10.000 | ×2.500 | ×400 | Kırmızı duvar kâğıdı; çıkış kapısı ve Altın Hediye |

**Baca.** Kapak salonun tam ortasında, hediyelerin altındadır. Odadaki bütün hediyeler açılınca son hediyeyle birlikte üstüne Dev Hediye düşer; o açılınca kapak açılır. Noel Baba içine zıplar, fenerli tuğla bacadan düşer ve alt katın tavanındaki ağızdan iner. Neşe, çanta, makinedeki oyuncaklar ve yükseltmeler onunla gelir; yukarıda kalan hediyelere dönülmez.

## 4. Çekirdek döngü

1. **Al:** yığından bir kutuya tıkla, kutu ekrana gelir. Yığın hiç dolmaz: katın bütün kutuları baştan oradadır, altı boşalan kutular düşer ve yuvarlanır.
2. **Aç:** elde, vuruş vuruş. Önce kurdele gider, sonra kâğıt parça parça yırtılır ve altından baskılı karton koli çıkar; son vuruşlarda koli bandı kopar, kanatlar kalkar ve koli ışıkla açılır. Kutu oyuncuya eğilir, içi görünür, oyuncak içinden yükselir.
3. **Topla:** içinden bir oyuncak çıkar; tıklayınca çantaya girer. Çanta başta 20 oyuncak alır; doluyken yeni kutu alınmaz.
4. **Öğüt:** çantayı büyük makineye boşalt. En az 20 oyuncakla çalışır, oyuncakları öğütür ve **Neşe** basar. Noel Baba oyuncakları dağıtma derdinde değil, dışarı çıkmak istiyor.
5. **Güçlen:** Neşe ile geliştirme ağacından yükseltme al; her tur bir öncekinden hızlı ve büyük olur.
6. **İn:** kat bitince bacadan bir alt kata atla; hediyeler daha çok, daha sert ve çok daha değerlidir.

## 5. Kutular, oyuncaklar ve açma ilerlemesi

**Açma ilerlemesi (Daha İyi Alet):** bir kutunun vuruş sayısı, kutunun vuruşu × katın kâğıt sertliği ÷ vuruş gücüdür. Aletin gücünü ağaçtaki *Güçlü Bilek* katlar. İlk kattaki hâli:

| Seviye | Alet | Güç | Küçük kutu | Dev kutu |
| --- | --- | --- | --- | --- |
| 0 | Çıplak el (yırtma) | 1 | 6 vuruş | 14 vuruş |
| 1 | Sıcak eldiven | 1,5 | 4 | 10 |
| 2 | Mektup açacağı | 2 | 3 | 7 |
| 3 | Makas | 3 | 2 | 5 |
| 4 | Altın makas | 5 | 2 | 3 |
| 5 | Sihirli değnek | 14 | 1 | 1 |

Buna **Sıkı Tutuş** (basılı tutunca vuruşlar kendiliğinden gelir, kutular art arda alınır) ve **Çabuk Eller** (kutu ele daha hızlı gelir) eklenir.

| Kutu | Vuruş | Görülme | Ortalama oyuncak değeri |
| --- | --- | --- | --- |
| Küçük | 6 | %70 | yaklaşık 1,5 |
| Kurdeleli | 8 | %23 | yaklaşık 4,7 |
| Dev | 14, elde daha büyük, kamera sarsılır | %5 | yaklaşık 20 |
| Yıldızlı | 6, **Kar Fırtınası** başlatır | %1 | yaklaşık 14,5 |
| Barutlu (koyu kâğıt, altın kurdele) | 10, patlar ve 6 komşusunu açar | %1 | yaklaşık 8 |
| Matruşka (iç içe çerçeveler), 2. kattan itibaren | 3 kutu iç içe, her biri 4 | %1,2 | yaklaşık 39 |
| Kilitli (zincir ve asma kilit), 3. kattan itibaren | 5, anahtar ister | %1 | yaklaşık 48 |
| Kaçan (gözlü, botlu), 4. kattan itibaren | 4, üç kez zıplar, sonra yorulur | %1 | yaklaşık 24 |

**Kilitli kutu ve anahtar:** anahtar yalnızca kilitli kutusu olan katlarda (3–5), kim açarsa açsın her 70–110 hediyede bir çıkar; kilitli kutular da yaklaşık %1 olduğundan anahtar kabaca kilit kadardır. Anahtarlar alt kata taşınır; başka yerden anahtar çıkmaz. Yığında yalnızca kilitli kutu kaldıysa kilit anahtarsız açılır. Patlama kilidi kırar.

**Kaçan kutu:** oyuncu bakınca 0,35 sn içinde 1,4–3 m öteye, oyuncunun gördüğü bir yere zıplar. Hızlı tıklayan hemen yakalar. Üstünde kutu varsa kaçamaz. Basılı tutmak kaçan ve kilitli kutuyu almaz, tıklamak gerekir.

Elfler yıldızlı, kilitli ve kaçan kutulara dokunmaz, altlarındakini alır. Elfin açtığı matruşkadan oyuncak tek seferde çıkar.

İlk beş kutunun oranları ve ortalama değerleri her katta aynıdır; katlar sadece kâğıt ve oyuncak görünüşünü değiştirir, değeri katın çarpanı büyütür. Toplam 35 oyuncak vardır.

İlk katın oyuncakları (Neşe): baston şeker, kurabiye, cam top 1 · çıngırak, kakao kupası 2 · zencefilli adam 3 · Noel şapkası 4 · ayıcık 8 · fındıkkıran 10 · tren 15 · kar küresi 25 · zencefilli ev 40 · kızak 100.

**Biçimler:** aynı tür kutu farklı boylarda gelir. Küçük kutu küp, minik, yassı, uzun, dik veya geniş; kurdeleli kutu kapaklı küp, uzun, dik veya yassı; dev kutu iri veya upuzun olabilir. Biçim sadece görünüştür, vuruş sayısını ve oyuncağı değiştirmez. Yığında kutular gerçek yükseklikleriyle üst üste durur; minikler daha dağınıktır.

Değerler `GiftBoxType` ve `ToyType` SO'larında, biçimler `GiftShape` SO'larındadır. Anahtar ve kaçma kuralları `SpecialGiftsConfig` SO'sundadır. İleride: kömür kutusu.

## 6. Ekonomi ve patlama anları

- **Oyuncağın değeri:** `taban × kat çarpanı × oyuncak yükseltmeleri × kombo × fırtına`; altın oyuncakta ayrıca ×10, elfin açtığında elf çarpanı.
- **Neşe:** tek para. Sadece öğütücü Neşe verir: `oyuncakların değeri × öğütücü gücü × yük bonusu` (20'nin üstündeki her oyuncak yüke %0,4 ekler). Prestij yok.
- **Kombo:** elle art arda açılan kutular oyuncağın değerini çarpar (10 → ×1,5, 25 → ×2, 50 → ×3, 100 → ×5). 6 sn açılış olmazsa 4 sn içinde söner; makineye koşup dönmeye yetecek kadar süre.
- **Hediye patlaması:** elde açılan kutu (şansla) veya barutlu kutu patlar, yığındaki en yakın kutular art arda açılır ve oyuncakları doğrudan makineye uçar. Barutlu kutular zinciri sürdürür.
- **Altın oyuncak:** elde açılan kutudan şansla çıkar, 10 kat değerlidir.
- **Kar Fırtınası:** yıldızlı kutudan sonra 20 sn boyunca her oyuncak ×3, ekranda kar ve konfeti.
- Büyük sayılar `double` tutulur ve Türkçe kelimeyle kısaltılır: 9.999'a kadar tam sayı, sonra 12,3 bin, 3,4 milyon, 5,6 milyar, 1,2 trilyon. Ekonomi milyarlar ölçeğinde biter (en pahalı seviye birkaç trilyon).

Tempo (simülasyon `tools/balance/simulate.py`, gerçek bir kayda göre ayarlandı): ölçülen oyuncu hızıyla yaklaşık 130–140 dakika; katlar yaklaşık 27, 26, 34, 26 ve 19 dakika. Çok hızlı oyuncu 1 saat 50, yavaş oyuncu 4 saat civarında bitirir. Süre bilerek kısaltılmıyor; 2,5 saati aşması sorun değil. Şans makinesi dışındaki 167 seviyenin neredeyse hepsi alınır; iki alım arasındaki en uzun bekleme 5 dakika civarıdır. Kusursuz oynayan, bir katın seviyelerini kat bitmeden tüketir ve 15–20 dakika kadar bekler. Tek tek toplanan çöp ve soba, istekler, raf, olaylar ve Dev Hediye hesaba katılmıştır, ama gerçek oyunla henüz ölçülmedi.

**Salondaki ek eğlenceler** (sayılar `ExtrasData` içinde):

- **Elf istekleri:** panoda üç görev, zorlu ve uzun (150–300 oyuncak, 50–120 kombo, 3–8 nadir hediye…); biri alınınca yerine yenisi 90 saniye sonra gelir. Ödül, 200–350 oyuncak değerinde Neşe.
- **Oyuncak koleksiyonu:** 35 oyuncağın ilk bulunanı ve sonra altın hâli oyuncunun yanında bekler; bulununca gözün önünde dönen oyuncakla "Yeni oyuncak!" kartı çıkar; raftaki parlayan yerine bakıp tıklayınca oyuncak ışıltılı bir yayla oraya uçar. Rafın yanındaki kürsüde **koleksiyon kitabı** durur: setleri, ödüllerini ve oyuncakları listeler, bulunmayanlar "???". Raftaki her oyuncak bütün oyuncakların değerini %1, altın hâli %2 artırır. Raf 7 sıra (set) hâlinde; dolan her sıra kalıcı bir ödül verir (Kurabiyeler: çanta %20; Ağaç Süsleri: oyuncak değeri %15; Tatlılar: kombo +3 sn; Sıcak Köşe: öğütme %15 kısa; Ziller ve Fişekler: patlama +%2; Kış Köyü: fırtına +10 sn; Oyuncak Dükkânı: öğütücü Neşesi %25).
- **Kat olayları:** 2,5–4 dakikada bir, 40 saniyelik, kata özgü olay (uçan hediyeler, kaçışan oyuncaklar, buz blokları, coşan kazan, yıldız yağmuru). Yakalanan her hedef anında Neşe verir (hedefin üstünde "+" yazısı). Hepsi yakalanırsa 60 sn oyuncak değeri ×2; kaçırılan olursa 45 sn ×0,7 (buzlarda kaçırmak 45 sn yavaş yürüyüş ve yavaş öğütme). Olay bitince sonuç haber olarak yazılır.
- **Kâğıt çöpü ve ocak:** elde açılan her hediyenin kâğıdı buruşuk bir top olup yere düşer. Her topa bakıp tıklayınca çuvala uçar; art arda toplananların sesi giderek incelir. Çuval (60 kâğıt) öğütücünün yanındaki şömineye (ocak) boşaltılır: toplar tek tek ateşe uçar, her biriyle alev, kor ve ışık büyür. Ocak harlıyken öğütücü %25 hızlı çalışır ve 1,5 kat Neşe verir (kâğıt başına 2 sn, en çok 4 dk; dolu çuval yarıya kadar harlar). Ağaçta dört yükseltmesi var: Büyük Çuval (90/130/180 kâğıt), Kâğıt Mıknatısı (alınan topun 1/2/3 m çevresindekiler de gelir), Uzun Yanan Ocak (süreler 1,5 ve 2 kat), Körük (Neşe 1,75 ve 2 kat). Yer çok dağınıksa yürüme yavaşlar.
- **Dev Hediye:** kat bitince kapağın üstüne düşer; her vuruşta artan sarsıntı, ses ve kıvılcım; yırtılınca patlama, fanfar ve 100 oyuncaklık yağmur (her biri 3 kat değerli) verir, sonra baca açılır.

## 7. Geliştirme ağacı ve otomasyon

Oyuncu her işi önce elle yaşar, sıkıldığı anda onu kolaylaştıran yükseltme açılır. Elle açmak hiçbir zaman anlamsız olmaz: kombo, altın oyuncak ve yıldızlı kutular oyuncuya aittir.

- **37 yükseltme, 203 seviye, tek kök** (*Daha İyi Alet*). Yeni olanlar ve ayrıntı: `docs/tasks/033-ekonomi-ve-yeni-yukseltmeler.md`. Her etki tek bir yükseltmedir; aynı etkinin başka adla devamı yoktur (kullanıcı kararı). Ağaç büyür: bir yükseltmenin ilk seviyesi alınınca dalları görünür; çoğu dal belli bir seviye ister.
- **Noel Şansı** sağ duvara, öğütücünün karşısına bir şans makinesi getirir: oyuncu bahsi seçer (Neşe'nin %1'inden hepsine), üç aynı oyuncak bahsin katını, kar küresi bir kar fırtınası verir. Oynamak isteğe bağlıdır ve ortalama kazanç her seviyede bahsin altındadır (ayrıntı: `docs/tasks/017-slot-makinesi.md`).
- Bir yükseltmenin üst seviyeleri alt katlarda satılır: kutuda "Kat 3" yazar, o kata inince fiyatı görünür.
- Beş renkli dal. Kat sütunları, o katta satışa çıkan seviye sayısıdır:

| Dal | Yükseltme | Ne yapar | Kat 1 | Kat 2 | Kat 3 | Kat 4 | Kat 5 | Toplam |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Eller | Daha İyi Alet | Her hediye daha az vuruşla açılır. | 4 | 1 | – | – | – | 5 |
| Eller | Sıkı Tutuş | Tuşu basılı tut, vuruşlar kendiliğinden gelsin. | 2 | 2 | – | 2 | – | 6 |
| Eller | Çabuk Eller | Hediyeler yığından eline daha hızlı gelir. | 2 | 1 | 2 | – | 1 | 6 |
| Eller | Güçlü Bilek | Her vuruşun daha güçlü iner. | 3 | 1 | 2 | 2 | 2 | 10 |
| Eller | Uzun Kollar | Daha uzaktaki hediyelere uzan. | 2 | 1 | – | – | – | 3 |
| Eller | Çevik Botlar | Daha hızlı yürü. | 2 | 1 | 1 | 1 | – | 5 |
| Eller | Sıcak Tempo | Kombo daha geç söner. | 2 | 1 | 1 | 1 | – | 5 |
| Eller | Kombo Ustası | Kombonun verdiği ek değer büyür. | 2 | 1 | 2 | – | 2 | 7 |
| Çanta ve oyuncak | Büyük Çanta | Makineye gitmeden daha çok oyuncak taşı. | 4 | 2 | 2 | – | 2 | 10 |
| Çanta ve oyuncak | Mıknatıslı Çanta | Oyuncaklar çantaya kendiliğinden atlar. | 1 | – | – | – | – | 1 |
| Çanta ve oyuncak | Parlak Oyuncaklar | Her oyuncak daha değerli. | 4 | 3 | 3 | 3 | 3 | 16 |
| Çanta ve oyuncak | Altın Dokunuş | Elinde açtığın hediyeden bazen altın oyuncak çıkar: 10 kat değerli. | 2 | 2 | 2 | – | 2 | 8 |
| Çanta ve oyuncak | Saf Altın | Altın oyuncaklar daha da değerli. | – | 3 | – | 2 | – | 5 |
| Makine | Keskin Dişler | Makine her oyuncaktan daha çok Neşe çıkarır. | 5 | 3 | 3 | 3 | 3 | 17 |
| Makine | Geniş Huni | Daha büyük yük; 20'nin üstündeki her oyuncak için ek Neşe. | 2 | 2 | 2 | – | 1 | 7 |
| Makine | Sıkı Pres | Büyük yüklerin ek Neşesi artar. | 1 | 2 | 2 | – | – | 5 |
| Makine | Kızgın Motor | Makine bir yükü daha çabuk bitirir. | 2 | 2 | 1 | 1 | – | 6 |
| Makine | Noel Şansı | Köşeye bir şans makinesi gelir. Kolu çek, Neşe'ni katla ya da kaybet. | 1 | 1 | 1 | 1 | – | 4 |
| Elfler | İlk Elf | Kapının altından sızar, hediye açar, makineyi besler. Yıldızlı hediyeler sana kalır. | 2 | 1 | – | – | – | 3 |
| Elfler | Elf Takımı | Takıma bir elf daha katılır. | 2 | 1 | 1 | 1 | – | 5 |
| Elfler | Usta Elfler | Elflerin açtığı oyuncaklar daha değerli. | 1 | 2 | 2 | 1 | 2 | 8 |
| Elfler | Sıcak Kakao | Kakao içen elf hızlı çalışır. | – | 2 | – | 2 | – | 4 |
| Sihir | Hediye Patlaması | Elinde açtığın hediye bazen patlar ve yığındaki komşularını da açar. | 2 | 1 | 1 | 1 | – | 5 |
| Sihir | Büyük Patlama | Bir patlama daha çok hediye açar. | 2 | 1 | 1 | 1 | 2 | 7 |
| Sihir | Uzun Fırtına | Kar fırtınası daha uzun sürer. | 2 | 1 | – | – | – | 3 |
| Sihir | Sert Fırtına | Fırtınada her oyuncak daha değerli. | – | 3 | – | 2 | 2 | 7 |
| Sihir | Kar Çağıran | Her hediye küçük bir şansla fırtına başlatır. | – | 2 | 1 | – | – | 3 |

Her seviyenin fiyatı ve katı tek tek yazılıdır. Bir değere birden çok yükseltme etki edebilir: `(başlangıç + eklenenler) × çarpanlar`. Başlangıç tablosu `Scripts/Editor/UpgradeTable.cs`'de, oyunun okuduğu değerler `Data/Upgrades/` altındaki SO'lardadır.

**Yapılmayacak:** taşıma bandı ve ayrı otomasyon makineleri (kullanıcı kararı). Yardımcılar elflerdir.

## 8. Altın Hediye avı

- Son katın yığınında **tek** Altın Hediye vardır. Parıltısı kutuların arasından ilk dakikadan görünür, uzaktan zil sesi gelir.
- Yeri her oyunda değişir ama hep en derin katmandadır (yığının son %4–15'i kalınca ortaya çıkar; tünel kazarak oyun erken bitirilemez).
- Bazı kutulardan **altın kurdele parçası** çıkar (toplam 5). Her parça parıltıyı güçlendirir ve aranacak alanı daraltır. Yaklaştıkça zil sesi yükselir.
- Altın Hediye açılınca içinden anahtar çıkar, Noel Baba kapıyı açar ve oyun biter. Kalan hediyeleri açmak isteğe bağlı bir ek hedeftir.

## 9. Kapsam

**Şu an oynanan:** 5 kat (29.200 hediye), bacayla iniş, 8 kutu türü, 35 oyuncak, öğütücü, 37 yükseltmelik ağaç (203 seviye), şans makinesi, 6 elf, kombo, Kar Fırtınası, hediye patlaması, altın oyuncak, Altın Hediye avı, Dev Hediye, kâğıt çöpü ve şöminedeki ocak, konveyör bant, çöpçü elf, elf istekleri, oyuncak koleksiyonu, kat olayları, bitiş sahnesi, kayıt.

**Sırada:** seslerin bir kez daha elden geçmesi, en son ana menü ve ayarlar (010).

**Kural:** açma hissi asla kısılmaz; zaman yetmezse önce içerik azalır. itch.io sürümü ve tarih hedefi yoktur.

## 10. Görsel ve ses dili

- Low-poly, stilize. Hazır Asset Store Noel paketleri kullanılır; zaman açma hissine ve efektlere harcanır.
- İçerisi sıcak (kırmızı, çam yeşili, altın; şömine ve ağaç ışıkları), pencerelerden görünen dışarısı soğuk mavi-beyaz.
- Parçacıklar: yırtılan kâğıt, kurdele kopuşu, kar, konfeti. Kombo yükseldikçe miktar artar.
- Yığın: kutuların hepsi (son katta 10.000) gerçek, ama nesne değil veri; sadece görünen dış kabuk GPU instancing ile çizilir. Ele alınan kutu gerçek nesne olur.
- Öğütücü: kırmızı gövde, pirinç huni, dönen silindirler, buhar; çanta dolunca lambası yanıp söner.
- Ses: birkaç farklı kâğıt yırtma ve kurdele sesi, küçük zil tonları, yıldızlı kutu için özel melodi.
- Slot hissi: büyük kutunun son vuruşlarında tizleşen tıkırtı, öğütücü doldukça yükselen notalar, oyuncağın değerine göre büyüyen kazanç sesi, öğütücüde para yağmuru, altın oyuncakta jackpot.
- Müzik: sakin Noel müziği; yüksek komboda ve Kar Fırtınası'nda daha hızlı parçalara geçer.

## 11. Referanslar

- **100,000 Tickets** (CubeQuad Games): birinci şahıs, devasa yığın, otomasyon, sonda açılan kasa. Farkımız: kumar yok, kutular çeşitli, Noel hikâyesi.
- **Unboxathon:** kutu açmayı küçük tatmin edici adımlara bölmek.
- **PowerWash Simulator:** görünür ilerleme, sakin tempo.
- **Unpacking:** eşyalarla anlatılan hikâye.
- **Cookie Clicker:** katlanarak büyüyen sayılar.
