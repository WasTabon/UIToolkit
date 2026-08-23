using UnityEngine;

namespace UITweenKit.Editor
{
    public static class UITweenTimelineMath
    {
        public const float MinPixelsPerSecond = 20f;
        public const float MaxPixelsPerSecond = 2000f;

        static readonly float[] StepMultipliers = { 1f, 2f, 5f, 10f };

        public static float TimeToPixel(float time, float timeOffset, float pixelsPerSecond)
        {
            return (time - timeOffset) * pixelsPerSecond;
        }

        public static float PixelToTime(float pixel, float timeOffset, float pixelsPerSecond)
        {
            return timeOffset + pixel / pixelsPerSecond;
        }

        public static float ClampZoom(float pixelsPerSecond)
        {
            return Mathf.Clamp(pixelsPerSecond, MinPixelsPerSecond, MaxPixelsPerSecond);
        }

        public static float OffsetForZoomPivot(float pivotTime, float pivotPixel, float pixelsPerSecond)
        {
            return pivotTime - pivotPixel / pixelsPerSecond;
        }

        public static float NiceStep(float pixelsPerSecond, float minPixels)
        {
            float safePps = Mathf.Max(0.0001f, pixelsPerSecond);
            float minStep = minPixels / safePps;
            float magnitude = Mathf.Pow(10f, Mathf.Floor(Mathf.Log10(minStep)));
            for (int i = 0; i < StepMultipliers.Length; i++)
            {
                float step = magnitude * StepMultipliers[i];
                if (step * safePps >= minPixels)
                {
                    return step;
                }
            }
            return magnitude * 10f;
        }
    }
}
