using System;
using Noel.Gameplay;
using UnityEditor;
using UnityEngine;
using static Noel.Editor.SetupUtility;
using Object = UnityEngine.Object;

namespace Noel.Editor
{
    /// <summary>
    /// The numbers and texts of the things that make the hall lively: the cards of the chest, the wishes of the
    /// elves, the shelf, the floor events and the giant gift. Build Extras writes them over the assets, so
    /// this is the place to change them.
    /// </summary>
    internal static class ExtrasData
    {
        private const string DataFolder = "Assets/_Project/Data";
        private const string BoostFolder = DataFolder + "/Boosts";
        private const string RequestFolder = DataFolder + "/Requests";
        private const string EventFolder = DataFolder + "/Events";

        internal sealed class Card
        {
            public string Id;
            public float Seconds;
            public int Gifts;
            public (StatId Stat, StatChange Change, float Value)[] Changes = Array.Empty<(StatId, StatChange, float)>();
            public bool Storm;
            public float Toys;
            public StatId? Need;

            // Changes of the stat Scaled grow with the stat Power.
            public StatId? Power;
            public StatId Scaled;
            public string Picture = "Cookie";
            public Color32 Color = new Color32(0x9A, 0x20, 0x24, 0xFF);
        }

        // The cards of the key chest, which is gone; their boosts are deleted.
        private static readonly string[] OldCards = { "golden", "frenzy", "blast", "storm", "grinder", "strength", "combo", "dust", "purse" };

        // Not on a card: it comes with the event of the boiler room.
        private static readonly Card Boiler = new Card
        {
            Id = "boiler", Seconds = 40f,
            Changes = new[] { (StatId.GrinderSeconds, StatChange.Multiply, 0.5f), (StatId.GrinderPower, StatChange.Multiply, 2f) }
        };

        // The end of a floor event: a reward for catching everything, a cost for what was left.
        private static readonly Card EventAll = new Card
        {
            Id = "event_all", Seconds = 60f, Picture = "StarCookie", Color = new Color32(0xC8, 0x8A, 0x1E, 0xFF),
            Changes = new[] { (StatId.ToyValue, StatChange.Multiply, 2f) }
        };

        private static readonly Card EventMiss = new Card
        {
            Id = "event_miss", Seconds = 45f, Color = new Color32(0x4A, 0x4A, 0x58, 0xFF),
            Changes = new[] { (StatId.ToyValue, StatChange.Multiply, 0.7f) }
        };

        private static readonly Card FrostMiss = new Card
        {
            Id = "frost_miss", Seconds = 45f, Picture = "SnowGlobe", Color = new Color32(0x4A, 0x7A, 0xA8, 0xFF),
            Changes = new[] { (StatId.WalkSpeed, StatChange.Multiply, 0.7f), (StatId.GrinderSeconds, StatChange.Multiply, 1.4f) }
        };

        // Not on a card: the paper burning in the stove.
        private static readonly Card StoveHeat = new Card
        {
            Id = "stove", Seconds = 240f, Power = StatId.StovePower, Scaled = StatId.GrinderPower,
            Changes = new[] { (StatId.GrinderSeconds, StatChange.Multiply, 0.75f), (StatId.GrinderPower, StatChange.Multiply, 1.5f) }
        };

        private static readonly (string Id, RequestKind Kind, Vector2Int Amount, int Step, int Floor, StatId? Need, Vector2Int Keys, float Toys)[] Requests =
        {
            // Wishes are rare and take a while: a few minutes of play each, paid like it.
            ("toy", RequestKind.FindToy, new Vector2Int(150, 300), 1, 0, null, new Vector2Int(1, 2), 200f),
            ("combo", RequestKind.ReachCombo, new Vector2Int(50, 120), 5, 0, null, new Vector2Int(1, 2), 200f),
            ("hand", RequestKind.OpenByHand, new Vector2Int(80, 160), 10, 0, null, new Vector2Int(1, 2), 200f),
            ("load", RequestKind.GrindLoad, new Vector2Int(90, 100), 5, 0, null, new Vector2Int(1, 2), 200f),
            ("upgrade", RequestKind.BuyUpgrades, new Vector2Int(2, 4), 1, 0, null, new Vector2Int(1, 2), 200f),
            ("blast", RequestKind.BlastGifts, new Vector2Int(60, 120), 5, 0, StatId.BlastChance, new Vector2Int(1, 2), 260f),
            ("golden", RequestKind.FindGolden, new Vector2Int(4, 8), 1, 0, StatId.GoldenToyChance, new Vector2Int(1, 3), 260f),
            ("locked", RequestKind.OpenLocked, new Vector2Int(3, 5), 1, 2, null, new Vector2Int(3, 4), 350f),
            ("runner", RequestKind.CatchRunners, new Vector2Int(3, 5), 1, 3, null, new Vector2Int(2, 3), 350f)
        };

        internal sealed class Happening
        {
            public string Id;
            public string Floor;
            public float Seconds = 40f;
            public int Count;
            public TargetPath Path;
            public Vector2 Distance = new Vector2(0.6f, 1.1f);
            public Vector2 Height;
            public float Speed;
            public int Hits = 1;
            public float Toys = 8f;
            public int Blast = 12;
            public bool HasBoiler;
            public bool IsFrost;
        }

        internal static readonly Happening[] Events =
        {
            new Happening { Id = "wind", Floor = "1_Attic", Count = 8, Path = TargetPath.Fly, Height = new Vector2(1.2f, 2.1f), Speed = 1.9f, Toys = 25f },
            new Happening { Id = "march", Floor = "2_Workshop", Count = 7, Path = TargetPath.Run, Speed = 2.3f, Toys = 25f },
            new Happening { Id = "frost", Floor = "3_IceCellar", Count = 6, Path = TargetPath.Stand, Hits = 5, Toys = 35f, Blast = 18, IsFrost = true },
            new Happening { Id = "boiler", Floor = "4_BoilerRoom", HasBoiler = true },
            new Happening { Id = "stars", Floor = "5_GroundFloor", Count = 10, Path = TargetPath.Fall, Distance = new Vector2(0.4f, 1.1f),
                Height = new Vector2(0.5f, 0.6f), Speed = 1.2f, Toys = 25f, Blast = 10 }
        };

        // The order on the shelf: one set in every row of five.
        private static readonly string[] ShelfToys =
        {
            "Cookie", "ChocolateCookie", "JamCookie", "SnowflakeCookie", "StarCookie",
            "Ball", "Bell", "Pinecone", "CandyCane", "Wreath",
            "GingerHeart", "Gingerbread", "Pie", "Pudding", "CakeTower",
            "Mug", "HotChocolate", "Candle", "CandleArch", "Fireplace",
            "HandBell", "SilverBell", "Firecracker", "Hat", "SnowGlobe",
            "Snowman", "TallSnowman", "LittleTree", "GingerHouse", "Sleigh",
            "Teddy", "RedTeddy", "Nutcracker", "Train", "WoodenSleigh"
        };

        // What every full row brings, in the order of the rows.
        private static readonly (string Id, (StatId Stat, StatChange Change, float Value)[] Changes)[] ShelfSets =
        {
            ("cookies", new[] { (StatId.BagCapacity, StatChange.Multiply, 1.2f) }),
            ("ornaments", new[] { (StatId.ToyValue, StatChange.Multiply, 1.15f) }),
            ("sweets", new[] { (StatId.ComboSeconds, StatChange.Add, 3f) }),
            ("fireside", new[] { (StatId.GrinderSeconds, StatChange.Multiply, 0.85f) }),
            ("bells", new[] { (StatId.BlastChance, StatChange.Add, 2f) }),
            ("village", new[] { (StatId.StormSeconds, StatChange.Add, 10f) }),
            ("toyshop", new[] { (StatId.GrinderPower, StatChange.Multiply, 1.25f) })
        };

        internal static readonly (string Key, string Text)[] Texts =
        {
            ("hint.shelf_put", "Tıkla, oyuncağı rafa koy"),
            ("hint.book", "Tıkla, koleksiyon defterini aç"),
            ("hint.book_close", "Tıkla, defteri kapat"),
            ("book.title", "Koleksiyon Defteri"),
            ("book.about", "Hediyelerden çıkan her yeni oyuncak bu deftere girer. Karanlık resimler henüz bulunmayanlar.\n\nYeni bulduğun oyuncak rafın yanında bekler: raftaki parlayan yerine bakıp tıkla. Raftaki her oyuncak bütün oyuncakların değerini %1, altın hâli %2 artırır.\n\nBir sayfanın bütün oyuncakları rafa konunca o setin ödülü kalıcı olarak senindir."),
            ("book.previous", "Geri"),
            ("book.next", "İleri"),
            ("book.stamp", "Tamam!"),
            ("book.waiting", "Rafa koy!"),
            ("book.golden", "Altın {0}"),
            ("book.unknown", "???"),
            ("found.new", "Yeni oyuncak!"),
            ("found.golden", "Altın oyuncak!"),
            ("found.name", "{0}: rafa koymayı unutma"),
            ("found.set", "{0}  {1} / {2}"),
            ("hint.shelf_golden", "Tıkla, altın oyuncağı rafa koy"),
            ("shelf.set_done", "Set tamam: {0}! {1}"),
            ("shelf.set.cookies.name", "Kurabiyeler"),
            ("shelf.set.cookies.text", "Çantan %20 büyüdü"),
            ("shelf.set.ornaments.name", "Ağaç Süsleri"),
            ("shelf.set.ornaments.text", "Bütün oyuncaklar %15 daha değerli"),
            ("shelf.set.sweets.name", "Tatlılar"),
            ("shelf.set.sweets.text", "Kombon 3 saniye geç söner"),
            ("shelf.set.fireside.name", "Sıcak Köşe"),
            ("shelf.set.fireside.text", "Öğütücü %15 daha çabuk öğütür"),
            ("shelf.set.bells.name", "Ziller ve Fişekler"),
            ("shelf.set.bells.text", "Hediyelerin patlama şansı +%2"),
            ("shelf.set.village.name", "Kış Köyü"),
            ("shelf.set.village.text", "Kar fırtınası 10 saniye uzun sürer"),
            ("shelf.set.toyshop.name", "Oyuncak Dükkânı"),
            ("shelf.set.toyshop.text", "Öğütücü %25 daha çok Neşe verir"),
            ("boost.stove.name", "Harlı Şömine"),
            ("boost.stove.text", "Şömine harlandı! Öğütücü güçlendi"),
            ("hud.sack", "Çuval"),
            ("hint.trash", "Tıkla, kâğıtları çuvala doldur"),
            ("hint.sack_full", "Çuvalın dolu: şömineye boşalt"),
            ("hint.stove", "Tıkla, çuvalı şömineye boşalt"),
            ("hint.stove_empty", "Şömine kâğıt bekliyor: yerdeki kâğıtları çuvala topla"),
            ("trash.messy", "Yer kâğıt doldu, yavaşladın!"),
            ("trash.sack_full", "Çuval dolu: şömineye boşalt"),
            ("trash.sack_empty", "Çuval boş: kâğıt topla"),
            ("boost.boiler.name", "Kızgın Kazan"),
            ("boost.event_all.name", "Kusursuz Av"),
            ("boost.event_all.text", "Hepsini yakaladın! 60 saniye oyuncaklar 2 kat değerli"),
            ("boost.event_miss.name", "Kaçan Fırsat"),
            ("boost.event_miss.text", "Kaçırdın! 45 saniye oyuncaklar %30 az değerli"),
            ("boost.frost_miss.name", "Donmuş Salon"),
            ("boost.frost_miss.text", "Buzlar kaldı! 45 saniye yavaş yürür, yavaş öğütürsün"),
            ("event.live", "{0}:  {1} / {2} yakalandı  ·  {3} sn"),
            ("event.live_time", "{0}  ·  {1} sn"),
            ("event.result_all", "Kusursuz!"),
            ("event.result", "Olay bitti"),
            ("event.result_count", "{0} / {1} yakalandı"),
            ("event.result_line", "{0} / {1} yakalandı. {2}"),
            ("event.result_joy", "+{0} Neşe"),
            ("giant.fell", "Dev Hediye geliyor!"),
            ("giant.opened", "Dev Hediye açıldı! Baca açık"),
            ("hint.giant", "Tıkla, Dev Hediye'nin kâğıdını yırt"),
            ("hint.giant_hold", "Basılı tut, Dev Hediye'nin kâğıdını yırt"),
            ("request.title", "Elf İstekleri"),
            ("request.progress", "{0} / {1}"),
            ("request.keys", "{0} anahtar"),
            ("request.joy", "{0} Neşe"),
            ("request.take", "Tamam! Ödülü al"),
            ("request.ready", "Ödülün panoda"),
            ("request.done", "Elf isteği tamam! Ödül panoda"),
            ("hint.request", "Tıkla, ödülünü al"),
            ("request.toy", "{1} bul"),
            ("request.combo", "{0} kombo yap"),
            ("request.hand", "Elinle {0} hediye aç"),
            ("request.load", "Tek seferde {0} oyuncak öğüt"),
            ("request.upgrade", "{0} geliştirme al"),
            ("request.blast", "{0} hediye patlat"),
            ("request.golden", "{0} altın oyuncak çıkar"),
            ("request.locked", "{0} kilitli hediye aç"),
            ("request.runner", "{0} kaçan hediye yakala"),
            ("shelf.title", "Oyuncak Rafı"),
            ("shelf.count", "{0} / {1} oyuncak, {2} altın: hepsi +%{3} Neşe"),
            ("shelf.new", "Yeni oyuncak: {0}! Rafa koy"),
            ("shelf.golden", "Altın {0}! Rafa koy"),
            ("event.wind.name", "Uçan Hediyeler"),
            ("event.wind.start", "Rüzgâr! Uçan hediyeleri yakala: yığına çarpıp patlarlar"),
            ("event.march.name", "Kaçak Askerler"),
            ("event.march.start", "Askerler kaçıyor! Yakaladığın asker yığına dalıp patlar"),
            ("event.frost.name", "Buz Blokları"),
            ("event.frost.start", "Her yer dondu! Kırdığın buz yığına düşüp hediyeleri patlatır"),
            ("event.boiler.name", "Kızgın Kazan"),
            ("event.boiler.start", "Kazan taşıyor! Öğütücü iki kat"),
            ("event.stars.name", "Yıldız Yağmuru"),
            ("event.stars.start", "Yıldız yağmuru! Topladığın yıldız yığına düşüp patlar"),
            ("hint.target_catch", "Tıkla, yakala!"),
            ("hint.target_break", "Tıkla, buzu kır"),
            ("hatch.unlocked", "Bütün hediyeler açıldı! Geri çekil, Dev Hediye geliyor"),
            ("hatch.covered", "Geri çekil: Dev Hediye buraya düşecek")
        };

        public static void Write()
        {
            CreateFolder(BoostFolder);
            CreateFolder(RequestFolder);
            CreateFolder(EventFolder);

            var requests = new Object[Requests.Length];
            for (int i = 0; i < Requests.Length; i++)
                requests[i] = WriteRequest(i);
            Edit(Load<RequestConfig>(DataFolder + "/RequestConfig.asset"), config => SetArray(config.FindProperty("_requests"), requests));

            var toys = new Object[ShelfToys.Length];
            for (int i = 0; i < toys.Length; i++)
                toys[i] = LoadToy(ShelfToys[i]);
            Edit(Load<ShelfConfig>(DataFolder + "/ShelfConfig.asset"), config =>
            {
                SetArray(config.FindProperty("_toys"), toys);
                config.FindProperty("_setSize").intValue = 5;
                SerializedProperty sets = config.FindProperty("_sets");
                sets.arraySize = ShelfSets.Length;
                for (int i = 0; i < ShelfSets.Length; i++)
                {
                    SerializedProperty set = sets.GetArrayElementAtIndex(i);
                    set.FindPropertyRelative("Id").stringValue = ShelfSets[i].Id;
                    SerializedProperty changes = set.FindPropertyRelative("Changes");
                    changes.arraySize = ShelfSets[i].Changes.Length;
                    for (int j = 0; j < ShelfSets[i].Changes.Length; j++)
                    {
                        SerializedProperty change = changes.GetArrayElementAtIndex(j);
                        change.FindPropertyRelative("Stat").intValue = (int)ShelfSets[i].Changes[j].Stat;
                        change.FindPropertyRelative("Change").intValue = (int)ShelfSets[i].Changes[j].Change;
                        change.FindPropertyRelative("Value").floatValue = ShelfSets[i].Changes[j].Value;
                    }
                }
            });
            Load<GiantGiftConfig>(DataFolder + "/GiantGiftConfig.asset");
        }

        /// <summary>The targets have to exist already.</summary>
        public static void WriteEvent(Happening happening, EventTarget target)
        {
            BoostDefinition boost = happening.HasBoiler ? Write(Boiler) : null;
            FloorEventDefinition definition = LoadEvent(happening.Id);
            Edit(definition, asset =>
            {
                asset.FindProperty("_id").stringValue = happening.Id;
                asset.FindProperty("_seconds").floatValue = happening.Seconds;
                asset.FindProperty("_target").objectReferenceValue = target;
                asset.FindProperty("_count").intValue = happening.Count;
                asset.FindProperty("_path").intValue = (int)happening.Path;
                asset.FindProperty("_distance").vector2Value = happening.Distance;
                asset.FindProperty("_height").vector2Value = happening.Height;
                asset.FindProperty("_speed").floatValue = happening.Speed;
                asset.FindProperty("_hits").intValue = happening.Hits;
                asset.FindProperty("_toysWorth").floatValue = happening.Toys;
                asset.FindProperty("_blastCount").intValue = happening.Blast;
                asset.FindProperty("_boost").objectReferenceValue = boost;
                asset.FindProperty("_allBoost").objectReferenceValue = happening.HasBoiler ? null : Write(EventAll);
                asset.FindProperty("_missBoost").objectReferenceValue = happening.HasBoiler ? null : Write(happening.IsFrost ? FrostMiss : EventMiss);
            });
            Edit(AssetDatabase.LoadAssetAtPath<FloorConfig>($"{DataFolder}/Floors/{happening.Floor}.asset"),
                floor => floor.FindProperty("_event").objectReferenceValue = definition);
        }

        public static BoostDefinition WriteStove() => Write(StoveHeat);

        public static void DeleteCards()
        {
            foreach (string id in OldCards)
                AssetDatabase.DeleteAsset($"{BoostFolder}/{NameOf(id)}.asset");
        }

        public static FloorEventDefinition LoadEvent(string id) => Load<FloorEventDefinition>($"{EventFolder}/{NameOf(id)}.asset");

        public static ToyType LoadToy(string name)
        {
            var toy = AssetDatabase.LoadAssetAtPath<ToyType>($"{DataFolder}/Toys/{name}.asset");
            return toy != null ? toy : throw new ArgumentException($"There is no toy {name}.");
        }

        public static T Load<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
                return asset;

            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static BoostDefinition LoadBoost(string id) => Load<BoostDefinition>($"{BoostFolder}/{NameOf(id)}.asset");

        private static BoostDefinition Write(Card card)
        {
            BoostDefinition boost = LoadBoost(card.Id);
            Edit(boost, asset =>
            {
                asset.FindProperty("_id").stringValue = card.Id;
                asset.FindProperty("_seconds").floatValue = card.Seconds;
                asset.FindProperty("_gifts").intValue = card.Gifts;
                asset.FindProperty("_startsSnowstorm").boolValue = card.Storm;
                asset.FindProperty("_toysWorth").floatValue = card.Toys;
                asset.FindProperty("_hasNeed").boolValue = card.Need.HasValue;
                asset.FindProperty("_need").intValue = (int)(card.Need ?? StatId.StrokePower);
                asset.FindProperty("_hasPower").boolValue = card.Power.HasValue;
                asset.FindProperty("_power").intValue = (int)(card.Power ?? StatId.StrokePower);
                asset.FindProperty("_picture").objectReferenceValue = LoadToy(card.Picture);
                asset.FindProperty("_color").colorValue = card.Color;
                SerializedProperty changes = asset.FindProperty("_changes");
                changes.arraySize = card.Changes.Length;
                for (int i = 0; i < card.Changes.Length; i++)
                {
                    SerializedProperty change = changes.GetArrayElementAtIndex(i);
                    change.FindPropertyRelative("Stat").intValue = (int)card.Changes[i].Stat;
                    change.FindPropertyRelative("Change").intValue = (int)card.Changes[i].Change;
                    change.FindPropertyRelative("Value").floatValue = card.Changes[i].Value;
                    change.FindPropertyRelative("IsScaled").boolValue = card.Power.HasValue && card.Changes[i].Stat == card.Scaled;
                }
            });
            return boost;
        }

        private static RequestDefinition WriteRequest(int index)
        {
            var request = Requests[index];
            var definition = Load<RequestDefinition>($"{RequestFolder}/{NameOf(request.Id)}.asset");
            Edit(definition, asset =>
            {
                asset.FindProperty("_id").stringValue = request.Id;
                asset.FindProperty("_kind").intValue = (int)request.Kind;
                asset.FindProperty("_amount").vector2IntValue = request.Amount;
                asset.FindProperty("_step").intValue = request.Step;
                asset.FindProperty("_firstFloor").intValue = request.Floor;
                asset.FindProperty("_hasNeed").boolValue = request.Need.HasValue;
                asset.FindProperty("_need").intValue = (int)(request.Need ?? StatId.StrokePower);
                asset.FindProperty("_keys").vector2IntValue = request.Keys;
                asset.FindProperty("_toysWorth").floatValue = request.Toys;
            });
            return definition;
        }

        private static void Edit(Object asset, Action<SerializedObject> change)
        {
            var serialized = new SerializedObject(asset);
            change(serialized);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static string NameOf(string id) => char.ToUpperInvariant(id[0]) + id.Substring(1);
    }
}
