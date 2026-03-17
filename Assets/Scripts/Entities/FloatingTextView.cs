using UnityEngine;

namespace RandomTD.Entities
{
    public class FloatingTextView : MonoBehaviour
    {
        [SerializeField] TMPro.TextMeshPro textMesh;

        float _lifetime;
        float _elapsed;
        Vector3 _startPos;
        Color _baseColor;
        const float FLOAT_HEIGHT = 0.5f;

        public bool IsExpired => _elapsed >= _lifetime;

        public void Setup(string text, Color color, Vector3 worldPos, float lifetime, float fontSize = 16f)
        {
            _lifetime = lifetime;
            _elapsed = 0f;
            _startPos = worldPos;
            _baseColor = color;

            transform.position = worldPos;

            if (textMesh == null) textMesh = GetComponent<TMPro.TextMeshPro>();
            if (textMesh)
            {
                textMesh.text = text;
                textMesh.color = color;
                textMesh.fontSize = fontSize * 0.15f;
                textMesh.alignment = TMPro.TextAlignmentOptions.Center;
                textMesh.sortingOrder = 100;
            }
        }

        void Update()
        {
            _elapsed += Time.deltaTime;
            if (_elapsed >= _lifetime) { Destroy(gameObject); return; }

            float progress = _elapsed / _lifetime;
            float yOffset = progress * FLOAT_HEIGHT;
            transform.position = _startPos + Vector3.up * yOffset;

            if (textMesh)
            {
                float alpha = Mathf.Clamp01(1f - progress * 0.8f);
                textMesh.color = new Color(_baseColor.r, _baseColor.g, _baseColor.b, alpha);
            }
        }
    }
}
