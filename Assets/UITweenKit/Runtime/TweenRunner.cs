using System.Collections.Generic;
using UnityEngine;

namespace UITweenKit
{
    public sealed class TweenRunner : MonoBehaviour
    {
        const float MaxDeltaTime = 0.05f;

        static TweenRunner _instance;
        static bool _quitting;

        internal static void ResetForDomainReload()
        {
            _instance = null;
            _quitting = false;
        }

        readonly List<Tween> _tweens = new List<Tween>(64);
        readonly List<Tween> _pending = new List<Tween>(16);
        bool _iterating;

        public static TweenRunner Instance
        {
            get
            {
                if (_instance == null && !_quitting)
                {
                    var go = new GameObject("UITweenKitRunner");
                    go.hideFlags = HideFlags.HideAndDontSave;
                    _instance = go.AddComponent<TweenRunner>();
                    DontDestroyOnLoad(go);
                }
                return _instance;
            }
        }

        public void Register(Tween tween)
        {
            if (tween == null)
            {
                return;
            }
            if (_iterating)
            {
                _pending.Add(tween);
            }
            else
            {
                _tweens.Add(tween);
            }
        }

        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, MaxDeltaTime);
            float udt = Mathf.Min(Time.unscaledDeltaTime, MaxDeltaTime);

            _iterating = true;
            for (int i = _tweens.Count - 1; i >= 0; i--)
            {
                Tween t = _tweens[i];
                if (t.IsKilled)
                {
                    _tweens.RemoveAt(i);
                    continue;
                }
                t.Tick(t.UseUnscaledTime ? udt : dt);
                if (t.IsKilled)
                {
                    _tweens.RemoveAt(i);
                }
            }
            _iterating = false;

            if (_pending.Count > 0)
            {
                _tweens.AddRange(_pending);
                _pending.Clear();
            }
        }

        void OnApplicationQuit()
        {
            _quitting = true;
        }

        public void KillById(object id, bool complete)
        {
            if (id == null)
            {
                return;
            }
            for (int i = _tweens.Count - 1; i >= 0; i--)
            {
                Tween t = _tweens[i];
                if (!t.IsKilled && Equals(t.Id, id))
                {
                    t.Kill(complete);
                }
            }
            for (int i = _pending.Count - 1; i >= 0; i--)
            {
                Tween t = _pending[i];
                if (!t.IsKilled && Equals(t.Id, id))
                {
                    t.Kill(complete);
                }
            }
        }

        public void KillByTarget(UnityEngine.UIElements.VisualElement target, bool complete)
        {
            if (target == null)
            {
                return;
            }
            for (int i = _tweens.Count - 1; i >= 0; i--)
            {
                Tween t = _tweens[i];
                if (!t.IsKilled && t.Target == target)
                {
                    t.Kill(complete);
                }
            }
            for (int i = _pending.Count - 1; i >= 0; i--)
            {
                Tween t = _pending[i];
                if (!t.IsKilled && t.Target == target)
                {
                    t.Kill(complete);
                }
            }
        }

        public void KillAll(bool complete)
        {
            for (int i = _tweens.Count - 1; i >= 0; i--)
            {
                Tween t = _tweens[i];
                if (!t.IsKilled)
                {
                    t.Kill(complete);
                }
            }
            for (int i = _pending.Count - 1; i >= 0; i--)
            {
                Tween t = _pending[i];
                if (!t.IsKilled)
                {
                    t.Kill(complete);
                }
            }
        }

        public void PauseAll()
        {
            for (int i = 0; i < _tweens.Count; i++)
            {
                _tweens[i].Pause();
            }
            for (int i = 0; i < _pending.Count; i++)
            {
                _pending[i].Pause();
            }
        }

        public void ResumeAll()
        {
            for (int i = 0; i < _tweens.Count; i++)
            {
                _tweens[i].Resume();
            }
            for (int i = 0; i < _pending.Count; i++)
            {
                _pending[i].Resume();
            }
        }

        public void CompleteAll()
        {
            for (int i = _tweens.Count - 1; i >= 0; i--)
            {
                Tween t = _tweens[i];
                if (!t.IsKilled)
                {
                    t.Complete();
                }
            }
            for (int i = _pending.Count - 1; i >= 0; i--)
            {
                Tween t = _pending[i];
                if (!t.IsKilled)
                {
                    t.Complete();
                }
            }
        }

        void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }
    }
}
