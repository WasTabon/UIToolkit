using UnityEngine;
using UnityEngine.UIElements;

namespace UITweenKit
{
    public static class VisualElementTweenJuice
    {
        public static Tween TweenShakePosition(this VisualElement ve, float strength, float duration, int frequency = 20, bool fadeOut = true)
        {
            float baseX = 0f;
            float baseY = 0f;
            bool captured = false;
            int lastStep = -1;
            Vector2 dir = Vector2.zero;
            int steps = Mathf.RoundToInt(Mathf.Max(1f, frequency * duration));

            var tween = UITween.To(() => 0f, p =>
            {
                if (!captured)
                {
                    baseX = ve.resolvedStyle.translate.x;
                    baseY = ve.resolvedStyle.translate.y;
                    captured = true;
                }
                int step = Mathf.Min(steps - 1, Mathf.RoundToInt(p * steps));
                if (step != lastStep)
                {
                    lastStep = step;
                    dir = Random.insideUnitCircle;
                }
                float amp = strength * (fadeOut ? 1f - p : 1f);
                ve.style.translate = new Translate(baseX + dir.x * amp, baseY + dir.y * amp, 0f);
            }, 1f, duration).SetEase(Ease.Linear).SetTarget(ve);

            tween.OnComplete(() => ve.style.translate = new Translate(baseX, baseY, 0f));
            tween.OnKill(() => { if (captured) ve.style.translate = new Translate(baseX, baseY, 0f); });
            return tween;
        }

        public static Tween TweenShakeScale(this VisualElement ve, float strength, float duration, int frequency = 20, bool fadeOut = true)
        {
            Vector3 baseScale = new Vector3(1f, 1f, 1f);
            bool captured = false;
            int lastStep = -1;
            Vector2 dir = Vector2.zero;
            int steps = Mathf.RoundToInt(Mathf.Max(1f, frequency * duration));

            var tween = UITween.To(() => 0f, p =>
            {
                if (!captured)
                {
                    baseScale = ve.resolvedStyle.scale.value;
                    captured = true;
                }
                int step = Mathf.Min(steps - 1, Mathf.RoundToInt(p * steps));
                if (step != lastStep)
                {
                    lastStep = step;
                    dir = Random.insideUnitCircle;
                }
                float amp = strength * (fadeOut ? 1f - p : 1f);
                ve.style.scale = new Scale(new Vector3(baseScale.x + dir.x * amp, baseScale.y + dir.y * amp, baseScale.z));
            }, 1f, duration).SetEase(Ease.Linear).SetTarget(ve);

            tween.OnComplete(() => ve.style.scale = new Scale(baseScale));
            tween.OnKill(() => { if (captured) ve.style.scale = new Scale(baseScale); });
            return tween;
        }

        public static Tween TweenShakeRotation(this VisualElement ve, float strength, float duration, int frequency = 20, bool fadeOut = true)
        {
            float baseAngle = 0f;
            bool captured = false;
            int lastStep = -1;
            float dir = 0f;
            int steps = Mathf.RoundToInt(Mathf.Max(1f, frequency * duration));

            var tween = UITween.To(() => 0f, p =>
            {
                if (!captured)
                {
                    baseAngle = ve.resolvedStyle.rotate.angle.value;
                    captured = true;
                }
                int step = Mathf.Min(steps - 1, Mathf.RoundToInt(p * steps));
                if (step != lastStep)
                {
                    lastStep = step;
                    dir = Random.Range(-1f, 1f);
                }
                float amp = strength * (fadeOut ? 1f - p : 1f);
                ve.style.rotate = new Rotate(new Angle(baseAngle + dir * amp, AngleUnit.Degree));
            }, 1f, duration).SetEase(Ease.Linear).SetTarget(ve);

            tween.OnComplete(() => ve.style.rotate = new Rotate(new Angle(baseAngle, AngleUnit.Degree)));
            tween.OnKill(() => { if (captured) ve.style.rotate = new Rotate(new Angle(baseAngle, AngleUnit.Degree)); });
            return tween;
        }

        public static Tween TweenPunchScale(this VisualElement ve, float punch, float duration)
        {
            Vector3 baseScale = new Vector3(1f, 1f, 1f);
            bool captured = false;

            var tween = UITween.To(() => 0f, p =>
            {
                if (!captured)
                {
                    baseScale = ve.resolvedStyle.scale.value;
                    captured = true;
                }
                float offset = punch * Mathf.Sin(p * Mathf.PI * 3f) * (1f - p);
                ve.style.scale = new Scale(new Vector3(baseScale.x + offset, baseScale.y + offset, baseScale.z));
            }, 1f, duration).SetEase(Ease.Linear).SetTarget(ve);

            tween.OnComplete(() => ve.style.scale = new Scale(baseScale));
            tween.OnKill(() => { if (captured) ve.style.scale = new Scale(baseScale); });
            return tween;
        }

        public static Tween TweenPunchPosition(this VisualElement ve, Vector2 punch, float duration)
        {
            float baseX = 0f;
            float baseY = 0f;
            bool captured = false;

            var tween = UITween.To(() => 0f, p =>
            {
                if (!captured)
                {
                    baseX = ve.resolvedStyle.translate.x;
                    baseY = ve.resolvedStyle.translate.y;
                    captured = true;
                }
                float factor = Mathf.Sin(p * Mathf.PI * 3f) * (1f - p);
                ve.style.translate = new Translate(baseX + punch.x * factor, baseY + punch.y * factor, 0f);
            }, 1f, duration).SetEase(Ease.Linear).SetTarget(ve);

            tween.OnComplete(() => ve.style.translate = new Translate(baseX, baseY, 0f));
            tween.OnKill(() => { if (captured) ve.style.translate = new Translate(baseX, baseY, 0f); });
            return tween;
        }

        public static Tween TweenPunchRotation(this VisualElement ve, float punch, float duration)
        {
            float baseAngle = 0f;
            bool captured = false;

            var tween = UITween.To(() => 0f, p =>
            {
                if (!captured)
                {
                    baseAngle = ve.resolvedStyle.rotate.angle.value;
                    captured = true;
                }
                float offset = punch * Mathf.Sin(p * Mathf.PI * 3f) * (1f - p);
                ve.style.rotate = new Rotate(new Angle(baseAngle + offset, AngleUnit.Degree));
            }, 1f, duration).SetEase(Ease.Linear).SetTarget(ve);

            tween.OnComplete(() => ve.style.rotate = new Rotate(new Angle(baseAngle, AngleUnit.Degree)));
            tween.OnKill(() => { if (captured) ve.style.rotate = new Rotate(new Angle(baseAngle, AngleUnit.Degree)); });
            return tween;
        }

        public static Tween TweenPop(this VisualElement ve, float duration)
        {
            return ve.TweenScale(new Vector2(1f, 1f), duration).From(new Vector2(0f, 0f)).SetEase(Ease.OutBack);
        }

        public static Tween TweenPulse(this VisualElement ve, float scale, float duration)
        {
            return ve.TweenScale(new Vector2(scale, scale), duration).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
        }

        public static Tween TweenFlash(this VisualElement ve, Color color, float duration)
        {
            return ve.TweenColor(color, duration * 0.5f).SetEase(Ease.InOutQuad).SetLoops(2, LoopType.Yoyo);
        }

        public static Tween TweenSlideIn(this VisualElement ve, SlideEdge from, float duration)
        {
            Vector2 offset = OffscreenOffset(ve, from);
            return ve.TweenMove(new Vector2(0f, 0f), duration).From(offset).SetEase(Ease.OutCubic);
        }

        public static Tween TweenSlideOut(this VisualElement ve, SlideEdge to, float duration)
        {
            Vector2 offset = OffscreenOffset(ve, to);
            return ve.TweenMove(offset, duration).SetEase(Ease.InCubic);
        }

        public static Tween TweenTypewriter(this VisualElement ve, string text, float duration)
        {
            var textElement = ve as TextElement;
            if (textElement == null)
            {
                return null;
            }
            int total = text != null ? text.Length : 0;
            var tween = UITween.To(() => 0, count =>
            {
                int c = Mathf.Clamp(count, 0, total);
                textElement.text = total > 0 ? text.Substring(0, c) : "";
            }, total, duration).SetEase(Ease.Linear).SetTarget(ve);
            return tween;
        }

        static Vector2 OffscreenOffset(VisualElement ve, SlideEdge edge)
        {
            float w = ve.resolvedStyle.width;
            float h = ve.resolvedStyle.height;
            float marginW = w + 40f;
            float marginH = h + 40f;
            switch (edge)
            {
                case SlideEdge.Top:
                    return new Vector2(0f, -marginH);
                case SlideEdge.Bottom:
                    return new Vector2(0f, marginH);
                case SlideEdge.Left:
                    return new Vector2(-marginW, 0f);
                case SlideEdge.Right:
                    return new Vector2(marginW, 0f);
                default:
                    return Vector2.zero;
            }
        }
    }
}
