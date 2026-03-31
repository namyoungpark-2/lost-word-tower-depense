using UnityEngine;
using RandomTD.Data;

namespace RandomTD.Core
{
    public static class PathSystem
    {
        static float[] _segLens;
        static float _totalLen;

        static PathSystem()
        {
            var wp = GameData.PATH_WAYPOINTS;
            _segLens = new float[wp.Length - 1];
            _totalLen = 0f;
            for (int i = 0; i < _segLens.Length; i++)
            {
                _segLens[i] = Vector2.Distance(wp[i], wp[i + 1]);
                _totalLen += _segLens[i];
            }
        }

        public static float TotalLength => _totalLen;
        public static float[] SegmentLengths => _segLens;

        public static (float x, float y, int seg) PositionOnPath(float traveled)
        {
            var wp = GameData.PATH_WAYPOINTS;
            float rem = Mathf.Clamp(traveled, 0, _totalLen);
            for (int i = 0; i < _segLens.Length; i++)
            {
                if (rem <= _segLens[i])
                {
                    float t = rem / _segLens[i];
                    Vector2 a = wp[i], b = wp[i + 1];
                    return (a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t, i);
                }
                rem -= _segLens[i];
            }
            var last = wp[wp.Length - 1];
            return (last.x, last.y, _segLens.Length - 1);
        }
    }
}
