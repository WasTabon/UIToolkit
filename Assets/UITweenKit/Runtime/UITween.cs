using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace UITweenKit
{
    public static class UITween
    {
        public static bool PoolingEnabled = true;

        public static Tween<float> To(Func<float> getter, Action<float> setter, float to, float duration)
        {
            float from = 0f;
            float end = to;
            var tween = TweenPool<float>.Get();
            tween.Bind(
                e => setter(Mathf.LerpUnclamped(from, end, e)),
                () => { from = getter(); end = to; },
                () => end = from + to,
                duration);
            tween.BindTypedFrom(v => { from = v; end = to; });
            TweenRunner.Instance.Register(tween);
            return tween;
        }

        public static Tween<Vector2> To(Func<Vector2> getter, Action<Vector2> setter, Vector2 to, float duration)
        {
            Vector2 from = Vector2.zero;
            Vector2 end = to;
            var tween = TweenPool<Vector2>.Get();
            tween.Bind(
                e => setter(Vector2.LerpUnclamped(from, end, e)),
                () => { from = getter(); end = to; },
                () => end = from + to,
                duration);
            tween.BindTypedFrom(v => { from = v; end = to; });
            TweenRunner.Instance.Register(tween);
            return tween;
        }

        public static Tween<Vector3> To(Func<Vector3> getter, Action<Vector3> setter, Vector3 to, float duration)
        {
            Vector3 from = Vector3.zero;
            Vector3 end = to;
            var tween = TweenPool<Vector3>.Get();
            tween.Bind(
                e => setter(Vector3.LerpUnclamped(from, end, e)),
                () => { from = getter(); end = to; },
                () => end = from + to,
                duration);
            tween.BindTypedFrom(v => { from = v; end = to; });
            TweenRunner.Instance.Register(tween);
            return tween;
        }

        public static Tween<Color> To(Func<Color> getter, Action<Color> setter, Color to, float duration)
        {
            Color from = Color.clear;
            Color end = to;
            var tween = TweenPool<Color>.Get();
            tween.Bind(
                e => setter(Color.LerpUnclamped(from, end, e)),
                () => { from = getter(); end = to; },
                () => end = from + to,
                duration);
            tween.BindTypedFrom(v => { from = v; end = to; });
            TweenRunner.Instance.Register(tween);
            return tween;
        }

        public static Tween<int> To(Func<int> getter, Action<int> setter, int to, float duration)
        {
            int from = 0;
            int end = to;
            var tween = TweenPool<int>.Get();
            tween.Bind(
                e => setter(Mathf.RoundToInt(Mathf.LerpUnclamped(from, end, e))),
                () => { from = getter(); end = to; },
                () => end = from + to,
                duration);
            tween.BindTypedFrom(v => { from = v; end = to; });
            TweenRunner.Instance.Register(tween);
            return tween;
        }

        public static Sequence Sequence()
        {
            return new Sequence();
        }

        public static void Kill(object id, bool complete = false)
        {
            TweenRunner.Instance.KillById(id, complete);
        }

        public static void Kill(VisualElement target, bool complete = false)
        {
            TweenRunner.Instance.KillByTarget(target, complete);
        }

        public static void KillAll(bool complete = false)
        {
            TweenRunner.Instance.KillAll(complete);
        }

        public static void PauseAll()
        {
            TweenRunner.Instance.PauseAll();
        }

        public static void ResumeAll()
        {
            TweenRunner.Instance.ResumeAll();
        }

        public static void CompleteAll()
        {
            TweenRunner.Instance.CompleteAll();
        }
    }
}
