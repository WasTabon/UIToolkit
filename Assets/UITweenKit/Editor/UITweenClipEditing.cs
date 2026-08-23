using System;
using System.Collections.Generic;
using UnityEngine;

namespace UITweenKit.Editor
{
    public static class UITweenClipEditing
    {
        static readonly Comparison<FloatKey> FloatByTime = (a, b) => a.time.CompareTo(b.time);
        static readonly Comparison<ColorKey> ColorByTime = (a, b) => a.time.CompareTo(b.time);
        static readonly Comparison<VectorKey> VectorByTime = (a, b) => a.time.CompareTo(b.time);
        static readonly Comparison<ClipMarker> MarkerByTime = (a, b) => a.time.CompareTo(b.time);

        public static float Snap(float time, int frameRate, bool snapEnabled)
        {
            time = Mathf.Max(0f, time);
            if (!snapEnabled || frameRate <= 0)
            {
                return time;
            }
            float frame = 1f / frameRate;
            return Mathf.Round(time / frame) * frame;
        }

        public static float DuplicateTolerance(int frameRate)
        {
            return frameRate > 0 ? 0.5f / frameRate : 0.0005f;
        }

        public static float DefaultFloatValue(FloatTrackProperty property)
        {
            switch (property)
            {
                case FloatTrackProperty.Opacity:
                case FloatTrackProperty.ScaleX:
                case FloatTrackProperty.ScaleY:
                    return 1f;
                default:
                    return 0f;
            }
        }

        public static Color DefaultColorValue(ColorTrackProperty property)
        {
            return Color.white;
        }

        public static Vector2 DefaultVectorValue(VectorTrackProperty property)
        {
            return property == VectorTrackProperty.Scale ? new Vector2(1f, 1f) : Vector2.zero;
        }

        public static float EvaluateFloat(FloatTrack track, float time)
        {
            int prev;
            int next;
            if (!FindSegment(track.keys.Count, i => track.keys[i].time, time, out prev, out next))
            {
                return DefaultFloatValue(track.property);
            }
            if (prev < 0)
            {
                return track.keys[next].value;
            }
            if (next < 0)
            {
                return track.keys[prev].value;
            }
            FloatKey a = track.keys[prev];
            FloatKey b = track.keys[next];
            float t = SegmentProgress(a.time, b.time, time, a.easeToNext);
            return Mathf.LerpUnclamped(a.value, b.value, t);
        }

        public static Color EvaluateColor(ColorTrack track, float time)
        {
            int prev;
            int next;
            if (!FindSegment(track.keys.Count, i => track.keys[i].time, time, out prev, out next))
            {
                return DefaultColorValue(track.property);
            }
            if (prev < 0)
            {
                return track.keys[next].value;
            }
            if (next < 0)
            {
                return track.keys[prev].value;
            }
            ColorKey a = track.keys[prev];
            ColorKey b = track.keys[next];
            float t = SegmentProgress(a.time, b.time, time, a.easeToNext);
            return Color.LerpUnclamped(a.value, b.value, t);
        }

        public static Vector2 EvaluateVector(VectorTrack track, float time)
        {
            int prev;
            int next;
            if (!FindSegment(track.keys.Count, i => track.keys[i].time, time, out prev, out next))
            {
                return DefaultVectorValue(track.property);
            }
            if (prev < 0)
            {
                return track.keys[next].value;
            }
            if (next < 0)
            {
                return track.keys[prev].value;
            }
            VectorKey a = track.keys[prev];
            VectorKey b = track.keys[next];
            float t = SegmentProgress(a.time, b.time, time, a.easeToNext);
            return Vector2.LerpUnclamped(a.value, b.value, t);
        }

        static bool FindSegment(int count, Func<int, float> timeAt, float time, out int prev, out int next)
        {
            prev = -1;
            next = -1;
            if (count == 0)
            {
                return false;
            }
            float bestPrevTime = float.MinValue;
            float bestNextTime = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                float t = timeAt(i);
                if (t <= time && t >= bestPrevTime)
                {
                    bestPrevTime = t;
                    prev = i;
                }
                if (t >= time && t < bestNextTime)
                {
                    bestNextTime = t;
                    next = i;
                }
            }
            if (prev >= 0 && next >= 0 && Mathf.Approximately(bestPrevTime, bestNextTime))
            {
                next = prev;
            }
            return true;
        }

        static float SegmentProgress(float startTime, float endTime, float time, Ease ease)
        {
            float span = endTime - startTime;
            if (span <= 0f)
            {
                return 0f;
            }
            return Easing.Evaluate(ease, (time - startTime) / span);
        }

        public static int AddFloatKey(FloatTrack track, float time, int frameRate)
        {
            int existing = FindKeyNear(track.keys.Count, i => track.keys[i].time, time, DuplicateTolerance(frameRate));
            if (existing >= 0)
            {
                return existing;
            }
            FloatKey key = new FloatKey
            {
                time = time,
                value = EvaluateFloat(track, time),
                easeToNext = InheritEase(track.keys.Count, i => track.keys[i].time, i => track.keys[i].easeToNext, time)
            };
            track.keys.Add(key);
            return SortKeysTracking(track.keys, track.keys.Count - 1, FloatByTime);
        }

        public static int AddColorKey(ColorTrack track, float time, int frameRate)
        {
            int existing = FindKeyNear(track.keys.Count, i => track.keys[i].time, time, DuplicateTolerance(frameRate));
            if (existing >= 0)
            {
                return existing;
            }
            ColorKey key = new ColorKey
            {
                time = time,
                value = EvaluateColor(track, time),
                easeToNext = InheritEase(track.keys.Count, i => track.keys[i].time, i => track.keys[i].easeToNext, time)
            };
            track.keys.Add(key);
            return SortKeysTracking(track.keys, track.keys.Count - 1, ColorByTime);
        }

        public static int AddVectorKey(VectorTrack track, float time, int frameRate)
        {
            int existing = FindKeyNear(track.keys.Count, i => track.keys[i].time, time, DuplicateTolerance(frameRate));
            if (existing >= 0)
            {
                return existing;
            }
            VectorKey key = new VectorKey
            {
                time = time,
                value = EvaluateVector(track, time),
                easeToNext = InheritEase(track.keys.Count, i => track.keys[i].time, i => track.keys[i].easeToNext, time)
            };
            track.keys.Add(key);
            return SortKeysTracking(track.keys, track.keys.Count - 1, VectorByTime);
        }

        static int FindKeyNear(int count, Func<int, float> timeAt, float time, float tolerance)
        {
            for (int i = 0; i < count; i++)
            {
                if (Mathf.Abs(timeAt(i) - time) <= tolerance)
                {
                    return i;
                }
            }
            return -1;
        }

        static Ease InheritEase(int count, Func<int, float> timeAt, Func<int, Ease> easeAt, float time)
        {
            int prevIndex = -1;
            float prevTime = float.MinValue;
            int firstIndex = -1;
            float firstTime = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                float t = timeAt(i);
                if (t <= time && t >= prevTime)
                {
                    prevTime = t;
                    prevIndex = i;
                }
                if (t < firstTime)
                {
                    firstTime = t;
                    firstIndex = i;
                }
            }
            if (prevIndex >= 0)
            {
                return easeAt(prevIndex);
            }
            if (firstIndex >= 0)
            {
                return easeAt(firstIndex);
            }
            return Ease.Linear;
        }

        public static int SortFloatTrackTracking(FloatTrack track, int trackedIndex)
        {
            return SortKeysTracking(track.keys, trackedIndex, FloatByTime);
        }

        public static int SortColorTrackTracking(ColorTrack track, int trackedIndex)
        {
            return SortKeysTracking(track.keys, trackedIndex, ColorByTime);
        }

        public static int SortVectorTrackTracking(VectorTrack track, int trackedIndex)
        {
            return SortKeysTracking(track.keys, trackedIndex, VectorByTime);
        }

        static int SortKeysTracking<T>(List<T> keys, int trackedIndex, Comparison<T> comparison)
        {
            if (trackedIndex < 0 || trackedIndex >= keys.Count)
            {
                keys.Sort(comparison);
                return -1;
            }
            T tracked = keys[trackedIndex];
            keys.Sort(comparison);
            return keys.IndexOf(tracked);
        }

        public static string InferDefaultTarget(UITweenClip clip)
        {
            for (int i = 0; i < clip.floatTracks.Count; i++)
            {
                if (clip.floatTracks[i].bindMode == BindMode.ByName && !string.IsNullOrEmpty(clip.floatTracks[i].targetName))
                {
                    return clip.floatTracks[i].targetName;
                }
            }
            for (int i = 0; i < clip.colorTracks.Count; i++)
            {
                if (clip.colorTracks[i].bindMode == BindMode.ByName && !string.IsNullOrEmpty(clip.colorTracks[i].targetName))
                {
                    return clip.colorTracks[i].targetName;
                }
            }
            for (int i = 0; i < clip.vectorTracks.Count; i++)
            {
                if (clip.vectorTracks[i].bindMode == BindMode.ByName && !string.IsNullOrEmpty(clip.vectorTracks[i].targetName))
                {
                    return clip.vectorTracks[i].targetName;
                }
            }
            return "";
        }

        public static FloatTrack DuplicateFloatTrack(FloatTrack source)
        {
            FloatTrack copy = new FloatTrack();
            copy.bindMode = source.bindMode;
            copy.targetName = source.targetName;
            copy.targetSelector = source.targetSelector;
            copy.property = source.property;
            copy.muted = source.muted;
            copy.keys.AddRange(source.keys);
            return copy;
        }

        public static ColorTrack DuplicateColorTrack(ColorTrack source)
        {
            ColorTrack copy = new ColorTrack();
            copy.bindMode = source.bindMode;
            copy.targetName = source.targetName;
            copy.targetSelector = source.targetSelector;
            copy.property = source.property;
            copy.muted = source.muted;
            copy.keys.AddRange(source.keys);
            return copy;
        }

        public static VectorTrack DuplicateVectorTrack(VectorTrack source)
        {
            VectorTrack copy = new VectorTrack();
            copy.bindMode = source.bindMode;
            copy.targetName = source.targetName;
            copy.targetSelector = source.targetSelector;
            copy.property = source.property;
            copy.muted = source.muted;
            copy.keys.AddRange(source.keys);
            return copy;
        }

        public static FloatTrack FindOrCreateFloatTrack(UITweenClip clip, string targetName, FloatTrackProperty property)
        {
            for (int i = 0; i < clip.floatTracks.Count; i++)
            {
                FloatTrack track = clip.floatTracks[i];
                if (track.bindMode == BindMode.ByName && track.targetName == targetName && track.property == property)
                {
                    return track;
                }
            }
            FloatTrack created = new FloatTrack();
            created.bindMode = BindMode.ByName;
            created.targetName = targetName;
            created.property = property;
            clip.floatTracks.Add(created);
            return created;
        }

        public static ColorTrack FindOrCreateColorTrack(UITweenClip clip, string targetName, ColorTrackProperty property)
        {
            for (int i = 0; i < clip.colorTracks.Count; i++)
            {
                ColorTrack track = clip.colorTracks[i];
                if (track.bindMode == BindMode.ByName && track.targetName == targetName && track.property == property)
                {
                    return track;
                }
            }
            ColorTrack created = new ColorTrack();
            created.bindMode = BindMode.ByName;
            created.targetName = targetName;
            created.property = property;
            clip.colorTracks.Add(created);
            return created;
        }

        static void ExtendDurationForRecordedKey(UITweenClip clip, float time)
        {
            if (clip.duration > 0f && time > clip.duration)
            {
                clip.duration = time;
            }
        }

        public static int RecordFloatKey(UITweenClip clip, string targetName, FloatTrackProperty property, float time, float value, int frameRate)
        {
            ExtendDurationForRecordedKey(clip, time);
            FloatTrack track = FindOrCreateFloatTrack(clip, targetName, property);
            float tolerance = DuplicateTolerance(frameRate);
            for (int i = 0; i < track.keys.Count; i++)
            {
                if (Mathf.Abs(track.keys[i].time - time) <= tolerance)
                {
                    FloatKey existing = track.keys[i];
                    existing.value = value;
                    track.keys[i] = existing;
                    return i;
                }
            }
            FloatKey key = new FloatKey
            {
                time = time,
                value = value,
                easeToNext = InheritEase(track.keys.Count, i => track.keys[i].time, i => track.keys[i].easeToNext, time)
            };
            track.keys.Add(key);
            return SortKeysTracking(track.keys, track.keys.Count - 1, FloatByTime);
        }

        public static int RecordColorKey(UITweenClip clip, string targetName, ColorTrackProperty property, float time, Color value, int frameRate)
        {
            ExtendDurationForRecordedKey(clip, time);
            ColorTrack track = FindOrCreateColorTrack(clip, targetName, property);
            float tolerance = DuplicateTolerance(frameRate);
            for (int i = 0; i < track.keys.Count; i++)
            {
                if (Mathf.Abs(track.keys[i].time - time) <= tolerance)
                {
                    ColorKey existing = track.keys[i];
                    existing.value = value;
                    track.keys[i] = existing;
                    return i;
                }
            }
            ColorKey key = new ColorKey
            {
                time = time,
                value = value,
                easeToNext = InheritEase(track.keys.Count, i => track.keys[i].time, i => track.keys[i].easeToNext, time)
            };
            track.keys.Add(key);
            return SortKeysTracking(track.keys, track.keys.Count - 1, ColorByTime);
        }

        public static VectorTrack FindOrCreateVectorTrack(UITweenClip clip, string targetName, VectorTrackProperty property)
        {
            for (int i = 0; i < clip.vectorTracks.Count; i++)
            {
                VectorTrack track = clip.vectorTracks[i];
                if (track.bindMode == BindMode.ByName && track.targetName == targetName && track.property == property)
                {
                    return track;
                }
            }
            VectorTrack created = new VectorTrack();
            created.bindMode = BindMode.ByName;
            created.targetName = targetName;
            created.property = property;
            clip.vectorTracks.Add(created);
            return created;
        }

        public static int RecordVectorKey(UITweenClip clip, string targetName, VectorTrackProperty property, float time, Vector2 value, int frameRate)
        {
            ExtendDurationForRecordedKey(clip, time);
            VectorTrack track = FindOrCreateVectorTrack(clip, targetName, property);
            float tolerance = DuplicateTolerance(frameRate);
            for (int i = 0; i < track.keys.Count; i++)
            {
                if (Mathf.Abs(track.keys[i].time - time) <= tolerance)
                {
                    VectorKey existing = track.keys[i];
                    existing.value = value;
                    track.keys[i] = existing;
                    return i;
                }
            }
            VectorKey key = new VectorKey
            {
                time = time,
                value = value,
                easeToNext = InheritEase(track.keys.Count, i => track.keys[i].time, i => track.keys[i].easeToNext, time)
            };
            track.keys.Add(key);
            return SortKeysTracking(track.keys, track.keys.Count - 1, VectorByTime);
        }

        public static int AddMarker(UITweenClip clip, float time)
        {
            ClipMarker marker = new ClipMarker
            {
                time = time,
                name = UniqueMarkerName(clip)
            };
            clip.markers.Add(marker);
            return SortKeysTracking(clip.markers, clip.markers.Count - 1, MarkerByTime);
        }

        public static int SortMarkersTracking(UITweenClip clip, int trackedIndex)
        {
            return SortKeysTracking(clip.markers, trackedIndex, MarkerByTime);
        }

        static string UniqueMarkerName(UITweenClip clip)
        {
            const string baseName = "marker";
            bool taken = false;
            for (int i = 0; i < clip.markers.Count; i++)
            {
                if (clip.markers[i].name == baseName)
                {
                    taken = true;
                    break;
                }
            }
            if (!taken)
            {
                return baseName;
            }
            int suffix = 1;
            while (true)
            {
                string candidate = baseName + " " + suffix;
                bool exists = false;
                for (int i = 0; i < clip.markers.Count; i++)
                {
                    if (clip.markers[i].name == candidate)
                    {
                        exists = true;
                        break;
                    }
                }
                if (!exists)
                {
                    return candidate;
                }
                suffix++;
            }
        }
    }
}
