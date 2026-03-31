using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using RandomTD.Data;

namespace RandomTD.Core
{
    public static class GameEngine
    {
        // ─── Helpers ─────────────────────────────────────────────────────────────
        static float Clamp(float v, float lo, float hi) => Mathf.Clamp(v, lo, hi);
        static T Rand<T>(List<T> arr) => arr[Random.Range(0, arr.Count)];
        static T Rand<T>(T[] arr) => arr[Random.Range(0, arr.Length)];
        static float Dist(float ax, float ay, float bx, float by) => Mathf.Sqrt((ax - bx) * (ax - bx) + (ay - by) * (ay - by));

        // ─── State Factory ───────────────────────────────────────────────────────
        public static GameState CreateEmptyState(string difficulty = "normal")
        {
            var diff = GameData.DictGet(GameData.DIFFICULTIES, difficulty, GameData.DIFFICULTIES["normal"]);
            int slotCount = GameData.SLOT_POSITIONS.Length;
            var state = new GameState
            {
                difficulty = difficulty,
                wave = 1,
                gold = diff.startGold,
                life = diff.life,
                maxLife = diff.life,
                slots = new TowerInstance[slotCount],
                buffs = new BuffData[slotCount],
                countdown = 5f,
                phase = "prepare",
            };
            for (int i = 0; i < slotCount; i++)
                state.buffs[i] = new BuffData(1f, 1f);
            return state;
        }

        // ─── Aura Calculation ────────────────────────────────────────────────────
        public static void RecalcAuras(GameState s)
        {
            for (int i = 0; i < s.buffs.Length; i++)
                s.buffs[i] = new BuffData(1f, 1f);

            for (int i = 0; i < s.slots.Length; i++)
            {
                var t = s.slots[i];
                if (t == null) continue;
                var def = GameData.DictGet(GameData.UNIT_DEFS, t.id);
                if (def?.aura == null) continue;
                var origin = GameData.SLOT_POSITIONS[i];
                for (int j = 0; j < s.slots.Length; j++)
                {
                    if (j == i || s.slots[j] == null) continue;
                    var other = GameData.SLOT_POSITIONS[j];
                    if (Dist(origin.x, origin.y, other.x, other.y) <= def.aura.range)
                    {
                        var b = s.buffs[j];
                        if (def.aura.damageMult > 0) b.damage *= def.aura.damageMult;
                        if (def.aura.rateMult > 0) b.rate *= def.aura.rateMult;
                        s.buffs[j] = b;
                    }
                }
            }
        }

        // ─── Summon ──────────────────────────────────────────────────────────────
        static string RollGrade(int probLevel)
        {
            var row = GameData.SUMMON_PROB_TABLE[Mathf.Clamp(probLevel, 0, GameData.SUMMON_PROB_TABLE.Length - 1)];
            float roll = Random.Range(0f, 100f);
            float acc = 0f;
            for (int i = 0; i < GameData.GRADE_ORDER.Length; i++)
            {
                acc += row.probs[i];
                if (roll < acc) return GameData.GRADE_ORDER[i];
            }
            return "normal";
        }

        static List<int> FindEmptySlots(GameState s)
        {
            var result = new List<int>();
            for (int i = 0; i < s.slots.Length; i++)
                if (s.slots[i] == null) result.Add(i);
            return result;
        }

        public static bool SummonRandomUnit(GameState s, bool free = false, bool silent = false, bool suppressLog = false, bool skipSelect = false)
        {
            var empties = FindEmptySlots(s);
            if (empties.Count == 0) { if (!silent) s.AddLog("No empty slots."); return false; }
            if (!free && s.gold < GameData.SUMMON_COST) { if (!silent) s.AddLog("Not enough gold."); return false; }
            if (!free) s.gold -= GameData.SUMMON_COST;

            string grade = RollGrade(s.summonProbLevel);
            var pool = GameData.UNITS_BY_GRADE[grade];
            string unitId = Rand(pool);
            var def = GameData.UNIT_DEFS[unitId];
            int idx = Rand(empties.ToArray());

            s.slots[idx] = new TowerInstance(unitId, 1, Random.Range(0f, 0.3f));
            s.discovered.Add(unitId);
            s.totalSummons++;

            var gradeLabel = GameData.GRADES[grade].name;
            var pos = GameData.SLOT_POSITIONS[idx];
            s.AddFloat(pos.x, pos.y - 12, def.name, def.color, 16);
            if (!suppressLog) s.AddLog($"[{gradeLabel}] {def.name} summoned!");
            if (!skipSelect) s.selectedIndex = idx;

            s.impacts.Add(new ImpactEffect
            {
                id = s.NextId(), x = pos.x, y = pos.y,
                type = "summon", color = def.color, ttl = 0.6f, maxTtl = 0.6f,
            });

            RecalcAuras(s);
            return true;
        }

        // ─── Upgrade Summon Probability ──────────────────────────────────────────
        public static bool UpgradeSummonProb(GameState s)
        {
            int next = s.summonProbLevel + 1;
            if (next >= GameData.SUMMON_PROB_TABLE.Length)
            { s.AddLog("Summon probability already maxed."); return false; }
            int cost = GameData.SUMMON_PROB_TABLE[next].cost;
            if (s.gold < cost) { s.AddLog("Not enough gold."); return false; }
            s.gold -= cost;
            s.summonProbLevel = next;
            s.AddLog($"Summon prob upgraded to Lv{next}!");
            return true;
        }

        // ─── Level Up ────────────────────────────────────────────────────────────
        public static bool LevelUpUnit(GameState s, int slotIndex)
        {
            var tower = s.slots[slotIndex];
            if (tower == null) return false;
            if (tower.level >= GameData.MAX_UNIT_LEVEL) { s.AddLog("Already max level."); return false; }
            int cost = GameData.LEVEL_UP_COSTS[tower.level];
            if (s.gold < cost) { s.AddLog("Not enough gold."); return false; }
            s.gold -= cost;
            tower.level++;
            var def = GameData.UNIT_DEFS[tower.id];
            var pos = GameData.SLOT_POSITIONS[slotIndex];
            s.AddFloat(pos.x, pos.y - 12, $"Lv{tower.level}↑", new Color(1f, 0.93f, 0.33f), 15);
            s.AddLog($"{def.name} → Lv{tower.level}");
            return true;
        }

        // ─── Sell ────────────────────────────────────────────────────────────────
        public static bool SellSelectedTower(GameState s)
        {
            if (s.selectedIndex == null || s.slots[s.selectedIndex.Value] == null)
            { s.AddLog("Select a unit to sell."); return false; }
            int i = s.selectedIndex.Value;
            var t = s.slots[i];
            var def = GameData.UNIT_DEFS[t.id];
            int gradeIdx = System.Array.IndexOf(GameData.GRADE_ORDER, def.grade);
            int refund = (gradeIdx + 1) * 8 + (t.level - 1) * 5;
            s.gold += refund;
            s.slots[i] = null;
            s.selectedIndex = null;
            var pos = GameData.SLOT_POSITIONS[i];
            s.AddFloat(pos.x, pos.y - 10, $"+{refund}G", new Color(1f, 0.82f, 0.4f), 18);
            s.AddLog($"{def.name} sold for {refund}G");
            RecalcAuras(s);
            return true;
        }

        // ─── 3-merge System ─────────────────────────────────────────────────────
        static bool TryAutoMerge(GameState s, int slotIndex)
        {
            var tower = s.slots[slotIndex];
            if (tower == null) return false;
            var def = GameData.UNIT_DEFS[tower.id];
            if (def.grade == "mythic") return false;

            var sameSlots = new List<int>();
            for (int i = 0; i < s.slots.Length; i++)
                if (i != slotIndex && s.slots[i] != null && s.slots[i].id == tower.id)
                    sameSlots.Add(i);
            if (sameSlots.Count < 2) return false;

            for (int c = 0; c < 2; c++) s.slots[sameSlots[c]] = null;

            int nextGradeIdx = System.Array.IndexOf(GameData.GRADE_ORDER, def.grade) + 1;
            string nextGrade = GameData.GRADE_ORDER[nextGradeIdx];
            var pool = GameData.UNITS_BY_GRADE[nextGrade];
            string newId = Rand(pool);
            var newDef = GameData.UNIT_DEFS[newId];

            s.slots[slotIndex] = new TowerInstance(newId, 1, 0f);
            s.selectedIndex = slotIndex;
            s.discovered.Add(newId);
            s.totalMerges++;

            var pos = GameData.SLOT_POSITIONS[slotIndex];
            s.impacts.Add(new ImpactEffect
            {
                id = s.NextId(), x = pos.x, y = pos.y,
                type = "merge", color = newDef.color, ttl = 0.8f, maxTtl = 0.8f,
            });

            s.AddFloat(pos.x, pos.y - 18, newDef.name, newDef.color, 18);
            string gradeName = GameData.GRADES[nextGrade].name;
            s.AddLog($"{def.name} x3 merged → [{gradeName}] {newDef.name}!");
            RecalcAuras(s);
            return true;
        }

        // ─── Slot Press ──────────────────────────────────────────────────────────
        public static void HandleSlotPress(GameState s, int index)
        {
            if (s.gameOver) return;
            if (s.slots[index] == null) { s.selectedIndex = null; return; }
            if (s.selectedIndex == index)
            {
                if (!TryAutoMerge(s, index)) s.selectedIndex = null;
                return;
            }
            s.selectedIndex = index;
        }

        // ─── Wave / Spawn ────────────────────────────────────────────────────────
        static string GetEnemyType(int wave)
        {
            foreach (var m in GameData.WAVE_ENEMY_MAP)
                if (wave >= m.from && wave <= m.to) return m.type;
            return "knightSkel";
        }

        static List<SpawnSpec> BuildWaveQueue(int wave)
        {
            var q = new List<SpawnSpec>();
            int count = 8 + Mathf.FloorToInt(wave * 1.2f);
            for (int i = 0; i < count; i++) q.Add(new SpawnSpec { boss = false });
            if (wave % 10 == 0 && GameData.WAVE_BOSS_MAP.ContainsKey(wave))
                q.Add(new SpawnSpec { boss = true, bossKey = GameData.WAVE_BOSS_MAP[wave] });
            return q;
        }

        static void SpawnEnemy(GameState s, SpawnSpec spec)
        {
            var diff = GameData.DictGet(GameData.DIFFICULTIES, s.difficulty, GameData.DIFFICULTIES["normal"]);
            bool isBoss = spec.boss;
            EnemyDef baseDef = isBoss
                ? GameData.DictGet(GameData.BOSSES, spec.bossKey ?? "slimeKing", GameData.BOSSES["slimeKing"])
                : GameData.ENEMIES[GetEnemyType(s.wave)];

            float hpScale = (1 + (s.wave - 1) * (isBoss ? 0.20f : 0.16f)) * diff.enemyHpMult;
            float speedScale = (1 + Mathf.Min(0.5f, (s.wave - 1) * 0.012f)) * diff.enemySpeedMult;
            float rewardScale = (1 + (s.wave - 1) * 0.06f) * diff.goldMult;

            var wp0 = GameData.PATH_WAYPOINTS[0];
            var enemy = new EnemyInstance
            {
                uid = ++s.lastEnemyId,
                name = baseDef.name,
                color = baseDef.color,
                shape = baseDef.shape,
                maxHp = Mathf.Round(baseDef.hp * hpScale),
                hp = Mathf.Round(baseDef.hp * hpScale),
                traveled = 0,
                x = wp0.x, y = wp0.y,
                speed = baseDef.speed * speedScale,
                reward = Mathf.Max(1, Mathf.RoundToInt(baseDef.reward * rewardScale)),
                radius = baseDef.radius,
                boss = isBoss,
            };
            s.enemies.Add(enemy);
            if (isBoss) s.AddLog($"!! Boss: {enemy.name} !!");
        }

        // ─── Combat ──────────────────────────────────────────────────────────────
        static void ApplySlow(EnemyInstance e, float pct, float dur)
        {
            float np = Clamp(pct, 0, 0.75f);
            if (np >= e.slowPct || e.slowTimer <= 0) e.slowPct = np;
            e.slowTimer = Mathf.Max(e.slowTimer, dur);
        }

        static void KillEnemy(GameState s, EnemyInstance e, UnitDef srcDef)
        {
            if (e.dead) return;
            e.dead = true;
            var diff = GameData.DictGet(GameData.DIFFICULTIES, s.difficulty, GameData.DIFFICULTIES["normal"]);
            int r = Mathf.RoundToInt(e.reward * diff.goldMult);
            s.gold += r;
            s.kills++;
            s.waveKills++;
            s.comboCount++;
            s.comboTimer = 2.5f;

            if (s.comboCount > s.bestCombo) s.bestCombo = s.comboCount;

            for (int i = GameData.COMBO_THRESHOLDS.Length - 1; i >= 0; i--)
            {
                if (s.comboCount == GameData.COMBO_THRESHOLDS[i].kills)
                {
                    var ct = GameData.COMBO_THRESHOLDS[i];
                    s.gold += ct.goldBonus;
                    s.AddFloat(e.x, e.y - 35, $"{ct.label} +{ct.goldBonus}G", ct.color, 20);
                    break;
                }
            }

            s.AddFloat(e.x, e.y - 18, $"+{r}G", new Color(1f, 0.82f, 0.4f), e.boss ? 22 : 16);
            if (e.boss) s.AddLog($"Boss defeated: {e.name}!");

            s.impacts.Add(new ImpactEffect
            {
                id = s.NextId(), x = e.x, y = e.y,
                type = e.boss ? "bossKill" : "kill", color = e.color,
                ttl = e.boss ? 0.6f : 0.35f, maxTtl = e.boss ? 0.6f : 0.35f,
                lottieEffect = true, radius = e.boss ? 36 : 20,
            });
        }

        static void DamageEnemy(GameState s, EnemyInstance e, float amt, UnitDef srcDef, bool crit = false)
        {
            if (e == null || e.dead) return;
            e.hp -= amt;
            e.hitFlash = 0.1f;
            s.totalDamage += amt;
            s.impacts.Add(new ImpactEffect
            {
                id = s.NextId(), x = e.x, y = e.y,
                type = crit ? "crit" : "hit",
                color = srcDef?.color ?? Color.white,
                ttl = 0.12f, maxTtl = 0.12f, radius = e.radius,
            });
            if (crit) s.AddFloat(e.x, e.y - 10, $"{Mathf.Round(amt)}!", new Color(1f, 0.85f, 0.85f), 16);
            if (e.hp <= 0) KillEnemy(s, e, srcDef);
        }

        static void ChainFrom(GameState s, EnemyInstance e, float dmg, UnitDef srcDef, HashSet<int> visited, int rem)
        {
            if (rem <= 0 || e == null || e.dead) return;
            EnemyInstance best = null;
            float bestD = float.MaxValue;
            float chainRange = srcDef.chainRange > 0 ? srcDef.chainRange : 90f;
            foreach (var t in s.enemies)
            {
                if (t.dead || visited.Contains(t.uid)) continue;
                float d = Dist(t.x, t.y, e.x, e.y);
                if (d <= chainRange && d < bestD) { best = t; bestD = d; }
            }
            if (best == null) return;
            visited.Add(best.uid);
            s.chains.Add(new ChainInstance
            {
                id = s.NextId(), x1 = e.x, y1 = e.y, x2 = best.x, y2 = best.y,
                ttl = 0.13f, maxTtl = 0.13f, color = srcDef.color,
            });
            DamageEnemy(s, best, dmg, srcDef, false);
            if (srcDef.slowPct > 0) ApplySlow(best, srcDef.slowPct * 0.75f, srcDef.slowDuration > 0 ? srcDef.slowDuration : 1.2f);
            float factor = srcDef.chainFactor > 0 ? srcDef.chainFactor : 0.45f;
            ChainFrom(s, best, dmg * factor, srcDef, visited, rem - 1);
        }

        static void ResolveHit(GameState s, ProjectileInstance proj, EnemyInstance target)
        {
            if (!GameData.UNIT_DEFS.TryGetValue(proj.defId, out var def)) return;
            if (target == null || target.dead) return;
            float dmg = proj.damage;
            bool crit = false;
            if (proj.critRoll) { dmg *= def.critMult > 0 ? def.critMult : 2f; crit = true; }
            DamageEnemy(s, target, dmg, def, crit);
            if (!target.dead && def.slowPct > 0) ApplySlow(target, def.slowPct, def.slowDuration > 0 ? def.slowDuration : 1f);
            if (def.splashRadius > 0)
            {
                s.impacts.Add(new ImpactEffect
                {
                    id = s.NextId(), x = target.x, y = target.y,
                    type = "splash", color = def.color, radius = def.splashRadius,
                    ttl = 0.2f, maxTtl = 0.2f,
                });
                foreach (var en in s.enemies)
                {
                    if (en.dead || en.uid == target.uid) continue;
                    if (Dist(en.x, en.y, target.x, target.y) <= def.splashRadius)
                    {
                        float sf = def.splashFactor > 0 ? def.splashFactor : 0.5f;
                        DamageEnemy(s, en, dmg * sf, def, false);
                        if (!en.dead && def.slowPct > 0)
                            ApplySlow(en, def.slowPct * 0.7f, (def.slowDuration > 0 ? def.slowDuration : 1f) * 0.8f);
                    }
                }
            }
            if (def.chainCount > 0)
            {
                float cf = def.chainFactor > 0 ? def.chainFactor : 0.45f;
                ChainFrom(s, target, dmg * cf, def, new HashSet<int> { target.uid }, def.chainCount);
            }
        }

        static List<EnemyInstance> FindTargets(GameState s, float ox, float oy, float range, int count = 1)
        {
            return s.enemies
                .Where(e => !e.dead && Dist(ox, oy, e.x, e.y) <= range)
                .OrderByDescending(e => e.traveled)
                .Take(count)
                .ToList();
        }

        // ─── Update Functions ────────────────────────────────────────────────────
        static void UpdateTowers(GameState s, float dt)
        {
            RecalcAuras(s);
            for (int i = 0; i < s.slots.Length; i++)
            {
                var tower = s.slots[i];
                if (tower == null) continue;
                var def = GameData.UNIT_DEFS[tower.id];
                var pos = GameData.SLOT_POSITIONS[i];
                var buff = s.buffs[i];
                float lvMul = GameData.LevelMultiplier(tower.level);
                tower.cooldown -= dt;
                if (tower.cooldown > 0) continue;
                int shotCount = 1 + (def.multishot);
                float effectiveRange = def.range * (1 + (tower.level - 1) * 0.03f);
                var targets = FindTargets(s, pos.x, pos.y, effectiveRange, shotCount);
                if (targets.Count == 0) continue;
                tower.cooldown = 1f / (def.fireRate * buff.rate * (1 + (tower.level - 1) * 0.05f));
                s.towerAttackFrames.Add(new TowerAttackFrame
                {
                    id = s.NextId(), slotIndex = i, defId = def.id, ttl = 0.18f, maxTtl = 0.18f
                });
                for (int si = 0; si < targets.Count; si++)
                {
                    s.projectiles.Add(new ProjectileInstance
                    {
                        id = s.NextId(), x = pos.x, y = pos.y,
                        targetId = targets[si].uid, defId = def.id,
                        damage = def.damage * lvMul * buff.damage * (si == 0 ? 1f : 0.88f),
                        speed = def.projectileSpeed, color = def.color,
                        critRoll = Random.value < def.critChance,
                    });
                }
            }
        }

        static void UpdateProjectiles(GameState s, float dt)
        {
            for (int i = s.projectiles.Count - 1; i >= 0; i--)
            {
                var p = s.projectiles[i];
                var tgt = s.enemies.Find(e => e.uid == p.targetId && !e.dead);
                if (tgt == null) { s.projectiles.RemoveAt(i); continue; }
                float dx = tgt.x - p.x, dy = tgt.y - p.y;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d < 0.001f) d = 0.001f;
                float step = p.speed * dt;
                if (d <= step + tgt.radius)
                {
                    p.x = tgt.x; p.y = tgt.y;
                    ResolveHit(s, p, tgt);
                    s.projectiles.RemoveAt(i);
                }
                else
                {
                    p.x += (dx / d) * step;
                    p.y += (dy / d) * step;
                }
            }
        }

        static void UpdateEnemies(GameState s, float dt)
        {
            for (int i = s.enemies.Count - 1; i >= 0; i--)
            {
                var e = s.enemies[i];
                if (e.dead) { s.enemies.RemoveAt(i); continue; }
                if (e.hitFlash > 0) e.hitFlash -= dt;
                if (e.slowTimer > 0)
                {
                    e.slowTimer -= dt;
                    if (e.slowTimer <= 0) { e.slowTimer = 0; e.slowPct = 0; }
                }
                float speed = e.speed * (1 - e.slowPct);
                e.traveled += speed * dt;
                var (px, py, _) = PathSystem.PositionOnPath(e.traveled);
                e.x = px; e.y = py;
                if (e.traveled >= PathSystem.TotalLength)
                {
                    s.enemies.RemoveAt(i);
                    s.life--;
                    s.AddFloat(e.x, e.y - 12, "-1 HP", new Color(1f, 0.55f, 0.55f), 18);
                    if (s.life <= 0) { EndGame(s, false); return; }
                }
            }
        }

        static void UpdateChains(GameState s, float dt)
        {
            for (int i = s.chains.Count - 1; i >= 0; i--)
            {
                s.chains[i].ttl -= dt;
                if (s.chains[i].ttl <= 0) s.chains.RemoveAt(i);
            }
        }

        static void UpdateFloats(GameState s, float dt)
        {
            for (int i = s.floats.Count - 1; i >= 0; i--)
            {
                s.floats[i].ttl -= dt;
                if (s.floats[i].ttl <= 0) s.floats.RemoveAt(i);
            }
        }

        static void UpdateImpacts(GameState s, float dt)
        {
            for (int i = s.impacts.Count - 1; i >= 0; i--)
            {
                s.impacts[i].ttl -= dt;
                if (s.impacts[i].ttl <= 0) s.impacts.RemoveAt(i);
            }
        }

        static void UpdateTowerAttackFrames(GameState s, float dt)
        {
            for (int i = s.towerAttackFrames.Count - 1; i >= 0; i--)
            {
                s.towerAttackFrames[i].ttl -= dt;
                if (s.towerAttackFrames[i].ttl <= 0) s.towerAttackFrames.RemoveAt(i);
            }
        }

        static void UpdateCombo(GameState s, float dt)
        {
            if (s.comboTimer > 0)
            {
                s.comboTimer -= dt;
                if (s.comboTimer <= 0) { s.comboCount = 0; s.comboTimer = 0; }
            }
        }

        static void UpdateBossWarning(GameState s, float dt)
        {
            if (s.bossWarningTimer > 0)
            {
                s.bossWarningTimer -= dt;
                if (s.bossWarningTimer <= 0) { s.bossWarning = false; s.bossWarningTimer = 0; }
            }
        }

        static void UpdateWaveState(GameState s, float dt)
        {
            if (s.phase == "prepare")
            {
                s.countdown -= dt;
                if (s.autoSummon)
                {
                    s.autoSummonTimer -= dt;
                    if (s.autoSummonTimer <= 0)
                    {
                        bool ok = SummonRandomUnit(s, false, true);
                        s.autoSummonTimer = ok ? 0.6f : 0.4f;
                    }
                }

                if (s.wave % 10 == 0 && s.countdown <= 3 && !s.bossWarning)
                {
                    s.bossWarning = true;
                    s.bossWarningTimer = 3;
                    if (GameData.WAVE_BOSS_MAP.TryGetValue(s.wave, out string bossKey))
                        s.AddLog($"!! {GameData.BOSSES[bossKey].name} approaching...");
                }

                if (s.countdown <= 0)
                {
                    s.phase = "battle";
                    s.waveKills = 0;
                    s.spawnQueue = BuildWaveQueue(s.wave);
                    s.spawnTimer = 0.6f;
                    s.AddLog($"Wave {s.wave} start!");
                }
            }
            else if (s.phase == "battle")
            {
                s.spawnTimer -= dt;
                if (s.spawnTimer <= 0 && s.spawnQueue.Count > 0)
                {
                    var spec = s.spawnQueue[0];
                    s.spawnQueue.RemoveAt(0);
                    SpawnEnemy(s, spec);
                    s.spawnTimer = spec.boss ? 1.5f : Mathf.Max(0.28f, 0.85f - s.wave * 0.005f);
                }
                if (s.spawnQueue.Count == 0 && s.enemies.Count == 0)
                {
                    int cleared = s.wave;
                    float baseBonus = 25 + cleared * 4;
                    var diff = GameData.DictGet(GameData.DIFFICULTIES, s.difficulty, GameData.DIFFICULTIES["normal"]);
                    int bonus = Mathf.RoundToInt(baseBonus * diff.goldMult);
                    s.gold += bonus;
                    s.AddLog($"Wave {cleared} clear! +{bonus}G");
                    s.wave++;
                    if (cleared >= GameData.MAX_WAVE) { EndGame(s, true); return; }
                    s.phase = "prepare";
                    s.countdown = 6f;
                    s.bossWarning = false;
                }
                if (s.autoSummon)
                {
                    s.autoSummonTimer -= dt;
                    if (s.autoSummonTimer <= 0)
                    {
                        bool ok = SummonRandomUnit(s, false, true);
                        s.autoSummonTimer = ok ? 0.65f : 0.45f;
                    }
                }
            }
        }

        // ─── Public API ──────────────────────────────────────────────────────────
        public static void UpdateGame(GameState s, float dt)
        {
            float sDt = dt * s.speedMultiplier;
            s.elapsedTime += sDt;
            UpdateWaveState(s, sDt);
            UpdateTowers(s, sDt);
            UpdateProjectiles(s, sDt);
            UpdateEnemies(s, sDt);
            UpdateChains(s, sDt);
            UpdateFloats(s, sDt);
            UpdateImpacts(s, sDt);
            UpdateTowerAttackFrames(s, sDt);
            UpdateCombo(s, sDt);
            UpdateBossWarning(s, sDt);
        }

        public static void SetSpeed(GameState s, float mult) => s.speedMultiplier = mult;

        public static void SkipWave(GameState s) { if (s.phase == "prepare") s.countdown = 0; }

        public static void ToggleAutoSummon(GameState s)
        {
            s.autoSummon = !s.autoSummon;
            s.autoSummonTimer = 0;
            s.AddLog($"Auto summon {(s.autoSummon ? "ON" : "OFF")}");
        }

        public static void TogglePause(GameState s)
        {
            if (s.gameOver) return;
            s.paused = !s.paused;
            s.AddLog(s.paused ? "Paused" : "Resumed");
        }

        public static void EndGame(GameState s, bool win)
        {
            s.gameOver = true;
            s.phase = "ended";
            s.victoryText = win ? "Victory!" : "Defeat";
            s.AddLog(win ? "All waves cleared!" : "Defense line broken!");
        }

        public static GameState InitializeGame(string difficulty = "normal")
        {
            var s = CreateEmptyState(difficulty);
            for (int i = 0; i < 5; i++)
                SummonRandomUnit(s, true, false, true, true);
            s.selectedIndex = null;
            RecalcAuras(s);
            s.AddLog("Game started! 5 starter units deployed.");
            return s;
        }

        public static string GetPhaseText(GameState s)
        {
            if (s.phase == "prepare") return $"Next wave in {Mathf.CeilToInt(s.countdown)}s";
            if (s.phase == "battle") return $"Wave {s.wave} · {s.spawnQueue.Count + s.enemies.Count} enemies left";
            return string.IsNullOrEmpty(s.victoryText) ? "Ended" : s.victoryText;
        }

        public static GameSnapshot SnapshotGame(GameState s)
        {
            return new GameSnapshot
            {
                difficulty = s.difficulty,
                wave = s.wave, maxWave = GameData.MAX_WAVE,
                gold = Mathf.FloorToInt(s.gold),
                life = s.life, maxLife = s.maxLife,
                kills = s.kills, totalDamage = s.totalDamage,
                summonProbLevel = s.summonProbLevel,
                slots = s.slots.Select(t => t?.Clone()).ToArray(),
                selectedIndex = s.selectedIndex,
                autoSummon = s.autoSummon,
                enemies = s.enemies.Select(e => e.Clone()).ToList(),
                projectiles = s.projectiles.Select(p => p.Clone()).ToList(),
                chains = new List<ChainInstance>(s.chains),
                floats = new List<FloatText>(s.floats),
                impacts = new List<ImpactEffect>(s.impacts),
                towerAttackFrames = new List<TowerAttackFrame>(s.towerAttackFrames),
                discovered = s.discovered.ToArray(),
                logs = new List<string>(s.logs),
                paused = s.paused, gameOver = s.gameOver,
                victoryText = s.victoryText, phase = s.phase,
                phaseText = GetPhaseText(s),
                countdown = s.countdown,
                remainingEnemyCount = s.spawnQueue.Count + s.enemies.Count,
                buffs = (BuffData[])s.buffs.Clone(),
                speedMultiplier = s.speedMultiplier,
                comboCount = s.comboCount, comboTimer = s.comboTimer,
                bestCombo = s.bestCombo,
                totalMerges = s.totalMerges, totalSummons = s.totalSummons,
                waveKills = s.waveKills, elapsedTime = s.elapsedTime,
                bossWarning = s.bossWarning,
            };
        }
    }
}
