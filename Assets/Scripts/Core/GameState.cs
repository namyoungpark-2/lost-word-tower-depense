using UnityEngine;
using System.Collections.Generic;
using RandomTD.Data;

namespace RandomTD.Core
{
    public class TowerInstance
    {
        public string id;
        public int level = 1;
        public float cooldown;

        public TowerInstance(string id, int level = 1, float cooldown = 0f)
        {
            this.id = id; this.level = level; this.cooldown = cooldown;
        }

        public TowerInstance Clone() => new(id, level, cooldown);
    }

    public class EnemyInstance
    {
        public int uid;
        public string name, shape;
        public Color color;
        public float maxHp, hp, traveled, x, y, speed;
        public int reward, radius;
        public float slowTimer, slowPct, hitFlash;
        public bool boss, dead;

        public EnemyInstance Clone() => (EnemyInstance)MemberwiseClone();
    }

    public class ProjectileInstance
    {
        public int id;
        public float x, y, damage, speed;
        public int targetId;
        public string defId;
        public Color color;
        public bool critRoll;

        public ProjectileInstance Clone() => (ProjectileInstance)MemberwiseClone();
    }

    public class ChainInstance
    {
        public int id;
        public float x1, y1, x2, y2, ttl, maxTtl;
        public Color color;
    }

    public class FloatText
    {
        public int id;
        public float x, y, startY, ttl;
        public string text;
        public Color color;
        public float size;
    }

    public class ImpactEffect
    {
        public int id;
        public float x, y, ttl, maxTtl, radius;
        public string type; // hit, crit, splash, kill, bossKill, summon, merge
        public Color color;
        public bool lottieEffect;
    }

    public class TowerAttackFrame
    {
        public int id;
        public int slotIndex;
        public string defId;
        public float ttl, maxTtl;
    }

    public struct BuffData
    {
        public float damage, rate;
        public BuffData(float d, float r) { damage = d; rate = r; }
    }

    public class SpawnSpec
    {
        public bool boss;
        public string bossKey;
    }

    public class GameState
    {
        public string difficulty = "normal";
        public int wave = 1;
        public float gold;
        public int life, maxLife;
        public int kills;
        public float totalDamage;
        public int summonProbLevel;

        public TowerInstance[] slots;
        public int? selectedIndex;
        public bool autoSummon;
        public float autoSummonTimer;

        public List<EnemyInstance> enemies = new List<EnemyInstance>();
        public List<ProjectileInstance> projectiles = new List<ProjectileInstance>();
        public List<ChainInstance> chains = new List<ChainInstance>();
        public List<FloatText> floats = new List<FloatText>();
        public List<ImpactEffect> impacts = new List<ImpactEffect>();
        public List<TowerAttackFrame> towerAttackFrames = new List<TowerAttackFrame>();

        public int lastEnemyId;
        public int lastGenId;
        public HashSet<string> discovered = new HashSet<string>();
        public List<string> logs = new List<string>();

        public bool paused, gameOver;
        public string victoryText = "";
        public string phase = "prepare"; // prepare, battle, ended
        public float countdown = 5f;
        public List<SpawnSpec> spawnQueue = new List<SpawnSpec>();
        public float spawnTimer;

        public BuffData[] buffs;

        public float speedMultiplier = 1f;
        public int waveKills;
        public int comboCount;
        public float comboTimer;
        public int bestCombo;
        public int totalMerges, totalSummons;
        public bool bossWarning;
        public float bossWarningTimer;
        public float elapsedTime;

        public int NextId() => ++lastGenId;

        public void AddLog(string text)
        {
            logs.Insert(0, text);
            if (logs.Count > 14) logs.RemoveRange(14, logs.Count - 14);
        }

        public void AddFloat(float fx, float fy, string text, Color color, float size = 16f)
        {
            floats.Add(new FloatText
            {
                id = NextId(), x = fx, y = fy, startY = fy,
                text = text, color = color, size = size, ttl = 0.92f
            });
        }
    }

    public class GameSnapshot
    {
        public string difficulty;
        public int wave, maxWave;
        public int gold, life, maxLife, kills;
        public float totalDamage;
        public int summonProbLevel;

        public TowerInstance[] slots;
        public int? selectedIndex;
        public bool autoSummon;

        public List<EnemyInstance> enemies;
        public List<ProjectileInstance> projectiles;
        public List<ChainInstance> chains;
        public List<FloatText> floats;
        public List<ImpactEffect> impacts;
        public List<TowerAttackFrame> towerAttackFrames;

        public string[] discovered;
        public List<string> logs;

        public bool paused, gameOver;
        public string victoryText, phase, phaseText;
        public float countdown;
        public int remainingEnemyCount;
        public BuffData[] buffs;
        public float speedMultiplier;
        public int comboCount, bestCombo, totalMerges, totalSummons, waveKills;
        public float comboTimer, elapsedTime;
        public bool bossWarning;
    }
}
