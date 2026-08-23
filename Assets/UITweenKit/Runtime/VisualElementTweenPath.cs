using UnityEngine;
using UnityEngine.UIElements;

namespace UITweenKit
{
    public static class VisualElementTweenPath
    {
        public static Tween TweenPath(this VisualElement ve, Vector2[] points, float duration, bool smooth = false)
        {
            if (points == null || points.Length == 0)
            {
                return ve.TweenMove(new Vector2(0f, 0f), duration);
            }

            var tween = UITween.To(() => 0f, p =>
            {
                Vector2 pos = smooth ? SampleCatmullRom(points, p) : SampleLinear(points, p);
                ve.style.translate = new Translate(pos.x, pos.y, 0f);
            }, 1f, duration).SetEase(Ease.Linear).SetTarget(ve);

            return tween;
        }

        static Vector2 SampleLinear(Vector2[] points, float t)
        {
            if (points.Length == 1)
            {
                return points[0];
            }
            float scaled = Mathf.Clamp01(t) * (points.Length - 1);
            int i = Mathf.Min(points.Length - 2, (int)scaled);
            float local = scaled - i;
            return Vector2.LerpUnclamped(points[i], points[i + 1], local);
        }

        static Vector2 SampleCatmullRom(Vector2[] points, float t)
        {
            if (points.Length == 1)
            {
                return points[0];
            }
            if (points.Length == 2)
            {
                return Vector2.LerpUnclamped(points[0], points[1], Mathf.Clamp01(t));
            }

            int segments = points.Length - 1;
            float scaled = Mathf.Clamp01(t) * segments;
            int seg = Mathf.Min(segments - 1, (int)scaled);
            float local = scaled - seg;

            Vector2 p0 = points[Mathf.Max(0, seg - 1)];
            Vector2 p1 = points[seg];
            Vector2 p2 = points[seg + 1];
            Vector2 p3 = points[Mathf.Min(points.Length - 1, seg + 2)];

            return CatmullRom(p0, p1, p2, p3, local);
        }

        static Vector2 CatmullRom(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
        {
            float t2 = t * t;
            float t3 = t2 * t;
            float x = 0.5f * ((2f * p1.x) + (-p0.x + p2.x) * t + (2f * p0.x - 5f * p1.x + 4f * p2.x - p3.x) * t2 + (-p0.x + 3f * p1.x - 3f * p2.x + p3.x) * t3);
            float y = 0.5f * ((2f * p1.y) + (-p0.y + p2.y) * t + (2f * p0.y - 5f * p1.y + 4f * p2.y - p3.y) * t2 + (-p0.y + 3f * p1.y - 3f * p2.y + p3.y) * t3);
            return new Vector2(x, y);
        }
    }
}
