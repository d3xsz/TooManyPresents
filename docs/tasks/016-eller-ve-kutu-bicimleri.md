# 016 — Noel Baba'nın elleri ve kutu biçimleri

**Durum:** Kısmen (3 Aralık 2026; kod, sahne ve testler hazır, Play onayı bekliyor)

## Amaç
Kullanıcı: eller için hazır model kullanılsın, eller kutunun içine geçmesin, kutular yapay görünmesin; uzun, kısa, büyük, küçük kutular olsun.

## Yapılacaklar
- [x] Poly Christmas'taki Noel şapkalı adamın kollarından gerçek parmaklı eller, kırmızı kol ve beyaz kürk.
- [x] Eller kutunun boyuna göre durur, içine girmez.
- [x] Kutular Poly Christmas hediye modellerinden; kâğıt ve kurdele ayrıldığı için renkleri ve açılışları korunur.
- [x] 12 biçim ve 4 özel kutu; yığın gerçek yüksekliklerle durur.
- [x] Daha sakin kâğıt renkleri ve desenleri (kar tanesi, yıldız, çam, puan, şerit, kareli, düz).
- [ ] Kullanıcı Play'de elleri ve kutuları beğenir.

## Bitti sayılması için
- Kullanıcı elleri ve kutuları beğendi.

## Notlar
- **Pakette tam bir Noel Baba yok:** kırmızı kazaklı, Noel şapkalı adamın (`SKM_Man_Santahat_Christmas`) sağ kolu kesildi, sol el onun aynası. Vücut görünmediği için sadece kollar gerekiyor.
- **Kâğıt ve kurdele ayrımı:** paketin hediyeleri tek parça ama birbirine değmeyen kabuklardan oluşur. `GiftMeshBuilder` bunları ayırır, kutuyu uzatırken kurdelenin enini ve fiyongu bozmaz.
- **Yeni biçim:** `GiftShapeSetup` içindeki tabloya satır ekle, türün listesine adını yaz, `Noel > Setup > Rebuild Gift Shapes` çalıştır. En ve derinlik 1,04'ü geçmez, yoksa hücreye sığmaz.
- **Eller:** pozlar `HandMeshes`, açılar `HandsSetup` içinde. `Noel > Setup > Rebuild Arms and Tools`, sonra `Connect Scene`. `HandTests` her tür kutu ve her aletle ellerin içeri girmediğini ölçer.
- **Tek kutu prefab'ı:** yıldızlı, matruşka, kilitli ve kaçan kutunun ayrı prefab'ları silindi; fark artık `GiftShape`'te.
- **Kayıt:** biçim kaydedilmez, yükleyince yeniden seçilir (kâğıt rengi gibi). Eski kayıtlar çalışır.
- **Görünüş** gözle kontrol edilmedi.
