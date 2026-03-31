using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using RandomTD.Core;
using RandomTD.Data;
using RandomTD.Managers;
using RandomTD.Rendering;

namespace RandomTD.Entities
{
    public class TowerSlotView : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] SpriteRenderer platformRenderer;
        [SerializeField] SpriteRenderer selectionGlow;
        [SerializeField] SpriteRenderer iconRenderer;
        [SerializeField] SpriteRenderer gradeIndicator;
        [SerializeField] SpriteRenderer rangeRing;
        [SerializeField] SpriteRenderer attackFlash;
        [SerializeField] TMPro.TextMeshPro nameLabel;
        [SerializeField] TMPro.TextMeshPro levelLabel;
        [SerializeField] TMPro.TextMeshPro emptyLabel;
        [SerializeField] BoxCollider2D clickCollider;

        int _slotIndex;
        bool _hasTower;

        void Awake()
        {
            if (platformRenderer == null) platformRenderer = FindChild<SpriteRenderer>("Platform");
            if (selectionGlow == null) selectionGlow = FindChild<SpriteRenderer>("SelectionGlow");
            if (rangeRing == null) rangeRing = FindChild<SpriteRenderer>("RangeRing");
            if (nameLabel == null) nameLabel = FindChild<TMPro.TextMeshPro>("Name");
            if (levelLabel == null) levelLabel = FindChild<TMPro.TextMeshPro>("Level");
            if (emptyLabel == null) emptyLabel = FindChild<TMPro.TextMeshPro>("Empty");
            if (clickCollider == null) clickCollider = GetComponent<BoxCollider2D>();

            // Create icon renderer if not present
            if (iconRenderer == null)
            {
                var iconT = transform.Find("Icon");
                if (iconT != null)
                {
                    iconRenderer = iconT.GetComponent<SpriteRenderer>();
                }
                else
                {
                    var iconGo = new GameObject("Icon");
                    iconGo.transform.SetParent(transform);
                    iconGo.transform.localPosition = new Vector3(0, 0.05f, 0);
                    iconRenderer = iconGo.AddComponent<SpriteRenderer>();
                    iconRenderer.sortingOrder = 4;
                    iconGo.SetActive(false);
                }
            }
        }

        T FindChild<T>(string childName) where T : Component
        {
            var t = transform.Find(childName);
            return t != null ? t.GetComponent<T>() : null;
        }

        public void Initialize(int index)
        {
            _slotIndex = index;

            float platformSize = BattlefieldRenderer.GameToWorldScale(60f);
            if (platformRenderer)
            {
                platformRenderer.transform.localScale = new Vector3(platformSize, platformSize, 1f);
                platformRenderer.color = new Color(0.04f, 0.08f, 0.13f, 0.5f);
            }

            if (selectionGlow)
            {
                selectionGlow.gameObject.SetActive(false);
                selectionGlow.transform.localScale = new Vector3(platformSize * 1.15f, platformSize * 1.15f, 1f);
            }
            if (rangeRing) rangeRing.gameObject.SetActive(false);
            if (attackFlash) attackFlash.gameObject.SetActive(false);

            // Position labels so they don't overlap
            if (nameLabel)
            {
                nameLabel.transform.localPosition = new Vector3(0, 0.15f, 0);
                nameLabel.rectTransform.sizeDelta = new Vector2(2f, 0.4f);
                nameLabel.enableAutoSizing = true;
                nameLabel.fontSizeMin = 0.5f;
                nameLabel.fontSizeMax = 2f;
            }
            if (levelLabel)
            {
                levelLabel.transform.localPosition = new Vector3(0, -0.25f, 0);
                levelLabel.rectTransform.sizeDelta = new Vector2(2f, 0.3f);
                levelLabel.enableAutoSizing = true;
                levelLabel.fontSizeMin = 0.5f;
                levelLabel.fontSizeMax = 1.5f;
            }
            if (emptyLabel)
            {
                emptyLabel.text = "+";
                emptyLabel.color = new Color(0.12f, 0.22f, 0.35f, 0.6f);
                emptyLabel.transform.localPosition = Vector3.zero;
            }

            if (clickCollider)
            {
                clickCollider.size = new Vector2(platformSize, platformSize);
            }
        }

        void OnMouseDown()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnSlotPress(_slotIndex);
        }

        public void UpdateView(TowerInstance tower, bool selected, List<TowerAttackFrame> attackFrames, BuffData buff)
        {
            _hasTower = tower != null;

            if (emptyLabel) emptyLabel.gameObject.SetActive(!_hasTower);

            if (!_hasTower)
            {
                if (iconRenderer) iconRenderer.gameObject.SetActive(false);
                if (nameLabel) nameLabel.gameObject.SetActive(false);
                if (levelLabel) levelLabel.gameObject.SetActive(false);
                if (gradeIndicator) gradeIndicator.gameObject.SetActive(false);
                if (selectionGlow) selectionGlow.gameObject.SetActive(false);
                if (rangeRing) rangeRing.gameObject.SetActive(false);
                if (attackFlash) attackFlash.gameObject.SetActive(false);
                if (platformRenderer) platformRenderer.color = new Color(0.04f, 0.08f, 0.13f, 0.5f);
                return;
            }

            var def = GameData.DictGet(GameData.UNIT_DEFS, tower.id);
            if (def == null) return;
            var gradeInfo = GameData.DictGet(GameData.GRADES, def.grade);
            if (gradeInfo == null) return;

            // Platform
            if (platformRenderer)
            {
                platformRenderer.color = selected
                    ? new Color(0.1f, 0.07f, 0f, 1f)
                    : new Color(gradeInfo.bgColor.r, gradeInfo.bgColor.g, gradeInfo.bgColor.b, 1f);
            }

            // Character sprite from sprite sheet
            if (iconRenderer)
            {
                var unitSprite = SpriteManager.GetUnitSprite(tower.id);
                if (unitSprite != null)
                {
                    iconRenderer.gameObject.SetActive(true);
                    iconRenderer.sprite = unitSprite;
                    iconRenderer.color = Color.white;
                    float spriteScale = BattlefieldRenderer.GameToWorldScale(50f) /
                        Mathf.Max(unitSprite.bounds.size.x, unitSprite.bounds.size.y);
                    iconRenderer.transform.localScale = Vector3.one * spriteScale;
                }
                else
                {
                    iconRenderer.gameObject.SetActive(false);
                }
            }

            // Selection glow
            if (selectionGlow)
            {
                selectionGlow.gameObject.SetActive(selected);
                if (selected)
                    selectionGlow.color = new Color(gradeInfo.color.r, gradeInfo.color.g, gradeInfo.color.b, 0.3f);
            }

            // Name & Level
            if (nameLabel)
            {
                nameLabel.gameObject.SetActive(true);
                nameLabel.text = def.name;
                nameLabel.color = gradeInfo.color;
            }

            if (levelLabel)
            {
                levelLabel.gameObject.SetActive(true);
                levelLabel.text = $"Lv{tower.level}";
                levelLabel.color = Color.white;
            }

            // Grade indicator
            if (gradeIndicator)
            {
                gradeIndicator.gameObject.SetActive(true);
                gradeIndicator.color = gradeInfo.color;
            }

            // Range ring
            if (rangeRing)
            {
                rangeRing.gameObject.SetActive(selected);
                if (selected)
                {
                    float rangeWorld = BattlefieldRenderer.GameToWorldScale(def.range * 0.55f * 2f);
                    rangeRing.transform.localScale = new Vector3(rangeWorld, rangeWorld, 1f);
                    rangeRing.color = new Color(def.color.r, def.color.g, def.color.b, 0.18f);
                }
            }

            // Attack flash
            if (attackFlash && attackFrames != null)
            {
                var frame = attackFrames.FirstOrDefault(f => f.slotIndex == _slotIndex);
                if (frame != null)
                {
                    attackFlash.gameObject.SetActive(true);
                    float progress = 1 - frame.ttl / frame.maxTtl;
                    float alpha = Mathf.Clamp01(0.5f - progress * 0.5f);
                    attackFlash.color = new Color(1f, 1f, 1f, alpha);
                    float flashScale = BattlefieldRenderer.GameToWorldScale((22 + progress * 6) * 2f);
                    attackFlash.transform.localScale = Vector3.one * flashScale;
                }
                else
                {
                    attackFlash.gameObject.SetActive(false);
                }
            }
        }
    }
}
