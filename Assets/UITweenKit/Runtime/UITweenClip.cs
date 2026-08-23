using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace UITweenKit
{
    public enum BindMode
    {
        ByName,
        BySelector
    }

    public enum FloatTrackProperty
    {
        Opacity,
        PositionX,
        PositionY,
        ScaleX,
        ScaleY,
        Rotation,
        Width,
        Height,
        MarginAll,
        PaddingAll,
        BorderWidthAll,
        BorderRadiusAll,
        TranslateX,
        TranslateY
    }

    public enum ColorTrackProperty
    {
        BackgroundColor,
        TextColor,
        BorderColorAll
    }

    public enum VectorTrackProperty
    {
        Position,
        Scale,
        Size,
        Translate
    }

    [Serializable]
    public struct FloatKey
    {
        public float time;
        public float value;
        public Ease easeToNext;
    }

    [Serializable]
    public struct ColorKey
    {
        public float time;
        public Color value;
        public Ease easeToNext;
    }

    [Serializable]
    public struct VectorKey
    {
        public float time;
        public Vector2 value;
        public Ease easeToNext;
    }

    [Serializable]
    public struct ClipMarker
    {
        public float time;
        public string name;
    }

    [Serializable]
    public class FloatTrack
    {
        public BindMode bindMode;
        public string targetName;
        public string targetSelector;
        public FloatTrackProperty property;
        public bool muted;
        public List<FloatKey> keys = new List<FloatKey>();
    }

    [Serializable]
    public class ColorTrack
    {
        public BindMode bindMode;
        public string targetName;
        public string targetSelector;
        public ColorTrackProperty property;
        public bool muted;
        public List<ColorKey> keys = new List<ColorKey>();
    }

    [Serializable]
    public class VectorTrack
    {
        public BindMode bindMode;
        public string targetName;
        public string targetSelector;
        public VectorTrackProperty property;
        public bool muted;
        public List<VectorKey> keys = new List<VectorKey>();
    }

    [CreateAssetMenu(fileName = "UITweenClip", menuName = "UI Tween Kit/Tween Clip")]
    public sealed class UITweenClip : ScriptableObject
    {
        public float duration = 1f;
        public int frameRate = 60;
        public List<FloatTrack> floatTracks = new List<FloatTrack>();
        public List<ColorTrack> colorTracks = new List<ColorTrack>();
        public List<VectorTrack> vectorTracks = new List<VectorTrack>();
        public List<ClipMarker> markers = new List<ClipMarker>();

        internal static readonly Comparison<FloatKey> FloatKeyByTime = (a, b) => a.time.CompareTo(b.time);
        internal static readonly Comparison<ColorKey> ColorKeyByTime = (a, b) => a.time.CompareTo(b.time);
        internal static readonly Comparison<VectorKey> VectorKeyByTime = (a, b) => a.time.CompareTo(b.time);
        internal static readonly Comparison<ClipMarker> MarkerByTime = (a, b) => a.time.CompareTo(b.time);

        public int TotalTrackCount => floatTracks.Count + colorTracks.Count + vectorTracks.Count;

        public float LastKeyTime
        {
            get
            {
                float last = 0f;
                for (int i = 0; i < floatTracks.Count; i++)
                {
                    List<FloatKey> keys = floatTracks[i].keys;
                    for (int k = 0; k < keys.Count; k++)
                    {
                        if (keys[k].time > last)
                        {
                            last = keys[k].time;
                        }
                    }
                }
                for (int i = 0; i < colorTracks.Count; i++)
                {
                    List<ColorKey> keys = colorTracks[i].keys;
                    for (int k = 0; k < keys.Count; k++)
                    {
                        if (keys[k].time > last)
                        {
                            last = keys[k].time;
                        }
                    }
                }
                for (int i = 0; i < vectorTracks.Count; i++)
                {
                    List<VectorKey> keys = vectorTracks[i].keys;
                    for (int k = 0; k < keys.Count; k++)
                    {
                        if (keys[k].time > last)
                        {
                            last = keys[k].time;
                        }
                    }
                }
                return last;
            }
        }

        public float EffectiveDuration => duration > 0f ? duration : LastKeyTime;

        public void SortTrackKeys()
        {
            for (int i = 0; i < floatTracks.Count; i++)
            {
                floatTracks[i].keys.Sort(FloatKeyByTime);
            }
            for (int i = 0; i < colorTracks.Count; i++)
            {
                colorTracks[i].keys.Sort(ColorKeyByTime);
            }
            for (int i = 0; i < vectorTracks.Count; i++)
            {
                vectorTracks[i].keys.Sort(VectorKeyByTime);
            }
        }

        public UITweenClipBinding CreateBinding(VisualElement root)
        {
            return new UITweenClipBinding(this, root);
        }

        public void SortMarkers()
        {
            markers.Sort(MarkerByTime);
        }

        public UITweenClipBinding Bind(VisualElement root)
        {
            return new UITweenClipBinding(this, root);
        }

        public void Sample(VisualElement root, float time)
        {
            new UITweenClipBinding(this, root).Sample(time);
        }

        public Tween<float> Play(VisualElement root)
        {
            UITweenClipBinding binding = new UITweenClipBinding(this, root);
            float clipDuration = binding.Duration;
            Tween<float> driver = UITween.To(
                () => 0f,
                progress => binding.Sample(progress * clipDuration),
                1f,
                clipDuration).SetEase(Ease.Linear);
            if (root != null)
            {
                driver.SetTarget(root);
            }
            return driver;
        }
    }
}
