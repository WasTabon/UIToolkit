using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace UITweenKit
{
    [Serializable]
    public class ClipMarkerEvent : UnityEvent<string>
    {
    }

    [AddComponentMenu("UI Tween Kit/UI Tween Player")]
    public sealed class UITweenPlayer : MonoBehaviour
    {
        const float MaxDeltaTime = 0.05f;

        public UITweenClip clip;
        public UIDocument document;
        public string rootName;
        public bool playOnEnable = true;
        public float delay;
        public int loops = 1;
        public LoopType loopType = LoopType.Restart;
        public bool useUnscaledTime = true;
        public UnityEvent onStarted = new UnityEvent();
        public UnityEvent onCompleted = new UnityEvent();
        public ClipMarkerEvent onMarker = new ClipMarkerEvent();

        UITweenClipBinding _binding;
        VisualElement _root;
        ClipMarker[] _markers = new ClipMarker[0];
        float _duration;
        float _elapsed;
        float _delayRemaining;
        int _completedLoops;
        bool _backward;
        bool _playing;
        bool _paused;
        bool _pendingPlay;

        public bool IsPlaying { get { return _playing; } }
        public bool IsPaused { get { return _paused; } }
        public float CurrentTime { get { return SampleTimeAt(_elapsed); } }
        public float Duration { get { return _playing || _binding != null ? _duration : (clip != null ? clip.EffectiveDuration : 0f); } }

        void OnEnable()
        {
            if (playOnEnable)
            {
                _pendingPlay = true;
            }
        }

        void OnDisable()
        {
            _pendingPlay = false;
            _playing = false;
            _paused = false;
        }

        void Update()
        {
            if (_pendingPlay)
            {
                AttemptStart();
            }
            if (!_playing || _paused)
            {
                return;
            }
            if (_root != null && _root.panel == null)
            {
                _playing = false;
                _paused = false;
                return;
            }
            float dt = Mathf.Min(useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime, MaxDeltaTime);
            Advance(dt);
        }

        public void Play()
        {
            _playing = false;
            _paused = false;
            _pendingPlay = true;
            AttemptStart();
        }

        public void Play(UITweenClip newClip)
        {
            clip = newClip;
            Play();
        }

        public void Pause()
        {
            if (_playing)
            {
                _paused = true;
            }
        }

        public void Resume()
        {
            if (_playing)
            {
                _paused = false;
            }
        }

        public void Stop()
        {
            _pendingPlay = false;
            _playing = false;
            _paused = false;
        }

        public void Complete()
        {
            if (!_playing)
            {
                return;
            }
            if (_delayRemaining > 0f)
            {
                _delayRemaining = 0f;
                BeginFirstSample();
                if (!_playing)
                {
                    return;
                }
            }
            float prevSample = SampleTimeAt(_elapsed);
            if (_backward)
            {
                FireMarkersBackward(prevSample, 0f, false);
            }
            else
            {
                FireMarkersForward(prevSample, _duration, false);
            }
            _elapsed = _duration;
            _binding.Sample(_backward ? 0f : _duration);
            FinishPlayback();
        }

        public void Goto(float time)
        {
            if (_binding == null && !TryBindForGoto())
            {
                return;
            }
            float clamped = Mathf.Clamp(time, 0f, _duration);
            _backward = false;
            _elapsed = clamped;
            _delayRemaining = 0f;
            _binding.Sample(clamped);
        }

        void AttemptStart()
        {
            if (clip == null)
            {
                Debug.LogWarning("UITweenPlayer: no clip assigned (" + name + ")");
                _pendingPlay = false;
                return;
            }
            UIDocument doc = document != null ? document : GetComponent<UIDocument>();
            if (doc == null)
            {
                Debug.LogWarning("UITweenPlayer: no UIDocument reference or component (" + name + ")");
                _pendingPlay = false;
                return;
            }
            VisualElement baseRoot = doc.rootVisualElement;
            if (baseRoot == null)
            {
                return;
            }
            if (float.IsNaN(baseRoot.resolvedStyle.width))
            {
                return;
            }
            VisualElement root = baseRoot;
            if (!string.IsNullOrEmpty(rootName))
            {
                root = baseRoot.Q<VisualElement>(rootName);
                if (root == null)
                {
                    Debug.LogWarning("UITweenPlayer: element '" + rootName + "' not found (" + name + ")");
                    _pendingPlay = false;
                    return;
                }
            }
            _pendingPlay = false;
            StartPlayback(root);
        }

        void StartPlayback(VisualElement root)
        {
            _root = root;
            _binding = clip.Bind(root);
            _duration = _binding.Duration;
            _markers = clip.markers.ToArray();
            Array.Sort(_markers, UITweenClip.MarkerByTime);
            _elapsed = 0f;
            _completedLoops = 0;
            _backward = false;
            _delayRemaining = Mathf.Max(0f, delay);
            _playing = true;
            _paused = false;
            if (_delayRemaining <= 0f)
            {
                BeginFirstSample();
            }
            else
            {
                _binding.Sample(0f);
            }
        }

        void BeginFirstSample()
        {
            _binding.Sample(0f);
            onStarted.Invoke();
            FireMarkersForward(0f, 0f, true);
            if (_duration <= 0f)
            {
                FinishPlayback();
            }
        }

        void FinishPlayback()
        {
            _playing = false;
            _paused = false;
            onCompleted.Invoke();
        }

        void Advance(float dt)
        {
            if (_delayRemaining > 0f)
            {
                _delayRemaining -= dt;
                if (_delayRemaining > 0f)
                {
                    return;
                }
                dt = -_delayRemaining;
                _delayRemaining = 0f;
                BeginFirstSample();
                if (!_playing || dt <= 0f)
                {
                    return;
                }
            }
            float prevSample = SampleTimeAt(_elapsed);
            _elapsed += dt;
            while (_playing && _duration > 0f && _elapsed >= _duration)
            {
                bool lastLoop = loops >= 0 && _completedLoops >= loops - 1;
                if (_backward)
                {
                    FireMarkersBackward(prevSample, 0f, false);
                }
                else
                {
                    FireMarkersForward(prevSample, _duration, false);
                }
                if (lastLoop)
                {
                    _elapsed = _duration;
                    _binding.Sample(_backward ? 0f : _duration);
                    FinishPlayback();
                    return;
                }
                _elapsed -= _duration;
                _completedLoops++;
                if (loopType == LoopType.Yoyo)
                {
                    _backward = !_backward;
                    prevSample = _backward ? _duration : 0f;
                }
                else
                {
                    prevSample = 0f;
                    FireMarkersForward(0f, 0f, true);
                }
            }
            if (!_playing)
            {
                return;
            }
            float newSample = SampleTimeAt(_elapsed);
            if (_backward)
            {
                FireMarkersBackward(prevSample, newSample, false);
            }
            else
            {
                FireMarkersForward(prevSample, newSample, false);
            }
            _binding.Sample(newSample);
        }

        float SampleTimeAt(float elapsed)
        {
            float clamped = Mathf.Clamp(elapsed, 0f, _duration);
            return _backward ? _duration - clamped : clamped;
        }

        void FireMarkersForward(float from, float to, bool includeFrom)
        {
            for (int i = 0; i < _markers.Length; i++)
            {
                float time = _markers[i].time;
                if (time > to)
                {
                    break;
                }
                bool afterFrom = includeFrom ? time >= from : time > from;
                if (afterFrom)
                {
                    onMarker.Invoke(_markers[i].name);
                }
            }
        }

        void FireMarkersBackward(float from, float to, bool includeFrom)
        {
            for (int i = _markers.Length - 1; i >= 0; i--)
            {
                float time = _markers[i].time;
                if (time < to)
                {
                    break;
                }
                bool beforeFrom = includeFrom ? time <= from : time < from;
                if (beforeFrom)
                {
                    onMarker.Invoke(_markers[i].name);
                }
            }
        }

        bool TryBindForGoto()
        {
            if (clip == null)
            {
                return false;
            }
            UIDocument doc = document != null ? document : GetComponent<UIDocument>();
            if (doc == null || doc.rootVisualElement == null)
            {
                return false;
            }
            VisualElement root = doc.rootVisualElement;
            if (!string.IsNullOrEmpty(rootName))
            {
                root = root.Q<VisualElement>(rootName);
            }
            if (root == null)
            {
                return false;
            }
            _root = root;
            _binding = clip.Bind(root);
            _duration = _binding.Duration;
            return true;
        }
    }
}
