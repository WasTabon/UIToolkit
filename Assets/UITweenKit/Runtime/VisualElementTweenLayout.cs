using UnityEngine;
using UnityEngine.UIElements;

namespace UITweenKit
{
    public static class VisualElementTweenLayout
    {
        public static Tween<float> TweenLeft(this VisualElement ve, float to, float duration)
        {
            return UITween.To(
                () => ve.resolvedStyle.left,
                v => ve.style.left = v,
                to, duration).SetTarget(ve);
        }

        public static Tween<float> TweenTop(this VisualElement ve, float to, float duration)
        {
            return UITween.To(
                () => ve.resolvedStyle.top,
                v => ve.style.top = v,
                to, duration).SetTarget(ve);
        }

        public static Tween<float> TweenRight(this VisualElement ve, float to, float duration)
        {
            return UITween.To(
                () => ve.resolvedStyle.right,
                v => ve.style.right = v,
                to, duration).SetTarget(ve);
        }

        public static Tween<float> TweenBottom(this VisualElement ve, float to, float duration)
        {
            return UITween.To(
                () => ve.resolvedStyle.bottom,
                v => ve.style.bottom = v,
                to, duration).SetTarget(ve);
        }

        public static Tween<Vector2> TweenPosition(this VisualElement ve, Vector2 to, float duration)
        {
            return UITween.To(
                () => new Vector2(ve.resolvedStyle.left, ve.resolvedStyle.top),
                v =>
                {
                    ve.style.left = v.x;
                    ve.style.top = v.y;
                },
                to, duration).SetTarget(ve);
        }

        public static Tween<float> TweenWidth(this VisualElement ve, float to, float duration)
        {
            return UITween.To(
                () => ve.resolvedStyle.width,
                v => ve.style.width = v,
                to, duration).SetTarget(ve);
        }

        public static Tween<float> TweenHeight(this VisualElement ve, float to, float duration)
        {
            return UITween.To(
                () => ve.resolvedStyle.height,
                v => ve.style.height = v,
                to, duration).SetTarget(ve);
        }

        public static Tween<Vector2> TweenSize(this VisualElement ve, Vector2 to, float duration)
        {
            return UITween.To(
                () => new Vector2(ve.resolvedStyle.width, ve.resolvedStyle.height),
                v =>
                {
                    ve.style.width = v.x;
                    ve.style.height = v.y;
                },
                to, duration).SetTarget(ve);
        }

        public static Tween<float> TweenMargin(this VisualElement ve, float to, float duration, Edges edges = Edges.All)
        {
            return UITween.To(
                () => ReferenceEdge(edges, ve.resolvedStyle.marginLeft, ve.resolvedStyle.marginRight, ve.resolvedStyle.marginTop, ve.resolvedStyle.marginBottom),
                v =>
                {
                    if ((edges & Edges.Left) != 0) ve.style.marginLeft = v;
                    if ((edges & Edges.Right) != 0) ve.style.marginRight = v;
                    if ((edges & Edges.Top) != 0) ve.style.marginTop = v;
                    if ((edges & Edges.Bottom) != 0) ve.style.marginBottom = v;
                },
                to, duration).SetTarget(ve);
        }

        public static Tween<float> TweenPadding(this VisualElement ve, float to, float duration, Edges edges = Edges.All)
        {
            return UITween.To(
                () => ReferenceEdge(edges, ve.resolvedStyle.paddingLeft, ve.resolvedStyle.paddingRight, ve.resolvedStyle.paddingTop, ve.resolvedStyle.paddingBottom),
                v =>
                {
                    if ((edges & Edges.Left) != 0) ve.style.paddingLeft = v;
                    if ((edges & Edges.Right) != 0) ve.style.paddingRight = v;
                    if ((edges & Edges.Top) != 0) ve.style.paddingTop = v;
                    if ((edges & Edges.Bottom) != 0) ve.style.paddingBottom = v;
                },
                to, duration).SetTarget(ve);
        }

        public static Tween<float> TweenBorderWidth(this VisualElement ve, float to, float duration, Edges edges = Edges.All)
        {
            return UITween.To(
                () => ReferenceEdge(edges, ve.resolvedStyle.borderLeftWidth, ve.resolvedStyle.borderRightWidth, ve.resolvedStyle.borderTopWidth, ve.resolvedStyle.borderBottomWidth),
                v =>
                {
                    if ((edges & Edges.Left) != 0) ve.style.borderLeftWidth = v;
                    if ((edges & Edges.Right) != 0) ve.style.borderRightWidth = v;
                    if ((edges & Edges.Top) != 0) ve.style.borderTopWidth = v;
                    if ((edges & Edges.Bottom) != 0) ve.style.borderBottomWidth = v;
                },
                to, duration).SetTarget(ve);
        }

        public static Tween<float> TweenBorderRadius(this VisualElement ve, float to, float duration, Corners corners = Corners.All)
        {
            return UITween.To(
                () => ReferenceCorner(corners, ve.resolvedStyle.borderTopLeftRadius, ve.resolvedStyle.borderTopRightRadius, ve.resolvedStyle.borderBottomLeftRadius, ve.resolvedStyle.borderBottomRightRadius),
                v =>
                {
                    if ((corners & Corners.TopLeft) != 0) ve.style.borderTopLeftRadius = v;
                    if ((corners & Corners.TopRight) != 0) ve.style.borderTopRightRadius = v;
                    if ((corners & Corners.BottomLeft) != 0) ve.style.borderBottomLeftRadius = v;
                    if ((corners & Corners.BottomRight) != 0) ve.style.borderBottomRightRadius = v;
                },
                to, duration).SetTarget(ve);
        }

        public static Tween<Color> TweenBorderColor(this VisualElement ve, Color to, float duration, Edges edges = Edges.All)
        {
            return UITween.To(
                () => ReferenceColor(edges, ve.resolvedStyle.borderLeftColor, ve.resolvedStyle.borderRightColor, ve.resolvedStyle.borderTopColor, ve.resolvedStyle.borderBottomColor),
                v =>
                {
                    if ((edges & Edges.Left) != 0) ve.style.borderLeftColor = v;
                    if ((edges & Edges.Right) != 0) ve.style.borderRightColor = v;
                    if ((edges & Edges.Top) != 0) ve.style.borderTopColor = v;
                    if ((edges & Edges.Bottom) != 0) ve.style.borderBottomColor = v;
                },
                to, duration).SetTarget(ve);
        }

        static float ReferenceEdge(Edges edges, float left, float right, float top, float bottom)
        {
            if ((edges & Edges.Left) != 0) return left;
            if ((edges & Edges.Top) != 0) return top;
            if ((edges & Edges.Right) != 0) return right;
            if ((edges & Edges.Bottom) != 0) return bottom;
            return left;
        }

        static float ReferenceCorner(Corners corners, float topLeft, float topRight, float bottomLeft, float bottomRight)
        {
            if ((corners & Corners.TopLeft) != 0) return topLeft;
            if ((corners & Corners.TopRight) != 0) return topRight;
            if ((corners & Corners.BottomLeft) != 0) return bottomLeft;
            if ((corners & Corners.BottomRight) != 0) return bottomRight;
            return topLeft;
        }

        static Color ReferenceColor(Edges edges, Color left, Color right, Color top, Color bottom)
        {
            if ((edges & Edges.Left) != 0) return left;
            if ((edges & Edges.Top) != 0) return top;
            if ((edges & Edges.Right) != 0) return right;
            if ((edges & Edges.Bottom) != 0) return bottom;
            return left;
        }
    }
}
