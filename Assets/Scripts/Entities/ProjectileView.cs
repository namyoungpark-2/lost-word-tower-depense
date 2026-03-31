using UnityEngine;
using RandomTD.Core;
using RandomTD.Data;
using RandomTD.Rendering;

namespace RandomTD.Entities
{
    public class ProjectileView : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] SpriteRenderer mainRenderer;
        [SerializeField] SpriteRenderer glowRenderer;
        [SerializeField] TrailRenderer trail;

        int _id;
        string _projType;

        void Awake()
        {
            if (mainRenderer == null)
            {
                var body = transform.Find("Body");
                if (body != null) mainRenderer = body.GetComponent<SpriteRenderer>();
            }
            if (glowRenderer == null)
            {
                var glow = transform.Find("Glow");
                if (glow != null) glowRenderer = glow.GetComponent<SpriteRenderer>();
            }
        }

        public void Initialize(ProjectileInstance p)
        {
            _id = p.id;
            transform.position = BattlefieldRenderer.GameToWorld(p.x, p.y);

            if (GameData.UNIT_DEFS.TryGetValue(p.defId, out var def))
            {
                _projType = def.projectileType;
                float baseScale = BattlefieldRenderer.GameToWorldScale(10f);

                if (mainRenderer)
                {
                    mainRenderer.color = p.color;
                    mainRenderer.transform.localScale = Vector3.one * baseScale;
                }

                if (glowRenderer)
                {
                    glowRenderer.color = new Color(p.color.r, p.color.g, p.color.b, 0.3f);
                    glowRenderer.transform.localScale = Vector3.one * baseScale * 1.8f;
                }

                if (trail)
                {
                    bool hasTrail = _projType != GameData.PT_MELEE && _projType != GameData.PT_BULLET;
                    trail.enabled = hasTrail;
                    if (hasTrail)
                    {
                        trail.startColor = new Color(p.color.r, p.color.g, p.color.b, 0.5f);
                        trail.endColor = new Color(p.color.r, p.color.g, p.color.b, 0f);
                        trail.startWidth = baseScale * 0.5f;
                        trail.endWidth = 0f;
                    }
                }
            }
        }

        public void UpdateView(ProjectileInstance p)
        {
            transform.position = BattlefieldRenderer.GameToWorld(p.x, p.y);
        }
    }
}
