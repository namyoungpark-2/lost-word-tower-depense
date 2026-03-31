using UnityEngine;
using System.Collections.Generic;
using RandomTD.Core;
using RandomTD.Data;
using RandomTD.Managers;
using RandomTD.Entities;

namespace RandomTD.Rendering
{
    public class BattlefieldRenderer : MonoBehaviour
    {
        [Header("Prefabs")]
        [SerializeField] GameObject enemyPrefab;
        [SerializeField] GameObject projectilePrefab;
        [SerializeField] GameObject towerSlotPrefab;
        [SerializeField] GameObject floatingTextPrefab;

        [Header("Path Rendering")]
        [SerializeField] LineRenderer pathLineRenderer;
        [SerializeField] Material pathMaterial;

        [Header("Containers")]
        [SerializeField] Transform enemyContainer;
        [SerializeField] Transform projectileContainer;
        [SerializeField] Transform slotContainer;
        [SerializeField] Transform effectContainer;

        readonly Dictionary<int, EnemyView> _enemyViews = new Dictionary<int, EnemyView>();
        readonly Dictionary<int, ProjectileView> _projectileViews = new Dictionary<int, ProjectileView>();
        readonly List<TowerSlotView> _slotViews = new List<TowerSlotView>();
        readonly List<FloatingTextView> _activeFloats = new List<FloatingTextView>();
        readonly HashSet<int> _processedFloatIds = new HashSet<int>();

        // World coordinate mapping: game coords (780x580) → Unity world coords
        const float SCALE = 0.02f; // 1 game unit = 0.02 Unity units (adjust as needed)
        const float WORLD_W = GameData.WORLD_WIDTH * SCALE;
        const float WORLD_H = GameData.WORLD_HEIGHT * SCALE;

        public static Vector3 GameToWorld(float gx, float gy)
        {
            return new Vector3(
                (gx - GameData.WORLD_WIDTH * 0.5f) * SCALE,
                (GameData.WORLD_HEIGHT * 0.5f - gy) * SCALE,
                0f
            );
        }

        public static float GameToWorldScale(float gameSize) => gameSize * SCALE;

        void Awake()
        {
            EnsureContainers();
            EnsurePrefabs();
            InitializeSlots();
            DrawPath();
        }

        void EnsureContainers()
        {
            if (enemyContainer == null)      enemyContainer      = MakeContainer("Enemies");
            if (projectileContainer == null) projectileContainer = MakeContainer("Projectiles");
            if (slotContainer == null)       slotContainer       = MakeContainer("Slots");
            if (effectContainer == null)     effectContainer     = MakeContainer("Effects");

            if (pathLineRenderer == null)
            {
                var pathGo = new GameObject("PathLine");
                pathGo.transform.SetParent(transform);
                pathLineRenderer = pathGo.AddComponent<LineRenderer>();
                pathLineRenderer.material = new Material(Shader.Find("Sprites/Default"));
            }
        }

        Transform MakeContainer(string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform);
            return go.transform;
        }

        void EnsurePrefabs()
        {
            if (towerSlotPrefab == null)   towerSlotPrefab   = BuildSlotPrefab();
            if (enemyPrefab == null)       enemyPrefab       = BuildEnemyPrefab();
            if (projectilePrefab == null)  projectilePrefab  = BuildProjectilePrefab();
            if (floatingTextPrefab == null) floatingTextPrefab = BuildFloatingTextPrefab();
        }

        static Sprite MakeCircle()
        {
            var tex = new Texture2D(64, 64);
            var c = new Vector2(32, 32);
            for (int x = 0; x < 64; x++)
                for (int y = 0; y < 64; y++)
                    tex.SetPixel(x, y, Vector2.Distance(new Vector2(x, y), c) < 30 ? Color.white : Color.clear);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f), 64);
        }

        static Sprite MakeSquare()
        {
            var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            for (int x = 0; x < 4; x++)
                for (int y = 0; y < 4; y++)
                    tex.SetPixel(x, y, Color.white);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4);
        }

        static GameObject BuildEnemyPrefab()
        {
            var root = new GameObject("EnemyPrefab");
            var body = new GameObject("Body");
            body.transform.SetParent(root.transform);
            var sr = body.AddComponent<SpriteRenderer>();
            sr.sprite = MakeCircle(); sr.sortingOrder = 5;
            var shadow = new GameObject("Shadow");
            shadow.transform.SetParent(root.transform);
            var shadowSr = shadow.AddComponent<SpriteRenderer>();
            shadowSr.sprite = MakeCircle(); shadowSr.sortingOrder = 4;
            var hpBg = new GameObject("HpBarBg");
            hpBg.transform.SetParent(root.transform);
            var hpBgSr = hpBg.AddComponent<SpriteRenderer>();
            hpBgSr.sprite = MakeSquare(); hpBgSr.color = new Color(0, 0, 0, 0.6f); hpBgSr.sortingOrder = 6;
            hpBg.transform.localScale = new Vector3(0.7f, 0.08f, 1f);
            hpBg.transform.localPosition = new Vector3(0, 0.4f, 0);
            var hpFill = new GameObject("HpBarFill");
            hpFill.transform.SetParent(hpBg.transform);
            var hpFillSr = hpFill.AddComponent<SpriteRenderer>();
            hpFillSr.sprite = MakeSquare(); hpFillSr.color = Color.green; hpFillSr.sortingOrder = 7;
            root.AddComponent<EnemyView>();
            root.SetActive(false);
            return root;
        }

        static GameObject BuildProjectilePrefab()
        {
            var root = new GameObject("ProjectilePrefab");
            var body = new GameObject("Body");
            body.transform.SetParent(root.transform);
            var sr = body.AddComponent<SpriteRenderer>();
            sr.sprite = MakeCircle(); sr.sortingOrder = 8;
            var glow = new GameObject("Glow");
            glow.transform.SetParent(root.transform);
            var glowSr = glow.AddComponent<SpriteRenderer>();
            glowSr.sprite = MakeCircle(); glowSr.sortingOrder = 7;
            root.AddComponent<ProjectileView>();
            root.SetActive(false);
            return root;
        }

        static GameObject BuildSlotPrefab()
        {
            var root = new GameObject("TowerSlotPrefab");
            var platform = new GameObject("Platform");
            platform.transform.SetParent(root.transform);
            var sr = platform.AddComponent<SpriteRenderer>();
            sr.sprite = MakeSquare(); sr.sortingOrder = 2;
            var selGlow = new GameObject("SelectionGlow");
            selGlow.transform.SetParent(root.transform);
            selGlow.AddComponent<SpriteRenderer>().sprite = MakeSquare();
            var rangeRing = new GameObject("RangeRing");
            rangeRing.transform.SetParent(root.transform);
            rangeRing.AddComponent<SpriteRenderer>().sprite = MakeCircle();
            var nameGo = new GameObject("Name");
            nameGo.transform.SetParent(root.transform);
            var nameTmp = nameGo.AddComponent<TMPro.TextMeshPro>();
            nameTmp.fontSize = 2; nameTmp.alignment = TMPro.TextAlignmentOptions.Center; nameTmp.sortingOrder = 10;
            var levelGo = new GameObject("Level");
            levelGo.transform.SetParent(root.transform);
            var lvTmp = levelGo.AddComponent<TMPro.TextMeshPro>();
            lvTmp.fontSize = 1.5f; lvTmp.alignment = TMPro.TextAlignmentOptions.Center; lvTmp.sortingOrder = 10;
            var emptyGo = new GameObject("Empty");
            emptyGo.transform.SetParent(root.transform);
            var emptyTmp = emptyGo.AddComponent<TMPro.TextMeshPro>();
            emptyTmp.text = "+"; emptyTmp.fontSize = 3; emptyTmp.alignment = TMPro.TextAlignmentOptions.Center; emptyTmp.sortingOrder = 10;
            root.AddComponent<BoxCollider2D>().size = new Vector2(1.2f, 1.2f);
            root.AddComponent<TowerSlotView>();
            root.SetActive(false);
            return root;
        }

        static GameObject BuildFloatingTextPrefab()
        {
            var root = new GameObject("FloatingTextPrefab");
            var tmp = root.AddComponent<TMPro.TextMeshPro>();
            tmp.fontSize = 3; tmp.alignment = TMPro.TextAlignmentOptions.Center; tmp.sortingOrder = 100;
            root.AddComponent<FloatingTextView>();
            root.SetActive(false);
            return root;
        }

        void InitializeSlots()
        {
            for (int i = 0; i < GameData.SLOT_POSITIONS.Length; i++)
            {
                var pos = GameData.SLOT_POSITIONS[i];
                var go = Instantiate(towerSlotPrefab, slotContainer);
                go.SetActive(true);
                go.transform.position = GameToWorld(pos.x, pos.y);
                var view = go.GetComponent<TowerSlotView>();
                if (view != null)
                {
                    view.Initialize(i);
                    _slotViews.Add(view);
                }
            }
        }

        void DrawPath()
        {
            if (pathLineRenderer == null) return;
            var wp = GameData.PATH_WAYPOINTS;
            pathLineRenderer.positionCount = wp.Length;
            pathLineRenderer.startWidth = 0.15f;
            pathLineRenderer.endWidth = 0.15f;
            pathLineRenderer.startColor = new Color(0.13f, 0.4f, 0.67f, 0.45f);
            pathLineRenderer.endColor = new Color(0.13f, 0.4f, 0.67f, 0.45f);
            for (int i = 0; i < wp.Length; i++)
                pathLineRenderer.SetPosition(i, GameToWorld(wp[i].x, wp[i].y));
        }

        public void Render(GameSnapshot snapshot)
        {
            if (snapshot == null) return;
            RenderSlots(snapshot);
            RenderEnemies(snapshot);
            RenderProjectiles(snapshot);
            RenderFloatingTexts(snapshot);
            RenderChains(snapshot);
        }

        // ─── Slots ──────────────────────────────────────────────────────────────
        void RenderSlots(GameSnapshot snap)
        {
            for (int i = 0; i < _slotViews.Count && i < snap.slots.Length; i++)
            {
                _slotViews[i].UpdateView(snap.slots[i], i == snap.selectedIndex,
                    snap.towerAttackFrames, snap.buffs != null && i < snap.buffs.Length ? snap.buffs[i] : new BuffData(1, 1));
            }
        }

        // ─── Enemies ────────────────────────────────────────────────────────────
        void RenderEnemies(GameSnapshot snap)
        {
            var activeIds = new HashSet<int>();
            foreach (var e in snap.enemies)
            {
                activeIds.Add(e.uid);
                if (!_enemyViews.TryGetValue(e.uid, out var view))
                {
                    var go = Instantiate(enemyPrefab, enemyContainer);
                    go.SetActive(true);
                    view = go.GetComponent<EnemyView>();
                    view.Initialize(e);
                    _enemyViews[e.uid] = view;
                }
                view.UpdateView(e);
            }

            var toRemove = new List<int>();
            foreach (var kv in _enemyViews)
            {
                if (!activeIds.Contains(kv.Key))
                {
                    Destroy(kv.Value.gameObject);
                    toRemove.Add(kv.Key);
                }
            }
            foreach (var id in toRemove) _enemyViews.Remove(id);
        }

        // ─── Projectiles ────────────────────────────────────────────────────────
        void RenderProjectiles(GameSnapshot snap)
        {
            var activeIds = new HashSet<int>();
            foreach (var p in snap.projectiles)
            {
                activeIds.Add(p.id);
                if (!_projectileViews.TryGetValue(p.id, out var view))
                {
                    var go = Instantiate(projectilePrefab, projectileContainer);
                    go.SetActive(true);
                    view = go.GetComponent<ProjectileView>();
                    view.Initialize(p);
                    _projectileViews[p.id] = view;
                }
                view.UpdateView(p);
            }

            var toRemove = new List<int>();
            foreach (var kv in _projectileViews)
            {
                if (!activeIds.Contains(kv.Key))
                {
                    Destroy(kv.Value.gameObject);
                    toRemove.Add(kv.Key);
                }
            }
            foreach (var id in toRemove) _projectileViews.Remove(id);
        }

        // ─── Floating Texts ─────────────────────────────────────────────────────
        void RenderFloatingTexts(GameSnapshot snap)
        {
            foreach (var f in snap.floats)
            {
                if (_processedFloatIds.Contains(f.id)) continue;
                _processedFloatIds.Add(f.id);
                if (floatingTextPrefab == null) continue;
                var go = Instantiate(floatingTextPrefab, effectContainer);
                go.SetActive(true);
                var ftv = go.GetComponent<FloatingTextView>();
                if (ftv != null)
                {
                    ftv.Setup(f.text, f.color, GameToWorld(f.x, f.startY), f.ttl, f.size);
                    _activeFloats.Add(ftv);
                }
            }

            for (int i = _activeFloats.Count - 1; i >= 0; i--)
            {
                if (_activeFloats[i] == null || _activeFloats[i].IsExpired)
                {
                    if (_activeFloats[i] != null) Destroy(_activeFloats[i].gameObject);
                    _activeFloats.RemoveAt(i);
                }
            }

            // 스냅샷에 없는 ID는 만료된 것이므로 제거 (500개 초과 시 안전하게 정리)
            if (_processedFloatIds.Count > 500)
            {
                var activeIds = new HashSet<int>();
                foreach (var f in snap.floats) activeIds.Add(f.id);
                _processedFloatIds.IntersectWith(activeIds);
            }
        }

        // ─── Chain Lightning ─────────────────────────────────────────────────────
        void RenderChains(GameSnapshot snap)
        {
            // Uses EffectsManager for chain rendering via GL or LineRenderer pool
        }

        // ─── Cleanup ─────────────────────────────────────────────────────────────
        public void ClearAll()
        {
            foreach (var kv in _enemyViews) if (kv.Value) Destroy(kv.Value.gameObject);
            _enemyViews.Clear();
            foreach (var kv in _projectileViews) if (kv.Value) Destroy(kv.Value.gameObject);
            _projectileViews.Clear();
            foreach (var f in _activeFloats) if (f) Destroy(f.gameObject);
            _activeFloats.Clear();
            _processedFloatIds.Clear();
        }
    }
}
