using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace UITweenKit
{
    public sealed class UITweenClipBinding
    {
        struct BoundFloatTrack
        {
            public VisualElement target;
            public FloatTrackProperty property;
            public FloatKey[] keys;
        }

        struct BoundColorTrack
        {
            public VisualElement target;
            public ColorTrackProperty property;
            public ColorKey[] keys;
        }

        struct BoundVectorTrack
        {
            public VisualElement target;
            public VectorTrackProperty property;
            public VectorKey[] keys;
        }

        readonly BoundFloatTrack[] _floatTracks;
        readonly BoundColorTrack[] _colorTracks;
        readonly BoundVectorTrack[] _vectorTracks;
        readonly float _duration;
        readonly int _totalTrackCount;

        public float Duration => _duration;
        public int TotalTrackCount => _totalTrackCount;
        public int BoundTrackCount => _floatTracks.Length + _colorTracks.Length + _vectorTracks.Length;

        internal UITweenClipBinding(UITweenClip clip, VisualElement root)
        {
            _duration = clip.EffectiveDuration;
            _totalTrackCount = clip.TotalTrackCount;

            List<BoundFloatTrack> floats = new List<BoundFloatTrack>(clip.floatTracks.Count);
            List<BoundColorTrack> colors = new List<BoundColorTrack>(clip.colorTracks.Count);
            List<BoundVectorTrack> vectors = new List<BoundVectorTrack>(clip.vectorTracks.Count);

            if (root != null)
            {
                for (int i = 0; i < clip.floatTracks.Count; i++)
                {
                    FloatTrack track = clip.floatTracks[i];
                    if (track.muted || track.keys.Count == 0)
                    {
                        continue;
                    }
                    VisualElement target = ResolveTarget(root, track.bindMode, track.targetName, track.targetSelector);
                    if (target == null)
                    {
                        continue;
                    }
                    FloatKey[] keys = track.keys.ToArray();
                    Array.Sort(keys, UITweenClip.FloatKeyByTime);
                    floats.Add(new BoundFloatTrack { target = target, property = track.property, keys = keys });
                }
                for (int i = 0; i < clip.colorTracks.Count; i++)
                {
                    ColorTrack track = clip.colorTracks[i];
                    if (track.muted || track.keys.Count == 0)
                    {
                        continue;
                    }
                    VisualElement target = ResolveTarget(root, track.bindMode, track.targetName, track.targetSelector);
                    if (target == null)
                    {
                        continue;
                    }
                    ColorKey[] keys = track.keys.ToArray();
                    Array.Sort(keys, UITweenClip.ColorKeyByTime);
                    colors.Add(new BoundColorTrack { target = target, property = track.property, keys = keys });
                }
                for (int i = 0; i < clip.vectorTracks.Count; i++)
                {
                    VectorTrack track = clip.vectorTracks[i];
                    if (track.muted || track.keys.Count == 0)
                    {
                        continue;
                    }
                    VisualElement target = ResolveTarget(root, track.bindMode, track.targetName, track.targetSelector);
                    if (target == null)
                    {
                        continue;
                    }
                    VectorKey[] keys = track.keys.ToArray();
                    Array.Sort(keys, UITweenClip.VectorKeyByTime);
                    vectors.Add(new BoundVectorTrack { target = target, property = track.property, keys = keys });
                }
            }

            _floatTracks = floats.ToArray();
            _colorTracks = colors.ToArray();
            _vectorTracks = vectors.ToArray();
        }

        public void Sample(float time)
        {
            float clamped = Mathf.Clamp(time, 0f, _duration);
            for (int i = 0; i < _floatTracks.Length; i++)
            {
                BoundFloatTrack track = _floatTracks[i];
                ApplyFloat(track.target, track.property, EvaluateFloatKeys(track.keys, clamped));
            }
            for (int i = 0; i < _colorTracks.Length; i++)
            {
                BoundColorTrack track = _colorTracks[i];
                ApplyColor(track.target, track.property, EvaluateColorKeys(track.keys, clamped));
            }
            for (int i = 0; i < _vectorTracks.Length; i++)
            {
                BoundVectorTrack track = _vectorTracks[i];
                ApplyVector(track.target, track.property, EvaluateVectorKeys(track.keys, clamped));
            }
        }

        public static VisualElement ResolveTarget(VisualElement root, BindMode mode, string targetName, string selector)
        {
            if (mode == BindMode.ByName)
            {
                if (string.IsNullOrEmpty(targetName))
                {
                    return null;
                }
                return root.Q<VisualElement>(targetName);
            }
            if (string.IsNullOrEmpty(selector))
            {
                return null;
            }
            string cleaned = selector;
            if (cleaned[0] == '.' || cleaned[0] == '#')
            {
                cleaned = cleaned.Substring(1);
            }
            if (selector[0] == '#')
            {
                return root.Q<VisualElement>(cleaned);
            }
            return root.Q<VisualElement>(null, cleaned);
        }

        static float EvaluateFloatKeys(FloatKey[] keys, float time)
        {
            FloatKey first = keys[0];
            if (time <= first.time)
            {
                return first.value;
            }
            int last = keys.Length - 1;
            if (time >= keys[last].time)
            {
                return keys[last].value;
            }
            for (int i = last - 1; i >= 0; i--)
            {
                if (keys[i].time <= time)
                {
                    FloatKey a = keys[i];
                    FloatKey b = keys[i + 1];
                    float t = (time - a.time) / (b.time - a.time);
                    return Mathf.LerpUnclamped(a.value, b.value, Easing.Evaluate(a.easeToNext, t));
                }
            }
            return first.value;
        }

        static Color EvaluateColorKeys(ColorKey[] keys, float time)
        {
            ColorKey first = keys[0];
            if (time <= first.time)
            {
                return first.value;
            }
            int last = keys.Length - 1;
            if (time >= keys[last].time)
            {
                return keys[last].value;
            }
            for (int i = last - 1; i >= 0; i--)
            {
                if (keys[i].time <= time)
                {
                    ColorKey a = keys[i];
                    ColorKey b = keys[i + 1];
                    float t = (time - a.time) / (b.time - a.time);
                    return Color.LerpUnclamped(a.value, b.value, Easing.Evaluate(a.easeToNext, t));
                }
            }
            return first.value;
        }

        static Vector2 EvaluateVectorKeys(VectorKey[] keys, float time)
        {
            VectorKey first = keys[0];
            if (time <= first.time)
            {
                return first.value;
            }
            int last = keys.Length - 1;
            if (time >= keys[last].time)
            {
                return keys[last].value;
            }
            for (int i = last - 1; i >= 0; i--)
            {
                if (keys[i].time <= time)
                {
                    VectorKey a = keys[i];
                    VectorKey b = keys[i + 1];
                    float t = (time - a.time) / (b.time - a.time);
                    return Vector2.LerpUnclamped(a.value, b.value, Easing.Evaluate(a.easeToNext, t));
                }
            }
            return first.value;
        }

        static void ApplyFloat(VisualElement ve, FloatTrackProperty property, float value)
        {
            switch (property)
            {
                case FloatTrackProperty.Opacity:
                    ve.style.opacity = value;
                    break;
                case FloatTrackProperty.PositionX:
                    ve.style.left = value;
                    break;
                case FloatTrackProperty.PositionY:
                    ve.style.top = value;
                    break;
                case FloatTrackProperty.ScaleX:
                {
                    Vector3 current = ve.resolvedStyle.scale.value;
                    ve.style.scale = new Scale(new Vector3(value, current.y, 1f));
                    break;
                }
                case FloatTrackProperty.ScaleY:
                {
                    Vector3 current = ve.resolvedStyle.scale.value;
                    ve.style.scale = new Scale(new Vector3(current.x, value, 1f));
                    break;
                }
                case FloatTrackProperty.Rotation:
                    ve.style.rotate = new Rotate(new Angle(value, AngleUnit.Degree));
                    break;
                case FloatTrackProperty.Width:
                    ve.style.width = value;
                    break;
                case FloatTrackProperty.Height:
                    ve.style.height = value;
                    break;
                case FloatTrackProperty.MarginAll:
                    ve.style.marginLeft = value;
                    ve.style.marginRight = value;
                    ve.style.marginTop = value;
                    ve.style.marginBottom = value;
                    break;
                case FloatTrackProperty.PaddingAll:
                    ve.style.paddingLeft = value;
                    ve.style.paddingRight = value;
                    ve.style.paddingTop = value;
                    ve.style.paddingBottom = value;
                    break;
                case FloatTrackProperty.BorderWidthAll:
                    ve.style.borderLeftWidth = value;
                    ve.style.borderRightWidth = value;
                    ve.style.borderTopWidth = value;
                    ve.style.borderBottomWidth = value;
                    break;
                case FloatTrackProperty.BorderRadiusAll:
                    ve.style.borderTopLeftRadius = value;
                    ve.style.borderTopRightRadius = value;
                    ve.style.borderBottomLeftRadius = value;
                    ve.style.borderBottomRightRadius = value;
                    break;
                case FloatTrackProperty.TranslateX:
                {
                    float y = ve.resolvedStyle.translate.y;
                    ve.style.translate = new Translate(value, y, 0f);
                    break;
                }
                case FloatTrackProperty.TranslateY:
                {
                    float x = ve.resolvedStyle.translate.x;
                    ve.style.translate = new Translate(x, value, 0f);
                    break;
                }
            }
        }

        static void ApplyColor(VisualElement ve, ColorTrackProperty property, Color value)
        {
            switch (property)
            {
                case ColorTrackProperty.BackgroundColor:
                    ve.style.backgroundColor = value;
                    break;
                case ColorTrackProperty.TextColor:
                    ve.style.color = value;
                    break;
                case ColorTrackProperty.BorderColorAll:
                    ve.style.borderLeftColor = value;
                    ve.style.borderRightColor = value;
                    ve.style.borderTopColor = value;
                    ve.style.borderBottomColor = value;
                    break;
            }
        }

        static void ApplyVector(VisualElement ve, VectorTrackProperty property, Vector2 value)
        {
            switch (property)
            {
                case VectorTrackProperty.Position:
                    ve.style.left = value.x;
                    ve.style.top = value.y;
                    break;
                case VectorTrackProperty.Scale:
                    ve.style.scale = new Scale(new Vector3(value.x, value.y, 1f));
                    break;
                case VectorTrackProperty.Size:
                    ve.style.width = value.x;
                    ve.style.height = value.y;
                    break;
                case VectorTrackProperty.Translate:
                    ve.style.translate = new Translate(value.x, value.y, 0f);
                    break;
            }
        }
    }
}
