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

        public void Initialize(int index)
        {
            _slotIndex = index;

            float platformSize = BattlefieldRenderer.GameToWorldScale(60f);
            if (platformRenderer)
            {
                platformRenderer.transform.localScale = new Vector3(platformSize, platformSize, 1f);
                platformRenderer.color = new Color(0.04f, 0.08f, 0.13f, 0.5f);
            }

            if (selectionGlow) selectionGlow.gameObject.SetActive(false);
            if (rangeRing) rangeRing.gameObject.SetActive(false);
            if (attackFlash) attackFlash.gameObject.SetActive(false);

            if (emptyLabel)
            {
                emptyLabel.text = "+";
                emptyLabel.color = new Color(0.12f, 0.22f, 0.35f, 0.6f);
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

            var def = GameData.UNIT_DEFS.GetValueOrDefault(tower.id);
            if (def == null) return;
            var gradeInfo = GameData.GRADES.GetValueOrDefault(def.grade);
            if (gradeInfo == null) return;

            // Platform
            if (platformRenderer)
            {
                platformRenderer.color = selected
                    ? new Color(0.1f, 0.07f, 0f, 1f)
                    : new Color(gradeInfo.bgColor.r, gradeInfo.bgColor.g, gradeInfo.bgColor.b, 1f);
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
