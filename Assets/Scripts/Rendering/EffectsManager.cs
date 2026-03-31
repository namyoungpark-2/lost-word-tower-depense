using UnityEngine;
using System.Collections.Generic;
using RandomTD.Core;
using RandomTD.Data;

namespace RandomTD.Rendering
{
    public class EffectsManager : MonoBehaviour
    {
        [Header("Chain Lightning")]
        [SerializeField] Material chainLineMaterial;
        [SerializeField] int chainLinePoolSize = 10;

        [Header("Impact Effects")]
        [SerializeField] GameObject impactPrefab;
        [SerializeField] ParticleSystem explosionParticle;
        [SerializeField] Transform effectContainer;

        readonly List<LineRenderer> _chainLinePool = new List<LineRenderer>();
        int _chainLineUsed;

        void Start()
        {
            for (int i = 0; i < chainLinePoolSize; i++)
            {
                var go = new GameObject($"ChainLine_{i}");
                go.transform.SetParent(effectContainer ?? transform);
                var lr = go.AddComponent<LineRenderer>();
                lr.positionCount = 2;
                lr.startWidth = 0.06f;
                lr.endWidth = 0.03f;
                lr.material = chainLineMaterial;
                lr.useWorldSpace = true;
                lr.enabled = false;
                _chainLinePool.Add(lr);
            }
        }

        public void UpdateEffects(GameSnapshot snapshot)
        {
            if (snapshot == null) return;
            UpdateChainLightning(snapshot.chains);
            UpdateImpacts(snapshot.impacts);
        }

        void UpdateChainLightning(List<ChainInstance> chains)
        {
            for (int i = 0; i < _chainLinePool.Count; i++)
                _chainLinePool[i].enabled = false;
            _chainLineUsed = 0;

            if (chains == null) return;
            foreach (var ch in chains)
            {
                if (_chainLineUsed >= _chainLinePool.Count) break;
                var lr = _chainLinePool[_chainLineUsed++];
                lr.enabled = true;
                float opacity = Mathf.Clamp01(ch.ttl / ch.maxTtl) * 0.8f;
                lr.startColor = new Color(ch.color.r, ch.color.g, ch.color.b, opacity);
                lr.endColor = new Color(1f, 1f, 1f, opacity * 0.8f);
                lr.SetPosition(0, BattlefieldRenderer.GameToWorld(ch.x1, ch.y1));
                lr.SetPosition(1, BattlefieldRenderer.GameToWorld(ch.x2, ch.y2));
            }
        }

        void UpdateImpacts(List<ImpactEffect> impacts)
        {
            if (impacts == null) return;
            foreach (var imp in impacts)
            {
                if (imp.lottieEffect && (imp.type == "kill" || imp.type == "bossKill") && imp.ttl >= imp.maxTtl - 0.02f)
                {
                    SpawnExplosion(imp);
                }
            }
        }

        void SpawnExplosion(ImpactEffect imp)
        {
            if (explosionParticle == null) return;
            var pos = BattlefieldRenderer.GameToWorld(imp.x, imp.y);
            var particle = Instantiate(explosionParticle, pos, Quaternion.identity, effectContainer ?? transform);
            float scale = imp.type == "bossKill" ? 2f : 1f;
            particle.transform.localScale = Vector3.one * scale;

            var main = particle.main;
            main.startColor = imp.color;
            particle.Play();
            Destroy(particle.gameObject, main.duration + main.startLifetime.constantMax);
        }
    }
}
