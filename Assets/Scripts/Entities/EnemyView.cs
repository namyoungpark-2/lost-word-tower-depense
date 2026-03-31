using UnityEngine;
using RandomTD.Core;
using RandomTD.Data;
using RandomTD.Rendering;

namespace RandomTD.Entities
{
    public class EnemyView : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] SpriteRenderer bodyRenderer;
        [SerializeField] SpriteRenderer shadowRenderer;
        [SerializeField] Transform hpBarFill;
        [SerializeField] SpriteRenderer hpBarBg;
        [SerializeField] SpriteRenderer hpBarFillRenderer;
        [SerializeField] SpriteRenderer bossRing;
        [SerializeField] SpriteRenderer slowIndicator;
        [SerializeField] TMPro.TextMeshPro bossLabel;

        Color _baseColor;
        int _uid;
        bool _isBoss;

        void Awake()
        {
            if (bodyRenderer == null) bodyRenderer = FindChild<SpriteRenderer>("Body");
            if (shadowRenderer == null) shadowRenderer = FindChild<SpriteRenderer>("Shadow");
            var hpBg = transform.Find("HpBarBg");
            if (hpBg != null)
            {
                if (hpBarBg == null) hpBarBg = hpBg.GetComponent<SpriteRenderer>();
                var fill = hpBg.Find("HpBarFill");
                if (fill != null)
                {
                    if (hpBarFill == null) hpBarFill = fill;
                    if (hpBarFillRenderer == null) hpBarFillRenderer = fill.GetComponent<SpriteRenderer>();
                }
            }
        }

        T FindChild<T>(string childName) where T : Component
        {
            var t = transform.Find(childName);
            return t != null ? t.GetComponent<T>() : null;
        }

        public void Initialize(EnemyInstance e)
        {
            _uid = e.uid;
            _baseColor = e.color;
            _isBoss = e.boss;

            if (bodyRenderer)
            {
                // Try to use sprite sheet enemy sprite
                var enemySprite = Data.SpriteManager.GetEnemySprite();
                if (enemySprite != null)
                {
                    bodyRenderer.sprite = enemySprite;
                    bodyRenderer.color = Color.white;
                    float targetSize = BattlefieldRenderer.GameToWorldScale(e.radius * 2f);
                    float spriteMax = Mathf.Max(enemySprite.bounds.size.x, enemySprite.bounds.size.y);
                    float scale = targetSize / spriteMax;
                    bodyRenderer.transform.localScale = Vector3.one * scale;
                    if (e.boss) bodyRenderer.transform.localScale *= 1.5f;
                }
                else
                {
                    bodyRenderer.color = e.color;
                    float worldRadius = BattlefieldRenderer.GameToWorldScale(e.radius * 2f);
                    bodyRenderer.transform.localScale = Vector3.one * worldRadius;
                }
            }

            if (shadowRenderer)
            {
                shadowRenderer.color = new Color(0, 0, 0, 0.3f);
                float shadowScale = BattlefieldRenderer.GameToWorldScale(e.radius * 1.4f);
                shadowRenderer.transform.localScale = new Vector3(shadowScale, shadowScale * 0.3f, 1);
                shadowRenderer.transform.localPosition = new Vector3(0, -BattlefieldRenderer.GameToWorldScale(e.radius + 2), 0.01f);
            }

            if (bossRing)
            {
                bossRing.gameObject.SetActive(e.boss);
                if (e.boss)
                {
                    bossRing.color = new Color(1f, 0.8f, 0.27f, 0.2f);
                    float ringScale = BattlefieldRenderer.GameToWorldScale((e.radius + 12) * 2f);
                    bossRing.transform.localScale = Vector3.one * ringScale;
                }
            }

            if (bossLabel)
            {
                bossLabel.gameObject.SetActive(e.boss);
                if (e.boss)
                {
                    bossLabel.text = "BOSS";
                    bossLabel.color = new Color(1f, 0.8f, 0.27f, 0.95f);
                }
            }

            if (slowIndicator) slowIndicator.gameObject.SetActive(false);
        }

        public void UpdateView(EnemyInstance e)
        {
            transform.position = BattlefieldRenderer.GameToWorld(e.x, e.y);

            if (bodyRenderer)
            {
                bool hasCustomSprite = Data.SpriteManager.GetEnemySprite() != null;
                if (hasCustomSprite)
                    bodyRenderer.color = e.hitFlash > 0 ? Color.red : Color.white;
                else
                    bodyRenderer.color = e.hitFlash > 0 ? Color.white : _baseColor;
            }

            // HP bar
            float hpRatio = Mathf.Clamp01(e.hp / e.maxHp);
            if (hpBarFill)
            {
                hpBarFill.localScale = new Vector3(hpRatio, 1f, 1f);
            }
            if (hpBarFillRenderer)
            {
                hpBarFillRenderer.color = HpColor(hpRatio);
            }

            // Slow indicator
            if (slowIndicator)
            {
                slowIndicator.gameObject.SetActive(e.slowTimer > 0);
            }
        }

        static Color HpColor(float ratio)
        {
            if (ratio > 0.6f) return new Color(0.2f, 0.93f, 0.47f);
            if (ratio > 0.3f) return new Color(1f, 0.8f, 0f);
            return new Color(1f, 0.2f, 0.2f);
        }
    }
}
