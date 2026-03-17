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

        readonly Dictionary<int, EnemyView> _enemyViews = new();
        readonly Dictionary<int, ProjectileView> _projectileViews = new();
        readonly List<TowerSlotView> _slotViews = new();
        readonly List<FloatingTextView> _activeFloats = new();
        readonly HashSet<int> _processedFloatIds = new();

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
            InitializeSlots();
            DrawPath();
        }

        void InitializeSlots()
        {
            for (int i = 0; i < GameData.SLOT_POSITIONS.Length; i++)
            {
                var pos = GameData.SLOT_POSITIONS[i];
                var go = Instantiate(towerSlotPrefab, slotContainer);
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

            if (_processedFloatIds.Count > 500) _processedFloatIds.Clear();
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
