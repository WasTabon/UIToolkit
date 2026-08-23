using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace UITweenKit
{
    public sealed class Tween<T> : Tween
    {
        Action<T> _setTypedFrom;

        internal void BindTypedFrom(Action<T> setTypedFrom)
        {
            _setTypedFrom = setTypedFrom;
        }

        internal override void ReturnToPool()
        {
            _setTypedFrom = null;
            TweenPool<T>.Return(this);
        }

        public Tween<T> From(T value)
        {
            HasExplicitFrom = true;
            ExplicitFromApply = () => _setTypedFrom?.Invoke(value);
            return this;
        }

        public new Tween<T> SetEase(Ease ease)
        {
            base.SetEase(ease);
            return this;
        }

        public new Tween<T> SetEase(AnimationCurve curve)
        {
            base.SetEase(curve);
            return this;
        }

        public new Tween<T> SetDelay(float delay)
        {
            base.SetDelay(delay);
            return this;
        }

        public new Tween<T> SetLoops(int loops, LoopType type = LoopType.Restart)
        {
            base.SetLoops(loops, type);
            return this;
        }

        public new Tween<T> SetUnscaledTime(bool unscaled)
        {
            base.SetUnscaledTime(unscaled);
            return this;
        }

        public new Tween<T> SetRelative(bool relative = true)
        {
            base.SetRelative(relative);
            return this;
        }

        public new Tween<T> SetAutoKill(bool autoKill)
        {
            base.SetAutoKill(autoKill);
            return this;
        }

        public new Tween<T> SetId(object id)
        {
            base.SetId(id);
            return this;
        }

        public new Tween<T> SetTarget(VisualElement target)
        {
            base.SetTarget(target);
            return this;
        }

        public new Tween<T> OnStart(Action callback)
        {
            base.OnStart(callback);
            return this;
        }

        public new Tween<T> OnUpdate(Action callback)
        {
            base.OnUpdate(callback);
            return this;
        }

        public new Tween<T> OnComplete(Action callback)
        {
            base.OnComplete(callback);
            return this;
        }

        public new Tween<T> OnKill(Action callback)
        {
            base.OnKill(callback);
            return this;
        }
    }
}
