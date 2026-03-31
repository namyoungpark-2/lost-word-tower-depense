using UnityEngine;
using System.Collections.Generic;

namespace RandomTD.Data
{
    /// <summary>
    /// Loads sprites from the game_spritesheet and maps unit/enemy types to sprites.
    /// Sprite sheet is at Resources/Sprites/game_spritesheet (auto-sliced in editor).
    /// </summary>
    public static class SpriteManager
    {
        static Dictionary<string, Sprite> _sprites;
        static bool _loaded;

        // Sprite type categories for unit mapping
        public enum SpriteType { Mage, Knight, Enemy }

        // Map projectile type → visual category
        static readonly Dictionary<string, SpriteType> UNIT_SPRITE_MAP = new()
        {
            // Melee/physical → Knight sprite
            [GameData.PT_MELEE]  = SpriteType.Knight,
            [GameData.PT_BULLET] = SpriteType.Knight,
            [GameData.PT_ARROW]  = SpriteType.Knight,
            [GameData.PT_BOMB]   = SpriteType.Knight,
            [GameData.PT_ROCKET] = SpriteType.Knight,
            // Magic/elemental → Mage sprite
            [GameData.PT_MAGIC]     = SpriteType.Mage,
            [GameData.PT_BEAM]      = SpriteType.Mage,
            [GameData.PT_LIGHTNING] = SpriteType.Mage,
        };

        public static void Load()
        {
            if (_loaded) return;
            _sprites = new Dictionary<string, Sprite>();
            var all = Resources.LoadAll<Sprite>("Sprites/game_spritesheet");
            foreach (var s in all)
                _sprites[s.name] = s;
            _loaded = true;
            Debug.Log($"[SpriteManager] Loaded {_sprites.Count} sprites from sheet");
        }

        public static Sprite Get(string name)
        {
            if (!_loaded) Load();
            return _sprites.TryGetValue(name, out var s) ? s : null;
        }

        /// <summary>Get the appropriate sprite for a unit based on its projectile type.</summary>
        public static Sprite GetUnitSprite(string unitId)
        {
            if (!_loaded) Load();
            if (!GameData.UNIT_DEFS.TryGetValue(unitId, out var def)) return null;

            var spriteType = UNIT_SPRITE_MAP.TryGetValue(def.projectileType, out var st) ? st : SpriteType.Knight;
            string spriteName = spriteType == SpriteType.Mage ? "mage_idle" : "knight_idle";
            return _sprites.TryGetValue(spriteName, out var sprite) ? sprite : null;
        }

        /// <summary>Get enemy sprite.</summary>
        public static Sprite GetEnemySprite()
        {
            if (!_loaded) Load();
            return _sprites.TryGetValue("enemy_idle", out var s) ? s : null;
        }

        public static Sprite GetMagicCircle(bool purple = true)
        {
            if (!_loaded) Load();
            string name = purple ? "magic_purple" : "magic_blue";
            return _sprites.TryGetValue(name, out var s) ? s : null;
        }
    }
}
