using UnityEngine;
using UnityEngine.UIElements;

namespace UITweenKit
{
    public static class VisualElementTween
    {
        public static Tween<float> TweenFade(this VisualElement ve, float to, float duration)
        {
            return UITween.To(
                () => ve.resolvedStyle.opacity,
                v => ve.style.opacity = v,
                to, duration).SetTarget(ve);
        }

        public static Tween<float> TweenFadeIn(this VisualElement ve, float duration)
        {
            return ve.TweenFade(1f, duration).From(0f);
        }

        public static Tween<float> TweenFadeOut(this VisualElement ve, float duration)
        {
            return ve.TweenFade(0f, duration);
        }

        public static Tween<float> TweenMoveX(this VisualElement ve, float to, float duration)
        {
            return UITween.To(
                () => ve.resolvedStyle.translate.x,
                v =>
                {
                    float y = ve.resolvedStyle.translate.y;
                    ve.style.translate = new Translate(v, y, 0f);
                },
                to, duration).SetTarget(ve);
        }

        public static Tween<float> TweenMoveY(this VisualElement ve, float to, float duration)
        {
            return UITween.To(
                () => ve.resolvedStyle.translate.y,
                v =>
                {
                    float x = ve.resolvedStyle.translate.x;
                    ve.style.translate = new Translate(x, v, 0f);
                },
                to, duration).SetTarget(ve);
        }

        public static Tween<Vector2> TweenMove(this VisualElement ve, Vector2 to, float duration)
        {
            return UITween.To(
                () => new Vector2(ve.resolvedStyle.translate.x, ve.resolvedStyle.translate.y),
                v => ve.style.translate = new Translate(v.x, v.y, 0f),
                to, duration).SetTarget(ve);
        }

        public static Tween<Vector2> TweenScale(this VisualElement ve, float uniform, float duration)
        {
            return ve.TweenScale(new Vector2(uniform, uniform), duration);
        }

        public static Tween<Vector2> TweenScale(this VisualElement ve, Vector2 to, float duration)
        {
            return UITween.To(
                () =>
                {
                    Vector3 s = ve.resolvedStyle.scale.value;
                    return new Vector2(s.x, s.y);
                },
                v => ve.style.scale = new Scale(new Vector3(v.x, v.y, 1f)),
                to, duration).SetTarget(ve);
        }

        public static Tween<float> TweenRotate(this VisualElement ve, float degrees, float duration)
        {
            return UITween.To(
                () => ve.resolvedStyle.rotate.angle.value,
                v => ve.style.rotate = new Rotate(new Angle(v, AngleUnit.Degree)),
                degrees, duration).SetTarget(ve);
        }

        public static Tween<Color> TweenColor(this VisualElement ve, Color to, float duration)
        {
            return UITween.To(
                () => ve.resolvedStyle.backgroundColor,
                v => ve.style.backgroundColor = v,
                to, duration).SetTarget(ve);
        }

        public static Tween<Color> TweenTextColor(this VisualElement ve, Color to, float duration)
        {
            return UITween.To(
                () => ve.resolvedStyle.color,
                v => ve.style.color = v,
                to, duration).SetTarget(ve);
        }
    }
}
