using Noel.Gameplay;

namespace Noel.Editor
{
    /// <summary>
    /// The starting values of the whole upgrade tree, one upgrade for every thing that can get better. Check
    /// changes with tools/balance/simulate.py. The game itself only reads the assets; Noel > Setup > Reset Upgrades writes this
    /// table into them.
    /// </summary>
    internal static class UpgradeTable
    {
        internal readonly struct Level
        {
            public readonly int Floor;
            public readonly double Cost;
            public readonly float Value;

            public Level(int floor, double cost, float value)
            {
                Floor = floor;
                Cost = cost;
                Value = value;
            }
        }

        internal sealed class Offer
        {
            public readonly string Id, Requires, ValueFormat, Name, Description;
            public readonly int RequiredLevel, X, Y;
            public readonly UpgradeBranch Branch;
            public readonly StatId Stat;
            public readonly StatChange Change;
            public readonly float StartValue;
            public readonly Level[] Levels;
            public readonly string[] LevelNames;

            public Offer(string id, string requires, int requiredLevel, UpgradeBranch branch, int x, int y,
                StatId stat, StatChange change, string valueFormat, float startValue, Level[] levels,
                string name, string description, params string[] levelNames)
            {
                Id = id;
                Requires = requires;
                RequiredLevel = requiredLevel;
                Branch = branch;
                X = x;
                Y = y;
                Stat = stat;
                Change = change;
                ValueFormat = valueFormat;
                StartValue = startValue;
                Levels = levels;
                Name = name;
                Description = description;
                LevelNames = levelNames;
            }
        }

        // The root first; everything else comes after the upgrade it needs.
        public static readonly Offer[] Offers =
        {
            new Offer("tool", null, 1, UpgradeBranch.Hands, 0, 0,
                StatId.StrokePower, StatChange.Set, "{0:0.##}", 1f,
                new[]
                {
                    L(1, 34d, 1.5f), L(1, 410d, 2f), L(1, 2100d, 3f), L(1, 14000d, 5f), L(1, 25000d, 14f)
                },
                "Daha İyi Alet", "Yeni bir alet alırsın. Daha güçlü alet, hediyeyi daha az vuruşla açar. Alt katlardaki kutular daha serttir, oralarda iyi alet şart.",
                "Çıplak el", "Sıcak eldiven", "Mektup açacağı", "Makas", "Altın makas", "Sihirli değnek"),
            new Offer("hold", "tool", 1, UpgradeBranch.Hands, -1, 1,
                StatId.HoldRate, StatChange.Set, "saniyede {0:0.#} vuruş", 0f,
                new[]
                {
                    L(1, 280d, 3f), L(1, 6600d, 6f), L(1, 31000d, 12f), L(1, 1.4e06d, 20f), L(3, 4.8e08d, 45f),
                    L(3, 1.1e10d, 105f)
                },
                "Sıkı Tutuş", "Tek tek tıklamak yerine farenin sol tuşunu basılı tut: vuruşlar kendiliğinden gelir. Her seviyede saniyede daha çok vurursun.",
                "Sadece tıklama"),
            new Offer("quick_hands", "tool", 1, UpgradeBranch.Hands, 1, 1,
                StatId.FetchSeconds, StatChange.Set, "{0:0.##} saniye", 0.5f,
                new[]
                {
                    L(1, 220d, 0.4f), L(1, 5200d, 0.3f), L(1, 78000d, 0.22f), L(2, 1.3e07d, 0.16f), L(2, 3.7e07d, 0.12f),
                    L(4, 4.3e10d, 0.08f)
                },
                "Çabuk Eller", "Tıkladığın hediye yığından eline daha çabuk gelir. Arka arkaya hediye açarken daha az beklersin."),
            new Offer("strength", "tool", 2, UpgradeBranch.Hands, 0, 1,
                StatId.StrokePower, StatChange.Multiply, "x{0:0.##} vuruş gücü", 1f,
                new[]
                {
                    L(1, 140d, 1.5f), L(1, 1700d, 2.2f), L(1, 7900d, 3f), L(1, 1.3e05d, 5f), L(2, 2.3e07d, 8f),
                    L(2, 7.8e07d, 14f), L(3, 2.2e09d, 35f), L(3, 4.8e09d, 105f), L(4, 2.5e10d, 350f), L(4, 4.9e11d, 1500f)
                },
                "Güçlü Bilek", "Elindeki alet ne olursa olsun her vuruşun gücü çarpılır. Sert kutular daha az vuruşla açılır."),
            new Offer("reach", "quick_hands", 1, UpgradeBranch.Hands, 2, 1,
                StatId.Reach, StatChange.Multiply, "x{0:0.##} uzaklık", 1f,
                new[]
                {
                    L(1, 410d, 1.25f), L(1, 14000d, 1.5f), L(1, 2.2e05d, 1.75f)
                },
                "Uzun Kollar", "Daha uzaktaki hediyeleri alabilirsin. Yığının tepesine ve ortasına yaklaşmadan uzanırsın."),
            new Offer("walk", "reach", 1, UpgradeBranch.Hands, 3, 1,
                StatId.WalkSpeed, StatChange.Multiply, "x{0:0.##} hız", 1f,
                new[]
                {
                    L(1, 760d, 1.15f), L(1, 5500d, 1.3f), L(1, 1.8e06d, 1.5f), L(2, 1.4e08d, 1.8f), L(3, 1.7e10d, 2.15f)
                },
                "Çevik Botlar", "Daha hızlı yürürsün. Yığın ile Neşe Öğütücü arasındaki yol kısalır, hediye açmaya daha çok zaman kalır."),
            new Offer("combo_time", "hold", 1, UpgradeBranch.Hands, -2, 1,
                StatId.ComboSeconds, StatChange.Add, "+{0:0.#} saniye", 0f,
                new[]
                {
                    L(1, 620d, 2f), L(1, 22000d, 3.5f), L(1, 5.1e05d, 5f), L(2, 4.5e07d, 9f), L(3, 2.2e09d, 13f)
                },
                "Sıcak Tempo", "Elinde ara vermeden hediye açtıkça kombon büyür, ara verince söner. Bu geliştirme sönmeyi geciktirir: makineye gidip dönene kadar kombonu koruyabilirsin."),
            new Offer("combo_power", "combo_time", 1, UpgradeBranch.Hands, -3, 1,
                StatId.ComboPower, StatChange.Multiply, "x{0:0.##} kombo ödülü", 1f,
                new[]
                {
                    L(1, 1300d, 1.14f), L(1, 8600d, 1.32f), L(1, 1.4e06d, 1.55f), L(2, 3.9e07d, 1.9f), L(2, 2.4e08d, 2.41f),
                    L(4, 3.1e11d, 3.31f), L(4, 2.6e12d, 4.58f)
                },
                "Kombo Ustası", "Kombon büyüdükçe elinde açtığın hediyeler daha değerli olur. Bu geliştirme kombonun verdiği ek değeri çarpar; uzun kombo yapana çok kazandırır."),
            new Offer("bag", "tool", 1, UpgradeBranch.Bag, -1, 0,
                StatId.BagCapacity, StatChange.Set, "{0:0} oyuncak", 20f,
                new[]
                {
                    L(1, 59d, 30f), L(1, 550d, 50f), L(1, 3000d, 85f), L(1, 20000d, 140f), L(1, 25000d, 230f),
                    L(1, 3.9e05d, 350f), L(2, 1.3e07d, 500f), L(2, 4.7e07d, 725f), L(4, 1.2e10d, 1100f),
                    L(4, 2e11d, 1800f)
                },
                "Büyük Çanta", "Çantana daha çok oyuncak sığar. Dolmadan daha çok hediye açar, makineye daha az gidersin."),
            new Offer("auto_collect", "bag", 3, UpgradeBranch.Bag, -2, -1,
                StatId.AutoCollect, StatChange.Set, "{0:0.##}", 0f,
                new[]
                {
                    L(1, 1200d, 1f)
                },
                "Mıknatıslı Çanta", "Hediyeden çıkan oyuncak, sen tıklamadan çantana atlar. Hemen sıradaki hediyeye geçersin.",
                "Elle", "Kendiliğinden"),
            new Offer("toy_value", "bag", 1, UpgradeBranch.Bag, -2, 0,
                StatId.ToyValue, StatChange.Multiply, "x{0:0.##} değer", 1f,
                new[]
                {
                    L(1, 100d, 1.14f), L(1, 860d, 1.32f), L(1, 4100d, 1.51f), L(1, 8600d, 1.74f), L(1, 25000d, 2.24f),
                    L(1, 1.5e05d, 2.87f), L(1, 1.2e06d, 3.62f), L(2, 1.2e07d, 4.58f), L(2, 2.6e07d, 5.91f), L(2, 1.7e08d, 7.42f),
                    L(3, 3.7e08d, 10f), L(3, 1.5e09d, 14f), L(3, 5.1e09d, 19f), L(4, 2.2e10d, 30f),
                    L(4, 4.8e10d, 46f), L(4, 4.1e11d, 71f)
                },
                "Parlak Oyuncaklar", "Hediyelerden çıkan bütün oyuncakların değeri çarpılır. Elflerin ve patlamaların açtıkları da buna dahildir."),
            new Offer("gold_chance", "toy_value", 1, UpgradeBranch.Bag, -3, 0,
                StatId.GoldenToyChance, StatChange.Add, "%{0:0.#} şans", 0f,
                new[]
                {
                    L(1, 830d, 4f), L(1, 5500d, 8f), L(1, 1.4e05d, 12f), L(1, 1.5e06d, 16f), L(2, 4.7e07d, 23f),
                    L(2, 3e08d, 31f), L(4, 3.4e11d, 41f), L(4, 1.4e12d, 51f)
                },
                "Altın Dokunuş", "Elinde açtığın her hediyede, oyuncağın altın çıkma şansı olur. Altın oyuncak normalinden 10 kat değerlidir."),
            new Offer("gold_power", "gold_chance", 2, UpgradeBranch.Bag, -3, -1,
                StatId.GoldenToyPower, StatChange.Multiply, "x{0:0.##} altın değeri", 1f,
                new[]
                {
                    L(1, 39000d, 1.27f), L(1, 3.1e05d, 1.61f), L(1, 1.7e06d, 2.05f), L(3, 2.6e09d, 3.03f), L(3, 9.9e09d, 4.58f)
                },
                "Saf Altın", "Altın oyuncakların değeri bir kat daha çarpılır. Altın Dokunuş ne kadar yüksekse o kadar işe yarar."),
            new Offer("grinder_power", "tool", 1, UpgradeBranch.Machine, 1, 0,
                StatId.GrinderPower, StatChange.Set, "x{0:0.##} Neşe", 1f,
                new[]
                {
                    L(1, 62d, 1.24f), L(1, 380d, 1.55f), L(1, 1400d, 1.98f), L(1, 5500d, 2.51f), L(1, 7100d, 3.51f),
                    L(1, 28000d, 4.97f), L(1, 1.5e05d, 7.01f), L(1, 1.8e06d, 10f), L(2, 1.2e07d, 14f), L(2, 3.7e07d, 19f),
                    L(2, 7.1e07d, 26f), L(3, 2.2e08d, 39f), L(3, 1.6e09d, 58f), L(3, 4.7e09d, 86f),
                    L(4, 1.2e10d, 140f), L(4, 2.2e11d, 240f), L(4, 6.5e11d, 390f)
                },
                "Keskin Dişler", "Neşe Öğütücü her oyuncaktan daha çok Neşe çıkarır. Makineye giren her oyuncağa etki eder; en güvenli kazanç budur."),
            new Offer("grinder_size", "grinder_power", 1, UpgradeBranch.Machine, 2, 0,
                StatId.GrinderCapacity, StatChange.Set, "{0:0} oyuncak", 20f,
                new[]
                {
                    L(1, 720d, 40f), L(1, 15000d, 80f), L(1, 78000d, 160f), L(1, 1.1e06d, 320f), L(2, 3.1e07d, 700f),
                    L(2, 2.2e08d, 1600f), L(4, 3.4e11d, 4800f)
                },
                "Geniş Huni", "Makine bir seferde daha çok oyuncak öğütür. Büyük yük daha kârlıdır: 20'nin üstündeki her oyuncak, bütün yüke ek Neşe katar."),
            new Offer("load_bonus", "grinder_size", 1, UpgradeBranch.Machine, 3, 0,
                StatId.LoadBonus, StatChange.Multiply, "x{0:0.##} ek Neşe", 1f,
                new[]
                {
                    L(1, 7600d, 1.21f), L(1, 1.3e05d, 1.51f), L(1, 2e06d, 1.96f), L(2, 3e07d, 2.87f), L(2, 2.4e08d, 4.37f)
                },
                "Sıkı Pres", "Makineye 20'den çok oyuncak attığında kazandığın ek Neşe çarpılır. Geniş Huni ve Büyük Çanta ile birlikte güçlenir."),
            new Offer("grinder_speed", "grinder_power", 1, UpgradeBranch.Machine, 2, -1,
                StatId.GrinderSeconds, StatChange.Set, "{0:0.#} saniye", 6f,
                new[]
                {
                    L(1, 230d, 5f), L(1, 6600d, 4f), L(1, 31000d, 2.5f), L(1, 1.4e06d, 1.5f), L(2, 3.1e07d, 1f),
                    L(3, 2.5e09d, 0.6f)
                },
                "Kızgın Motor", "Makine bir yükü daha kısa sürede öğütür. Neşen daha çabuk gelir, sıradaki yük daha az bekler."),
            new Offer("slot", "grinder_speed", 1, UpgradeBranch.Machine, 3, -1,
                StatId.SlotPower, StatChange.Set, "ödüller x{0:0.##}", 0f,
                new[]
                {
                    L(1, 1700d, 1f), L(1, 1.4e05d, 1.03f), L(2, 7.4e06d, 1.06f), L(3, 1.2e09d, 1.1f)
                },
                "Noel Şansı", "Salona bir şans makinesi gelir. Neşenle bahis koy ve kolu çek: üç aynı oyuncak bahsini katlar, tutmazsa bahsi kaybedersin. Sonraki seviyeler ödülleri büyütür.",
                "Makine yok"),
            new Offer("first_elf", "grinder_power", 2, UpgradeBranch.Elves, 1, -1,
                StatId.ElfSeconds, StatChange.Set, "{0:0} saniyede bir hediye", 0f,
                new[]
                {
                    L(1, 410d, 20f), L(1, 14000d, 16f), L(1, 2.2e05d, 12f)
                },
                "İlk Elf", "Bir elf yardıma gelir. Kendi kendine hediye açar ve oyuncağını doğrudan makineye atar. Yıldızlı hediyeleri sana bırakır. Her seviyede daha sık açar.",
                "Elf yok"),
            new Offer("elf_team", "first_elf", 1, UpgradeBranch.Elves, 1, -2,
                StatId.ElfCount, StatChange.Set, "{0:0} elf", 1f,
                new[]
                {
                    L(1, 970d, 2f), L(1, 6900d, 3f), L(1, 9.7e05d, 4f), L(2, 4.2e07d, 5f), L(3, 9.7e09d, 6f)
                },
                "Elf Takımı", "Takıma bir elf daha katılır. Her elf ayrı çalışır: iki elf, iki kat hediye demektir.",
                "1 elf"),
            new Offer("elf_value", "first_elf", 1, UpgradeBranch.Elves, 2, -2,
                StatId.ElfValue, StatChange.Multiply, "x{0:0.##} elf değeri", 1f,
                new[]
                {
                    L(1, 5500d, 1.21f), L(1, 1.4e05d, 1.55f), L(1, 2e06d, 2.05f), L(2, 2.2e07d, 3.03f), L(2, 5.9e07d, 4.37f),
                    L(3, 2.3e09d, 6.05f), L(4, 2.1e11d, 12f), L(4, 1.2e12d, 21f)
                },
                "Usta Elfler", "Elflerin açtığı hediyelerden çıkan oyuncakların değeri çarpılır. Senin açtıkların değişmez."),
            new Offer("elf_speed", "elf_team", 1, UpgradeBranch.Elves, 1, -3,
                StatId.ElfSeconds, StatChange.Multiply, "x{0:0.##} bekleme", 1f,
                new[]
                {
                    L(1, 31000d, 0.7f), L(1, 1.4e06d, 0.46f), L(3, 4.8e08d, 0.32f), L(3, 1.1e10d, 0.22f)
                },
                "Sıcak Kakao", "Elfler iki hediye arasında daha az bekler. x0.5, bekleme yarıya indi demektir: elfler iki kat hızlı çalışır."),
            new Offer("blast_chance", "tool", 1, UpgradeBranch.Magic, 0, -1,
                StatId.BlastChance, StatChange.Add, "%{0:0.#} şans", 0f,
                new[]
                {
                    L(1, 310d, 4f), L(1, 8600d, 8f), L(1, 1e05d, 12f), L(2, 1.6e07d, 16f), L(3, 5.6e08d, 20f)
                },
                "Hediye Patlaması", "Elinde açtığın hediye bazen patlar ve yığındaki komşu hediyeleri de açar. Çıkan oyuncaklar doğrudan makineye uçar, çantanda yer tutmaz."),
            new Offer("blast_size", "blast_chance", 1, UpgradeBranch.Magic, -1, -1,
                StatId.BlastSize, StatChange.Add, "+{0:0} hediye", 0f,
                new[]
                {
                    L(1, 590d, 1f), L(1, 4100d, 2f), L(1, 9.7e05d, 4f), L(2, 7e07d, 6f), L(3, 2.5e09d, 9f),
                    L(4, 4e10d, 13f), L(4, 2.8e11d, 17f)
                },
                "Büyük Patlama", "Her patlama yığından daha çok hediye açar. Hediye Patlaması'nın şansı arttıkça daha çok işe yarar."),
            new Offer("storm_time", "blast_chance", 1, UpgradeBranch.Magic, 0, -2,
                StatId.StormSeconds, StatChange.Add, "+{0:0} saniye", 0f,
                new[]
                {
                    L(1, 830d, 6f), L(1, 5500d, 13f), L(1, 7.4e05d, 20f)
                },
                "Uzun Fırtına", "Yıldızlı bir hediye açınca kar fırtınası başlar ve bütün oyuncaklar daha değerli olur. Bu geliştirme fırtınayı uzatır."),
            new Offer("storm_power", "storm_time", 1, UpgradeBranch.Magic, 0, -3,
                StatId.StormPower, StatChange.Multiply, "x{0:0.##} fırtına değeri", 1f,
                new[]
                {
                    L(1, 30000d, 1.16f), L(1, 2.2e05d, 1.35f), L(1, 1.2e06d, 1.55f), L(3, 1.1e09d, 2.05f), L(3, 3.1e09d, 2.7f),
                    L(4, 2.5e10d, 3.74f), L(4, 3.4e11d, 5.24f)
                },
                "Sert Fırtına", "Kar fırtınası sürerken açılan her oyuncak daha da değerli olur. Fırtına başlayınca hızlı hızlı hediye aç."),
            new Offer("storm_chance", "storm_time", 1, UpgradeBranch.Magic, -1, -2,
                StatId.StormChance, StatChange.Add, "%{0:0.#} şans", 0f,
                new[]
                {
                    L(1, 32000d, 0.8f), L(1, 7.4e05d, 1.6f), L(2, 2e07d, 2.4f)
                },
                "Kar Çağıran", "Yıldızlı hediye beklemene gerek kalmaz: elinde açtığın her hediye küçük bir şansla kar fırtınası başlatır."),
            new Offer("sack", "quick_hands", 1, UpgradeBranch.Bag, 1, 2,
                StatId.SackCapacity, StatChange.Set, "{0:0} kâğıt", 60f,
                new[]
                {
                    L(1, 550d, 90f), L(1, 9700d, 130f), L(1, 1.6e05d, 180f)
                },
                "Büyük Çuval", "Kâğıt çuvalın daha çok kâğıt alır. Şömineye daha seyrek gidersin, gittiğinde ateş daha çok harlanır."),
            new Offer("magnet", "sack", 1, UpgradeBranch.Bag, 2, 2,
                StatId.TrashSweep, StatChange.Set, "{0:0.#} metre", 0f,
                new[]
                {
                    L(1, 1000d, 1f), L(1, 1.1e05d, 2f), L(2, 1.9e07d, 3f)
                },
                "Kâğıt Mıknatısı", "Bir kâğıt topunu alınca çevresindeki toplar da çuvalına uçar. Her seviyede daha uzaktakileri çeker.",
                "Tek tek"),
            new Offer("stove_time", "sack", 1, UpgradeBranch.Machine, 1, 3,
                StatId.StoveSeconds, StatChange.Multiply, "x{0:0.##} yanma süresi", 1f,
                new[]
                {
                    L(1, 1400d, 1.5f), L(1, 2.3e05d, 2f)
                },
                "Uzun Yanan Şömine", "Her kâğıt şöminede daha uzun yanar ve şömine daha uzun süre harlı kalabilir: 4 dakikadan 6'ya, sonra 8'e."),
            new Offer("bellows", "stove_time", 1, UpgradeBranch.Machine, 2, 3,
                StatId.StovePower, StatChange.Multiply, "x{0:0.##} şömine gücü", 1f,
                new[]
                {
                    L(1, 55000d, 1.5f), L(2, 2.5e07d, 2f)
                },
                "Körük", "Şömine harlıyken öğütücü daha çok Neşe verir: 1,5 kat yerine 1,75 kat, sonra 2 kat."),
            new Offer("lucky", "gold_chance", 1, UpgradeBranch.Bag, -4, 0,
                StatId.LuckyChance, StatChange.Add, "%{0:0.#} şans", 0f,
                new[]
                {
                    L(1, 1100d, 5f), L(1, 46000d, 10f), L(2, 1.9e07d, 16f), L(3, 2.6e09d, 23f), L(4, 5.1e10d, 30f)
                },
                "Şanslı Paket", "Elinde açtığın hediyeden bazen iki oyuncak çıkar. İkincisi doğrudan öğütücüye uçar, çantanda yer tutmaz."),
            new Offer("twin", "strength", 1, UpgradeBranch.Hands, 0, 2,
                StatId.TwinChance, StatChange.Add, "%{0:0.#} şans", 0f,
                new[]
                {
                    L(1, 1200d, 6f), L(1, 20000d, 12f), L(2, 1.1e07d, 18f), L(3, 4.3e09d, 25f), L(4, 2.8e10d, 33f)
                },
                "Çift El", "Elinde bir hediyeyi açınca bazen yığındaki en yakın hediye de kendiliğinden açılır."),
            new Offer("giant_power", "hold", 1, UpgradeBranch.Hands, -1, 2,
                StatId.GiantPower, StatChange.Multiply, "x{0:0.##} Dev Hediye gücü", 1f,
                new[]
                {
                    L(1, 660d, 2f), L(1, 34000d, 3f), L(2, 1.7e07d, 5f), L(3, 1.5e09d, 8f)
                },
                "Dev Makas", "Katın sonundaki Dev Hediye'ye vurduğun her darbe kat kat güçlenir; dev kurdeleyi daha çabuk kesersin."),
            new Offer("auto_feed", "load_bonus", 1, UpgradeBranch.Machine, 4, 0,
                StatId.AutoFeed, StatChange.Set, "{0:0.##}", 0f,
                new[]
                {
                    L(1, 5200d, 1f)
                },
                "Otomatik Öğütme", "Öğütücünün yanına gelince çantan kendiliğinden boşalır; tıklamana gerek kalmaz.",
                "Elle", "Kendiliğinden"),
            new Offer("conveyor", "auto_feed", 1, UpgradeBranch.Machine, 5, 0,
                StatId.ConveyorRate, StatChange.Set, "saniyede {0:0.#} oyuncak", 0f,
                new[]
                {
                    L(1, 1.4e05d, 20f), L(2, 2.8e07d, 50f), L(3, 4e09d, 120f), L(4, 7.2e10d, 300f)
                },
                "Konveyör Bant", "Öğütücünün yanına şeker çubuklu bir bant kurulur. Bant çantandaki oyuncakları sen nerede olursan ol öğütücüye taşır."),
            new Offer("sweeper", "elf_value", 1, UpgradeBranch.Elves, 2, -3,
                StatId.SweeperSpeed, StatChange.Set, "x{0:0.##} hız", 0f,
                new[]
                {
                    L(1, 690d, 1f), L(1, 1.6e05d, 1.5f), L(2, 2.9e07d, 2.2f)
                },
                "Çöpçü Elf", "Kırmızı önlüklü bir elf yerdeki kâğıtları toplar ve şömineye atar. Şömine sen uğraşmadan harlı kalır.")
        };

        /// <summary>Floor from which the level is for sale, its price, and the value it brings.</summary>
        private static Level L(int floor, double cost, float value) => new Level(floor, cost, value);
    }
}
