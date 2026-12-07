# Unity-MCP kurulumu (bir kerelik, kullanıcı yapar)

Kaynak: https://github.com/IvanMurzak/Unity-MCP (kurulum rehberi: `docs/installation.md`).

## 1. Paketi kur

1. Unity'de `D:\Unity\NoelGame` projesini aç.
2. Unity-MCP'nin son sürüm sayfasından `AI-Game-Dev-Installer.unitypackage` dosyasını indir.
3. Proje açıkken dosyaya çift tıkla (ya da Assets ▸ Import Package ▸ Custom Package) ve içe aktar.

Alternatif: `openupm add com.ivanmurzak.unity.mcp`.

## 2. Claude Code'a yerel bağlan (hesap gerekmez)

1. Unity'de **Window ▸ AI Game Dev** penceresini aç.
2. Bağlantı türünü **Custom** yap ve **Configure**'a bas. Bu, proje köküne Claude Code için `.mcp.json` yazar.
3. Elle yapmak istersen proje köküne şu `.mcp.json` dosyası konur (port AI Game Dev penceresinde yazar):

```json
{
  "mcpServers": {
    "ai-game-developer": {
      "command": "D:/Unity/NoelGame/Library/mcp-server/win-x64/gamedev-mcp-server.exe",
      "args": ["port=<PORT>", "client-transport=stdio"]
    }
  }
}
```

## 3. Güvenlik

Yerel sunucu varsayılan olarak kimlik doğrulamasız başlar; sadece `127.0.0.1`'i dinler ama bilgisayardaki herhangi bir program bağlanabilir. AI Game Dev penceresinde **Authorization Token**'ı `token` yap ve **Configure**'a tekrar bas.

## 4. Claude Code'u başlat

1. Terminalde `cd D:\Unity\NoelGame` ve `claude`.
2. İlk mesaj: `docs/tasks/001-proje-iskeleti.md'yi oku ve uygula`.
3. Unity açık kalmalı; Claude Code MCP üzerinden editöre bağlanır.

## 5. Git (önerilir)

Proje köküne Unity `.gitignore` dosyası eklendi. GitHub'da özel bir depo açıp `git init` → ilk commit yapmak, Claude Code'un değişikliklerini geri alabilmek için güvence sağlar.
