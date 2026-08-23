using System;
using System.Collections.Generic;
using UnityEngine;

namespace UITweenKit
{
    public sealed class Sequence
    {
        struct CallbackEntry
        {
            public float Time;
            public Action Callback;
        }

        readonly List<Tween> _steps = new List<Tween>();
        readonly List<CallbackEntry> _callbacks = new List<CallbackEntry>();

        float _duration;
        float _lastStepStart;
        bool _unscaled = true;
        int _loops = 1;
        LoopType _loopType = LoopType.Restart;

        Action _onStart;
        Action _onUpdate;
        Action _onComplete;

        Tween _clock;
        bool _played;

        public float Duration => _duration;

        public Sequence Append(Tween tween)
        {
            if (tween == null)
            {
                return this;
            }
            Arm(tween);
            tween.SeqStart = _duration;
            _lastStepStart = _duration;
            _duration += tween.FullDuration;
            _steps.Add(tween);
            return this;
        }

        public Sequence Join(Tween tween)
        {
            if (tween == null)
            {
                return this;
            }
            Arm(tween);
            tween.SeqStart = _lastStepStart;
            float end = _lastStepStart + tween.FullDuration;
            if (end > _duration)
            {
                _duration = end;
            }
            _steps.Add(tween);
            return this;
        }

        public Sequence Insert(float at, Tween tween)
        {
            if (tween == null)
            {
                return this;
            }
            float start = Mathf.Max(0f, at);
            Arm(tween);
            tween.SeqStart = start;
            _lastStepStart = start;
            float end = start + tween.FullDuration;
            if (end > _duration)
            {
                _duration = end;
            }
            _steps.Add(tween);
            return this;
        }

        public Sequence Prepend(Tween tween)
        {
            if (tween == null)
            {
                return this;
            }
            float shift = tween.FullDuration;
            for (int i = 0; i < _steps.Count; i++)
            {
                _steps[i].SeqStart += shift;
            }
            for (int i = 0; i < _callbacks.Count; i++)
            {
                CallbackEntry e = _callbacks[i];
                e.Time += shift;
                _callbacks[i] = e;
            }
            Arm(tween);
            tween.SeqStart = 0f;
            _duration += shift;
            _lastStepStart = 0f;
            _steps.Add(tween);
            return this;
        }

        public Sequence AppendInterval(float interval)
        {
            _duration += Mathf.Max(0f, interval);
            return this;
        }

        public Sequence PrependInterval(float interval)
        {
            float shift = Mathf.Max(0f, interval);
            for (int i = 0; i < _steps.Count; i++)
            {
                _steps[i].SeqStart += shift;
            }
            for (int i = 0; i < _callbacks.Count; i++)
            {
                CallbackEntry e = _callbacks[i];
                e.Time += shift;
                _callbacks[i] = e;
            }
            _duration += shift;
            return this;
        }

        public Sequence AppendCallback(Action callback)
        {
            if (callback != null)
            {
                _callbacks.Add(new CallbackEntry { Time = _duration, Callback = callback });
            }
            return this;
        }

        public Sequence InsertCallback(float at, Action callback)
        {
            if (callback != null)
            {
                _callbacks.Add(new CallbackEntry { Time = Mathf.Max(0f, at), Callback = callback });
            }
            return this;
        }

        public Sequence SetLoops(int loops, LoopType type = LoopType.Restart)
        {
            _loops = loops;
            _loopType = type;
            return this;
        }

        public Sequence SetUnscaledTime(bool unscaled)
        {
            _unscaled = unscaled;
            return this;
        }

        public Sequence OnStart(Action callback)
        {
            _onStart = callback;
            return this;
        }

        public Sequence OnUpdate(Action callback)
        {
            _onUpdate = callback;
            return this;
        }

        public Sequence OnComplete(Action callback)
        {
            _onComplete = callback;
            return this;
        }

        public Sequence Play()
        {
            if (_played)
            {
                return this;
            }
            _played = true;

            bool stepsAutoKill = _loops == 1;
            for (int i = 0; i < _steps.Count; i++)
            {
                _steps[i].SetAutoKill(stepsAutoKill);
            }

            float total = Mathf.Max(0.0001f, _duration);
            float prevNow = 0f;
            bool startFired = false;
            var fired = new bool[_callbacks.Count];

            float dummy = 0f;
            _clock = UITween.To(() => dummy, v => dummy = v, 1f, total)
                .SetEase(Ease.Linear)
                .SetUnscaledTime(_unscaled)
                .SetLoops(_loops, LoopType.Restart);

            _clock.OnUpdate(() =>
            {
                if (!startFired)
                {
                    startFired = true;
                    _onStart?.Invoke();
                }

                float now = dummy * total;

                if (now < prevNow)
                {
                    RearmForLoop();
                    for (int i = 0; i < fired.Length; i++)
                    {
                        fired[i] = false;
                    }
                    prevNow = 0f;
                }

                for (int i = 0; i < _steps.Count; i++)
                {
                    Tween s = _steps[i];
                    if (s.IsPaused && !s.IsKilled && now >= s.SeqStart)
                    {
                        s.Resume();
                    }
                }

                for (int i = 0; i < _callbacks.Count; i++)
                {
                    if (!fired[i] && now >= _callbacks[i].Time)
                    {
                        fired[i] = true;
                        _callbacks[i].Callback.Invoke();
                    }
                }

                prevNow = now;
                _onUpdate?.Invoke();
            });

            _clock.OnComplete(() =>
            {
                for (int i = 0; i < _steps.Count; i++)
                {
                    Tween s = _steps[i];
                    if (!s.IsKilled)
                    {
                        s.Resume();
                        s.Complete();
                    }
                }
                _onComplete?.Invoke();
            });

            return this;
        }

        public void Kill(bool complete = false)
        {
            if (_clock != null)
            {
                _clock.Kill(false);
            }
            for (int i = 0; i < _steps.Count; i++)
            {
                if (!_steps[i].IsKilled)
                {
                    _steps[i].Kill(complete);
                }
            }
        }

        void Arm(Tween tween)
        {
            tween.IsPaused = true;
        }

        void RearmForLoop()
        {
            for (int i = 0; i < _steps.Count; i++)
            {
                Tween s = _steps[i];
                if (!s.IsKilled)
                {
                    if (_loopType == LoopType.Yoyo)
                    {
                        s.Flip();
                    }
                    else
                    {
                        s.Restart();
                    }
                    s.IsPaused = true;
                }
            }
        }
    }
}
