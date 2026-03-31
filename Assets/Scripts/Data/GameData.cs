using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace RandomTD.Data
{
    // ─── World / Map ─────────────────────────────────────────────────────────────
    public static class GameData
    {
        public const float WORLD_WIDTH = 780f;
        public const float WORLD_HEIGHT = 580f;

        public static readonly Vector2[] PATH_WAYPOINTS = {
            new(-20f,  70f),
            new(700f,  70f),
            new(700f, 220f),
            new( 80f, 220f),
            new( 80f, 370f),
            new(700f, 370f),
            new(780f, 370f),
        };

        public static readonly int GOAL_SEGMENT = PATH_WAYPOINTS.Length - 1;

        static readonly float[] GridCols = { 140, 250, 360, 470, 580, 690 };
        static readonly float[] GridRows = { 145, 295, 445 };

        public static readonly SlotPosition[] SLOT_POSITIONS = BuildSlotPositions();

        static SlotPosition[] BuildSlotPositions()
        {
            var list = new List<SlotPosition>();
            for (int r = 0; r < GridRows.Length; r++)
                for (int c = 0; c < GridCols.Length; c++)
                    list.Add(new SlotPosition(GridCols[c], GridRows[r], r, c));
            return list.ToArray();
        }

        // ─── Difficulty ──────────────────────────────────────────────────────────
        public static readonly Dictionary<string, DifficultyDef> DIFFICULTIES = new Dictionary<string, DifficultyDef>()
        {
            ["normal"] = new DifficultyDef("normal", "Normal", 20, 1.0f, 1.0f, 1.0f, 150, new Color32(90, 224, 122, 255)),
            ["hard"]   = new DifficultyDef("hard",   "Hard",   15, 1.35f, 1.08f, 1.15f, 160, new Color32(255, 153, 68, 255)),
            ["hell"]   = new DifficultyDef("hell",   "Hell",   10, 1.7f, 1.15f, 1.35f, 180, new Color32(255, 68, 85, 255)),
        };

        // ─── Speed ──────────────────────────────────────────────────────────────
        public static readonly float[] SPEED_OPTIONS = { 1f, 2f, 3f };

        // ─── Grade system ────────────────────────────────────────────────────────
        public static readonly Dictionary<string, GradeDef> GRADES = new Dictionary<string, GradeDef>()
        {
            ["normal"]    = new GradeDef(0, "Normal",    HexColor("#aab0bc"), HexColor("#1a1d24"), HexColor("#555c68")),
            ["rare"]      = new GradeDef(1, "Rare",      HexColor("#5ae07a"), HexColor("#0a1e12"), HexColor("#2a8a44")),
            ["heroic"]    = new GradeDef(2, "Heroic",    HexColor("#4da8ff"), HexColor("#0a1428"), HexColor("#2266bb")),
            ["legendary"] = new GradeDef(3, "Legendary", HexColor("#c77dff"), HexColor("#1a0a28"), HexColor("#7733cc")),
            ["mythic"]    = new GradeDef(4, "Mythic",    HexColor("#ffd54f"), HexColor("#221a04"), HexColor("#aa8822")),
        };

        public static readonly string[] GRADE_ORDER = { "normal", "rare", "heroic", "legendary", "mythic" };

        // ─── Projectile types ────────────────────────────────────────────────────
        public const string PT_MELEE     = "melee";
        public const string PT_ARROW     = "arrow";
        public const string PT_BULLET    = "bullet";
        public const string PT_MAGIC     = "magic";
        public const string PT_BOMB      = "bomb";
        public const string PT_LIGHTNING = "lightning";
        public const string PT_BEAM      = "beam";
        public const string PT_ROCKET    = "rocket";

        // ─── Unit definitions ────────────────────────────────────────────────────
        public static readonly Dictionary<string, UnitDef> UNIT_DEFS = new Dictionary<string, UnitDef>()
        {
            // Normal (5)
            ["bandit"]    = new UnitDef("bandit",    "Bandit",       "normal", HexColor("#c9a86a"), 8,  1.0f,  140, 460, PT_MELEE),
            ["water"]     = new UnitDef("water",     "Water Spirit", "normal", HexColor("#5ec4e8"), 6,  1.2f,  160, 500, PT_MAGIC)   { slowPct = 0.12f, slowDuration = 1.0f },
            ["barbarian"] = new UnitDef("barbarian", "Barbarian",    "normal", HexColor("#d47755"), 10, 0.85f, 120, 420, PT_MELEE),
            ["thrower"]   = new UnitDef("thrower",   "Thrower",      "normal", HexColor("#e8c44a"), 7,  1.3f,  180, 540, PT_BOMB)    { splashRadius = 30, splashFactor = 0.3f },
            ["bowman"]    = new UnitDef("bowman",    "Bowman",       "normal", HexColor("#7ac7ff"), 7,  1.5f,  220, 700, PT_ARROW),
            // Rare (5)
            ["demon"]     = new UnitDef("demon",     "Demon",        "rare", HexColor("#e05555"), 15, 1.1f,  150, 480, PT_MELEE),
            ["sandman"]   = new UnitDef("sandman",   "Sandman",      "rare", HexColor("#d4a843"), 12, 1.0f,  170, 500, PT_MAGIC)   { slowPct = 0.20f, slowDuration = 1.4f },
            ["paladin"]   = new UnitDef("paladin",   "Paladin",      "rare", HexColor("#f0d56c"), 14, 0.95f, 140, 460, PT_BEAM),
            ["shockbot"]  = new UnitDef("shockbot",  "ShockBot",     "rare", HexColor("#48c4e0"), 10, 1.4f,  190, 600, PT_LIGHTNING) { chainCount = 1, chainRange = 80, chainFactor = 0.35f },
            ["ranger"]    = new UnitDef("ranger",    "Ranger",       "rare", HexColor("#6abe6a"), 13, 1.5f,  250, 740, PT_ARROW)    { critChance = 0.12f, critMult = 1.8f },
            // Heroic (5)
            ["wolfman"]   = new UnitDef("wolfman",   "Wolfman",      "heroic", HexColor("#8899bb"), 22, 1.3f,  155, 520, PT_MELEE)   { critChance = 0.18f, critMult = 2.0f },
            ["eagle"]     = new UnitDef("eagle",     "Eagle Lord",   "heroic", HexColor("#cc9944"), 18, 1.2f,  200, 560, PT_ARROW)   { aura = new AuraDef(160, 1f, 1.12f) },
            ["hunter"]    = new UnitDef("hunter",    "Hunter",       "heroic", HexColor("#77aa55"), 28, 0.75f, 280, 850, PT_BULLET)  { critChance = 0.15f, critMult = 2.2f },
            ["tree"]      = new UnitDef("tree",      "Tree",         "heroic", HexColor("#4db84d"), 14, 1.0f,  180, 480, PT_MAGIC)   { slowPct = 0.28f, slowDuration = 2.0f, splashRadius = 40, splashFactor = 0.4f },
            ["elecbot"]   = new UnitDef("elecbot",   "ElecBot",      "heroic", HexColor("#44bbff"), 16, 1.6f,  200, 640, PT_LIGHTNING) { chainCount = 2, chainRange = 95, chainFactor = 0.42f, stunChance = 0.15f, stunDuration = 0.6f },
            // Legendary (4)
            ["sheriff"]    = new UnitDef("sheriff",    "Sheriff",      "legendary", HexColor("#cc7733"), 35, 1.4f,  240, 680, PT_BULLET) { critChance = 0.20f, critMult = 2.5f },
            ["storm"]      = new UnitDef("storm",      "Storm Giant",  "legendary", HexColor("#5588dd"), 30, 1.1f,  220, 560, PT_LIGHTNING) { splashRadius = 55, splashFactor = 0.65f, chainCount = 1, chainRange = 100, chainFactor = 0.4f },
            ["tiger"]      = new UnitDef("tiger",      "Tiger Master", "legendary", HexColor("#ee9944"), 26, 1.3f,  200, 600, PT_MAGIC) { aura = new AuraDef(200, 1.15f, 1.10f) },
            ["warmachine"] = new UnitDef("warmachine", "War Machine",  "legendary", HexColor("#8877aa"), 40, 0.9f,  165, 500, PT_BOMB) { splashRadius = 45, splashFactor = 0.5f, stunChance = 0.25f, stunDuration = 0.8f },
            // Mythic (4)
            ["lancelot"]  = new UnitDef("lancelot",  "Lancelot",   "mythic", HexColor("#ffcc44"), 55, 1.6f,  170, 550, PT_MELEE) { critChance = 0.22f, critMult = 2.8f },
            ["catmage"]   = new UnitDef("catmage",   "Cat Mage",   "mythic", HexColor("#dd88ff"), 38, 1.3f,  260, 620, PT_MAGIC) { splashRadius = 65, splashFactor = 0.7f, chainCount = 2, chainRange = 110, chainFactor = 0.45f },
            ["frogprince"]= new UnitDef("frogprince", "Frog Prince","mythic", HexColor("#66dd66"), 45, 1.4f, 230, 600, PT_MAGIC) { slowPct = 0.35f, slowDuration = 2.5f, aura = new AuraDef(220, 1.18f, 1.12f) },
            ["rocketchu"] = new UnitDef("rocketchu", "Rocketchu",  "mythic", HexColor("#ff8844"), 50, 1.8f,  200, 780, PT_ROCKET) { multishot = 1, critChance = 0.18f, critMult = 2.4f },
        };

        public static readonly Dictionary<string, List<string>> UNITS_BY_GRADE = BuildUnitsByGrade();

        static Dictionary<string, List<string>> BuildUnitsByGrade()
        {
            var dict = new Dictionary<string, List<string>>();
            foreach (var kv in UNIT_DEFS)
            {
                if (!dict.ContainsKey(kv.Value.grade))
                    dict[kv.Value.grade] = new List<string>();
                dict[kv.Value.grade].Add(kv.Key);
            }
            return dict;
        }

        // ─── Summon system ───────────────────────────────────────────────────────
        public const int SUMMON_COST = 30;

        public static readonly SummonProbRow[] SUMMON_PROB_TABLE = {
            new SummonProbRow(0, 0,   new float[]{ 70, 20, 8.0f, 1.8f, 0.2f }),
            new SummonProbRow(1, 60,  new float[]{ 60, 26, 11.0f, 2.6f, 0.4f }),
            new SummonProbRow(2, 120, new float[]{ 50, 30, 15.0f, 4.0f, 1.0f }),
            new SummonProbRow(3, 200, new float[]{ 40, 32, 19.0f, 7.0f, 2.0f }),
            new SummonProbRow(4, 350, new float[]{ 28, 33, 24.0f, 11.0f, 4.0f }),
            new SummonProbRow(5, 600, new float[]{ 18, 30, 28.0f, 16.0f, 8.0f }),
        };

        // ─── Level-up ────────────────────────────────────────────────────────────
        public static readonly int[] LEVEL_UP_COSTS = { 0, 20, 35, 55, 80, 120, 180, 260, 360, 500 };
        public const int MAX_UNIT_LEVEL = 10;

        public static float LevelMultiplier(int level) => 1f + (level - 1) * 0.15f;

        // ─── Enemy definitions ───────────────────────────────────────────────────
        public static readonly Dictionary<string, EnemyDef> ENEMIES = new Dictionary<string, EnemyDef>()
        {
            ["slime"]        = new EnemyDef("Slime",         HexColor("#87e17b"), 30,   42, 3,  12, "slime"),
            ["knightSlime"]  = new EnemyDef("Knight Slime",  HexColor("#5cc95c"), 50,   48, 4,  13, "slime"),
            ["goblin"]       = new EnemyDef("Goblin",        HexColor("#c7db72"), 75,   55, 5,  14, "goblin"),
            ["armorGoblin"]  = new EnemyDef("Armor Goblin",  HexColor("#a0b858"), 110,  50, 6,  15, "goblin"),
            ["knightGoblin"] = new EnemyDef("Knight Goblin", HexColor("#88a040"), 160,  52, 7,  15, "goblin"),
            ["skeleton"]     = new EnemyDef("Skeleton",      HexColor("#d0d8e8"), 220,  58, 8,  14, "skeleton"),
            ["shieldSkel"]   = new EnemyDef("Shield Skel",   HexColor("#b0b8c8"), 320,  50, 9,  16, "skeleton"),
            ["knightSkel"]   = new EnemyDef("Knight Skel",   HexColor("#9098a8"), 450,  55, 10, 16, "skeleton"),
        };

        public static readonly WaveEnemyRange[] WAVE_ENEMY_MAP = {
            new WaveEnemyRange(1,  9,  "slime"),
            new WaveEnemyRange(11, 19, "knightSlime"),
            new WaveEnemyRange(21, 29, "goblin"),
            new WaveEnemyRange(31, 39, "armorGoblin"),
            new WaveEnemyRange(41, 49, "knightGoblin"),
            new WaveEnemyRange(51, 59, "skeleton"),
            new WaveEnemyRange(61, 69, "shieldSkel"),
            new WaveEnemyRange(71, 79, "knightSkel"),
        };

        public static readonly Dictionary<string, EnemyDef> BOSSES = new Dictionary<string, EnemyDef>()
        {
            ["slimeKing"]   = new EnemyDef("Slime King",   HexColor("#44cc44"), 600,   28, 40,  26, "slime"),
            ["armorSlime"]  = new EnemyDef("Armor Slime",  HexColor("#33aa55"), 1200,  30, 55,  28, "slime"),
            ["troll"]       = new EnemyDef("Troll",        HexColor("#88aa44"), 2000,  26, 70,  30, "troll"),
            ["tripleTroll"] = new EnemyDef("Triple Troll", HexColor("#668833"), 3200,  28, 90,  32, "troll"),
            ["trollKing"]   = new EnemyDef("Troll King",   HexColor("#446622"), 4000,  25, 120, 34, "troll"),
            ["giantSkel"]   = new EnemyDef("Giant Skel",   HexColor("#a0a8c0"), 5500,  30, 160, 32, "skeleton"),
            ["skelGeneral"] = new EnemyDef("Skel General", HexColor("#8890a8"), 7500,  32, 200, 34, "skeleton"),
            ["skelKing"]    = new EnemyDef("Skel King",    HexColor("#687088"), 10000, 28, 300, 36, "skeleton"),
        };

        public static readonly Dictionary<int, string> WAVE_BOSS_MAP = new Dictionary<int, string>()
        {
            [10] = "slimeKing",   [20] = "armorSlime",
            [30] = "troll",       [40] = "tripleTroll",
            [50] = "trollKing",   [60] = "giantSkel",
            [70] = "skelGeneral", [80] = "skelKing",
        };

        public const int MAX_WAVE = 80;

        // ─── Combo ───────────────────────────────────────────────────────────────
        public static readonly ComboThreshold[] COMBO_THRESHOLDS = {
            new ComboThreshold(5,  "Combo!",        3,  HexColor("#88ccff")),
            new ComboThreshold(15, "Double Kill!",  8,  HexColor("#44ddff")),
            new ComboThreshold(30, "Triple Kill!",  15, HexColor("#ffcc44")),
            new ComboThreshold(50, "Insane Kill!",  25, HexColor("#ff8844")),
            new ComboThreshold(80, "Legendary Kill!",40, HexColor("#ff44ff")),
        };

        // ─── Utility ─────────────────────────────────────────────────────────────
        public static Color HexColor(string hex)
        {
            if (!ColorUtility.TryParseHtmlString(hex, out Color c))
                Debug.LogWarning($"[GameData] HexColor parse failed: '{hex}'");
            return c;
        }

        public static TValue DictGet<TKey, TValue>(Dictionary<TKey, TValue> dict, TKey key, TValue fallback = default)
        {
            return dict.TryGetValue(key, out TValue val) ? val : fallback;
        }
    }

    // ─── Data Structures ─────────────────────────────────────────────────────────

    public struct SlotPosition
    {
        public float x, y;
        public int row, col;
        public SlotPosition(float x, float y, int row, int col) { this.x = x; this.y = y; this.row = row; this.col = col; }
        public Vector2 ToVector2() => new(x, y);
    }

    public class DifficultyDef
    {
        public string id, name;
        public int life, startGold;
        public float enemyHpMult, enemySpeedMult, goldMult;
        public Color color;

        public DifficultyDef(string id, string name, int life, float hpMult, float spdMult, float goldMult, int startGold, Color color)
        {
            this.id = id; this.name = name; this.life = life;
            enemyHpMult = hpMult; enemySpeedMult = spdMult; this.goldMult = goldMult;
            this.startGold = startGold; this.color = color;
        }
    }

    public class GradeDef
    {
        public int rank;
        public string name;
        public Color color, bgColor, borderColor;

        public GradeDef(int rank, string name, Color color, Color bg, Color border)
        {
            this.rank = rank; this.name = name; this.color = color; bgColor = bg; borderColor = border;
        }
    }

    public class UnitDef
    {
        public string id, name, grade, projectileType;
        public Color color;
        public float damage, fireRate, range, projectileSpeed;
        public float splashRadius, splashFactor;
        public float slowPct, slowDuration;
        public int chainCount;
        public float chainRange, chainFactor;
        public float critChance, critMult;
        public float stunChance, stunDuration;
        public int multishot;
        public AuraDef aura;

        public UnitDef(string id, string name, string grade, Color color,
            float damage, float fireRate, float range, float projSpeed, string projType)
        {
            this.id = id; this.name = name; this.grade = grade; this.color = color;
            this.damage = damage; this.fireRate = fireRate; this.range = range;
            projectileSpeed = projSpeed; projectileType = projType;
            critMult = 2f;
        }
    }

    public class AuraDef
    {
        public float range, damageMult, rateMult;
        public AuraDef(float range, float dmgMult, float rateMult)
        {
            this.range = range; damageMult = dmgMult; this.rateMult = rateMult;
        }
    }

    public class EnemyDef
    {
        public string name, shape;
        public Color color;
        public int hp, speed, reward, radius;

        public EnemyDef(string name, Color color, int hp, int speed, int reward, int radius, string shape)
        {
            this.name = name; this.color = color; this.hp = hp; this.speed = speed;
            this.reward = reward; this.radius = radius; this.shape = shape;
        }
    }

    public struct WaveEnemyRange
    {
        public int from, to;
        public string type;
        public WaveEnemyRange(int from, int to, string type) { this.from = from; this.to = to; this.type = type; }
    }

    public struct SummonProbRow
    {
        public int level, cost;
        public float[] probs;
        public SummonProbRow(int level, int cost, float[] probs) { this.level = level; this.cost = cost; this.probs = probs; }
    }

    public struct ComboThreshold
    {
        public int kills, goldBonus;
        public string label;
        public Color color;
        public ComboThreshold(int kills, string label, int bonus, Color color)
        {
            this.kills = kills; this.label = label; goldBonus = bonus; this.color = color;
        }
    }
}
