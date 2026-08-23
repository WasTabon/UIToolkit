using UnityEngine;

namespace UITweenKit.Editor
{
    public enum ClipTemplate
    {
        FadeIn,
        FadeOut,
        SlideInFromTop,
        SlideInFromBottom,
        PopIn,
        Pulse
    }

    public static class UITweenClipTemplates
    {
        public static void Apply(UITweenClip clip, ClipTemplate template, string targetName)
        {
            switch (template)
            {
                case ClipTemplate.FadeIn:
                    AddFloat(clip, targetName, FloatTrackProperty.Opacity,
                        Key(0f, 0f, Ease.OutQuad), Key(0.3f, 1f, Ease.Linear));
                    Extend(clip, 0.3f);
                    break;
                case ClipTemplate.FadeOut:
                    AddFloat(clip, targetName, FloatTrackProperty.Opacity,
                        Key(0f, 1f, Ease.InQuad), Key(0.3f, 0f, Ease.Linear));
                    Extend(clip, 0.3f);
                    break;
                case ClipTemplate.SlideInFromTop:
                    AddFloat(clip, targetName, FloatTrackProperty.TranslateY,
                        Key(0f, -40f, Ease.OutCubic), Key(0.35f, 0f, Ease.Linear));
                    AddFloat(clip, targetName, FloatTrackProperty.Opacity,
                        Key(0f, 0f, Ease.OutQuad), Key(0.35f, 1f, Ease.Linear));
                    Extend(clip, 0.35f);
                    break;
                case ClipTemplate.SlideInFromBottom:
                    AddFloat(clip, targetName, FloatTrackProperty.TranslateY,
                        Key(0f, 40f, Ease.OutCubic), Key(0.35f, 0f, Ease.Linear));
                    AddFloat(clip, targetName, FloatTrackProperty.Opacity,
                        Key(0f, 0f, Ease.OutQuad), Key(0.35f, 1f, Ease.Linear));
                    Extend(clip, 0.35f);
                    break;
                case ClipTemplate.PopIn:
                    AddVector(clip, targetName, VectorTrackProperty.Scale,
                        VKey(0f, new Vector2(0f, 0f), Ease.OutBack), VKey(0.35f, new Vector2(1f, 1f), Ease.Linear));
                    AddFloat(clip, targetName, FloatTrackProperty.Opacity,
                        Key(0f, 0f, Ease.OutQuad), Key(0.2f, 1f, Ease.Linear));
                    Extend(clip, 0.35f);
                    break;
                case ClipTemplate.Pulse:
                    AddVector(clip, targetName, VectorTrackProperty.Scale,
                        VKey(0f, new Vector2(1f, 1f), Ease.InOutQuad), VKey(0.4f, new Vector2(1.08f, 1.08f), Ease.InOutQuad), VKey(0.8f, new Vector2(1f, 1f), Ease.Linear));
                    Extend(clip, 0.8f);
                    break;
            }
        }

        static FloatKey Key(float time, float value, Ease ease)
        {
            return new FloatKey { time = time, value = value, easeToNext = ease };
        }

        static VectorKey VKey(float time, Vector2 value, Ease ease)
        {
            return new VectorKey { time = time, value = value, easeToNext = ease };
        }

        static void AddFloat(UITweenClip clip, string targetName, FloatTrackProperty property, params FloatKey[] keys)
        {
            FloatTrack track = new FloatTrack();
            track.bindMode = BindMode.ByName;
            track.targetName = targetName;
            track.property = property;
            track.keys.AddRange(keys);
            clip.floatTracks.Add(track);
        }

        static void AddVector(UITweenClip clip, string targetName, VectorTrackProperty property, params VectorKey[] keys)
        {
            VectorTrack track = new VectorTrack();
            track.bindMode = BindMode.ByName;
            track.targetName = targetName;
            track.property = property;
            track.keys.AddRange(keys);
            clip.vectorTracks.Add(track);
        }

        static void Extend(UITweenClip clip, float atLeast)
        {
            if (clip.duration < atLeast)
            {
                clip.duration = atLeast;
            }
        }
    }
}
