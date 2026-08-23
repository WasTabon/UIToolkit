using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace UITweenKit
{
    public class Tween
    {
        public float Duration { get; private set; }
        public float Delay { get; private set; }
        public Ease Ease { get; private set; }
        public AnimationCurve Curve { get; private set; }
        public int Loops { get; private set; }
        public LoopType LoopType { get; private set; }
        public bool UseUnscaledTime { get; private set; }
        public bool AutoKill { get; private set; }
        public bool IsRelative { get; private set; }
        public bool IsPaused { get; set; }
        public bool IsKilled { get; private set; }
        public bool IsComplete { get; private set; }
        public bool HasStarted { get; private set; }
        public bool IsPooled { get; private set; }
        public int Version { get; private set; }
        public object Id { get; private set; }
        public VisualElement Target { get; private set; }

        internal float SeqStart;

        Action<float> _apply;
        Action _captureFrom;
        Action _applyRelative;

        Action _onStart;
        Action _onUpdate;
        Action _onComplete;
        Action _onKill;

        protected Action ExplicitFromApply;
        protected bool HasExplicitFrom;

        float _elapsed;
        int _completedLoops;
        bool _forward;

        internal float FullDuration => Delay + Duration;

        internal Tween() { }

        internal void Bind(Action<float> apply, Action captureFrom, Action applyRelative, float duration)
        {
            _apply = apply;
            _captureFrom = captureFrom;
            _applyRelative = applyRelative;

            Duration = Mathf.Max(0f, duration);
            Delay = 0f;
            Ease = Ease.OutQuad;
            Curve = null;
            Loops = 1;
            LoopType = LoopType.Restart;
            UseUnscaledTime = true;
            AutoKill = true;
            IsRelative = false;
            IsPaused = false;
            IsKilled = false;
            IsComplete = false;
            HasStarted = false;
            IsPooled = false;
            Id = null;
            Target = null;

            _onStart = null;
            _onUpdate = null;
            _onComplete = null;
            _onKill = null;

            ExplicitFromApply = null;
            HasExplicitFrom = false;

            _elapsed = 0f;
            _completedLoops = 0;
            _forward = true;
            SeqStart = 0f;
        }

        public Tween SetEase(Ease ease)
        {
            Ease = ease;
            Curve = null;
            return this;
        }

        public Tween SetEase(AnimationCurve curve)
        {
            Curve = curve;
            return this;
        }

        public Tween SetDelay(float delay)
        {
            Delay = Mathf.Max(0f, delay);
            return this;
        }

        public Tween SetLoops(int loops, LoopType type = LoopType.Restart)
        {
            Loops = loops;
            LoopType = type;
            return this;
        }

        public Tween SetUnscaledTime(bool unscaled)
        {
            UseUnscaledTime = unscaled;
            return this;
        }

        public Tween SetRelative(bool relative = true)
        {
            IsRelative = relative;
            return this;
        }

        public Tween SetAutoKill(bool autoKill)
        {
            AutoKill = autoKill;
            return this;
        }

        public Tween SetId(object id)
        {
            Id = id;
            return this;
        }

        public Tween SetTarget(VisualElement target)
        {
            if (Target != null)
            {
                Target.UnregisterCallback<DetachFromPanelEvent>(OnTargetDetached);
            }
            Target = target;
            if (Target != null)
            {
                Target.RegisterCallback<DetachFromPanelEvent>(OnTargetDetached);
            }
            return this;
        }

        public Tween OnStart(Action callback)
        {
            _onStart = callback;
            return this;
        }

        public Tween OnUpdate(Action callback)
        {
            _onUpdate = callback;
            return this;
        }

        public Tween OnComplete(Action callback)
        {
            _onComplete = callback;
            return this;
        }

        public Tween OnKill(Action callback)
        {
            _onKill = callback;
            return this;
        }

        public void Pause()
        {
            IsPaused = true;
        }

        public void Resume()
        {
            IsPaused = false;
        }

        public void Restart()
        {
            _elapsed = 0f;
            _completedLoops = 0;
            _forward = true;
            HasStarted = false;
            IsPaused = false;
            IsComplete = false;
        }

        public void Goto(float time)
        {
            EnsureStarted();
            float clampedTime = Duration <= 0f ? 0f : Mathf.Clamp(time, 0f, Duration);
            _elapsed = Delay + clampedTime;
            _completedLoops = 0;
            float n = Duration <= 0f ? 1f : clampedTime / Duration;
            Evaluate(n);
        }

        public void Flip()
        {
            _forward = !_forward;
        }

        public void Complete()
        {
            if (IsKilled || IsComplete)
            {
                return;
            }
            EnsureStarted();
            Evaluate(1f);
            FinishLoops();
        }

        public void Kill(bool complete = false)
        {
            if (IsKilled)
            {
                return;
            }
            if (complete)
            {
                EnsureStarted();
                Evaluate(1f);
            }
            IsComplete = complete;
            Action onComplete = complete ? _onComplete : null;
            FireKill();
            Cleanup();
            onComplete?.Invoke();
        }

        void OnTargetDetached(DetachFromPanelEvent evt)
        {
            Kill(false);
        }

        void EnsureStarted()
        {
            if (HasStarted)
            {
                return;
            }
            HasStarted = true;
            if (HasExplicitFrom)
            {
                ExplicitFromApply?.Invoke();
            }
            else
            {
                _captureFrom?.Invoke();
            }
            if (IsRelative)
            {
                _applyRelative?.Invoke();
            }
            ApplyStartValue();
            _onStart?.Invoke();
        }

        void ApplyStartValue()
        {
            float dir = _forward ? 0f : 1f;
            float eased = Curve != null ? Curve.Evaluate(dir) : Easing.Evaluate(Ease, dir);
            _apply?.Invoke(eased);
        }

        void Evaluate(float normalized)
        {
            float dir = _forward ? normalized : 1f - normalized;
            float eased = Curve != null ? Curve.Evaluate(dir) : Easing.Evaluate(Ease, dir);
            _apply?.Invoke(eased);
            _onUpdate?.Invoke();
        }

        void FinishLoops()
        {
            IsComplete = true;
            Action onComplete = _onComplete;
            if (AutoKill)
            {
                FireKill();
                Cleanup();
            }
            onComplete?.Invoke();
        }

        void FireKill()
        {
            Action onKill = _onKill;
            _onKill = null;
            onKill?.Invoke();
        }

        void Cleanup()
        {
            IsKilled = true;
            if (Target != null)
            {
                Target.UnregisterCallback<DetachFromPanelEvent>(OnTargetDetached);
                Target = null;
            }
            _apply = null;
            _captureFrom = null;
            _applyRelative = null;
            ExplicitFromApply = null;
            _onStart = null;
            _onUpdate = null;
            _onComplete = null;
            _onKill = null;
            ReturnToPool();
        }

        internal virtual void ReturnToPool()
        {
        }

        internal void MarkPooled()
        {
            IsPooled = true;
        }

        internal void PrepareForReuse()
        {
            IsPooled = false;
            Version++;
        }

        internal void Tick(float dt)
        {
            if (IsPaused || IsKilled)
            {
                return;
            }

            _elapsed += dt;
            if (_elapsed < Delay)
            {
                return;
            }

            EnsureStarted();

            float raw = Duration <= 0f ? 1f : (_elapsed - Delay) / Duration;
            bool loopDone = raw >= 1f;
            float clamped = loopDone ? 1f : raw;
            Evaluate(clamped);

            if (!loopDone)
            {
                return;
            }

            _completedLoops++;
            if (Loops >= 0 && _completedLoops >= Loops)
            {
                FinishLoops();
                return;
            }

            if (LoopType == LoopType.Yoyo)
            {
                _forward = !_forward;
            }
            _elapsed = Delay;
        }
    }
}
