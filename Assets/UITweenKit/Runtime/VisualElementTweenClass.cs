using UnityEngine.UIElements;

namespace UITweenKit
{
    public static class VisualElementTweenClass
    {
        public static Tween AddClassAnimated(this VisualElement ve, string className, float duration)
        {
            float startOpacity = ve.resolvedStyle.opacity;
            ve.AddToClassList(className);
            return ve.TweenFade(startOpacity, duration).From(startOpacity * 0.4f).SetEase(Ease.OutQuad);
        }

        public static Tween RemoveClassAnimated(this VisualElement ve, string className, float duration)
        {
            float startOpacity = ve.resolvedStyle.opacity;
            var tween = ve.TweenFade(startOpacity, duration).From(startOpacity * 0.4f).SetEase(Ease.OutQuad);
            tween.OnComplete(() => ve.RemoveFromClassList(className));
            return tween;
        }
    }
}
