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

        public void Initialize(EnemyInstance e)
        {
            _uid = e.uid;
            _baseColor = e.color;
            _isBoss = e.boss;

            if (bodyRenderer)
            {
                bodyRenderer.color = e.color;
                float worldRadius = BattlefieldRenderer.GameToWorldScale(e.radius * 2f);
                bodyRenderer.transform.localScale = Vector3.one * worldRadius;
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
