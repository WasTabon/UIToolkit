using UnityEngine;

namespace UITweenKit
{
    public static class Easing
    {
        const float HalfPi = Mathf.PI / 2f;
        const float TwoPi = Mathf.PI * 2f;
        const float Back1 = 1.70158f;
        const float Back2 = Back1 * 1.525f;
        const float Back3 = Back1 + 1f;

        public static float Evaluate(Ease ease, float t)
        {
            switch (ease)
            {
                case Ease.Linear:
                    return t;

                case Ease.InQuad:
                    return t * t;
                case Ease.OutQuad:
                    return t * (2f - t);
                case Ease.InOutQuad:
                    return t < 0.5f ? 2f * t * t : -1f + (4f - 2f * t) * t;

                case Ease.InCubic:
                    return t * t * t;
                case Ease.OutCubic:
                {
                    float f = t - 1f;
                    return f * f * f + 1f;
                }
                case Ease.InOutCubic:
                    return t < 0.5f ? 4f * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f;

                case Ease.InQuart:
                    return t * t * t * t;
                case Ease.OutQuart:
                {
                    float f = t - 1f;
                    return 1f - f * f * f * f;
                }
                case Ease.InOutQuart:
                    return t < 0.5f ? 8f * t * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 4f) / 2f;

                case Ease.InQuint:
                    return t * t * t * t * t;
                case Ease.OutQuint:
                {
                    float f = t - 1f;
                    return 1f + f * f * f * f * f;
                }
                case Ease.InOutQuint:
                    return t < 0.5f ? 16f * t * t * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 5f) / 2f;

                case Ease.InSine:
                    return 1f - Mathf.Cos(t * HalfPi);
                case Ease.OutSine:
                    return Mathf.Sin(t * HalfPi);
                case Ease.InOutSine:
                    return -(Mathf.Cos(Mathf.PI * t) - 1f) / 2f;

                case Ease.InExpo:
                    return t <= 0f ? 0f : Mathf.Pow(2f, 10f * t - 10f);
                case Ease.OutExpo:
                    return t >= 1f ? 1f : 1f - Mathf.Pow(2f, -10f * t);
                case Ease.InOutExpo:
                {
                    if (t <= 0f) return 0f;
                    if (t >= 1f) return 1f;
                    return t < 0.5f
                        ? Mathf.Pow(2f, 20f * t - 10f) / 2f
                        : (2f - Mathf.Pow(2f, -20f * t + 10f)) / 2f;
                }

                case Ease.InCirc:
                    return 1f - Mathf.Sqrt(1f - t * t);
                case Ease.OutCirc:
                {
                    float f = t - 1f;
                    return Mathf.Sqrt(1f - f * f);
                }
                case Ease.InOutCirc:
                    return t < 0.5f
                        ? (1f - Mathf.Sqrt(1f - Mathf.Pow(2f * t, 2f))) / 2f
                        : (Mathf.Sqrt(1f - Mathf.Pow(-2f * t + 2f, 2f)) + 1f) / 2f;

                case Ease.InBack:
                    return Back3 * t * t * t - Back1 * t * t;
                case Ease.OutBack:
                {
                    float f = t - 1f;
                    return 1f + Back3 * f * f * f + Back1 * f * f;
                }
                case Ease.InOutBack:
                    return t < 0.5f
                        ? Mathf.Pow(2f * t, 2f) * ((Back2 + 1f) * 2f * t - Back2) / 2f
                        : (Mathf.Pow(2f * t - 2f, 2f) * ((Back2 + 1f) * (t * 2f - 2f) + Back2) + 2f) / 2f;

                case Ease.InElastic:
                {
                    if (t <= 0f) return 0f;
                    if (t >= 1f) return 1f;
                    const float c4 = TwoPi / 3f;
                    return -Mathf.Pow(2f, 10f * t - 10f) * Mathf.Sin((t * 10f - 10.75f) * c4);
                }
                case Ease.OutElastic:
                {
                    if (t <= 0f) return 0f;
                    if (t >= 1f) return 1f;
                    const float c4 = TwoPi / 3f;
                    return Mathf.Pow(2f, -10f * t) * Mathf.Sin((t * 10f - 0.75f) * c4) + 1f;
                }
                case Ease.InOutElastic:
                {
                    if (t <= 0f) return 0f;
                    if (t >= 1f) return 1f;
                    const float c5 = TwoPi / 4.5f;
                    return t < 0.5f
                        ? -(Mathf.Pow(2f, 20f * t - 10f) * Mathf.Sin((20f * t - 11.125f) * c5)) / 2f
                        : (Mathf.Pow(2f, -20f * t + 10f) * Mathf.Sin((20f * t - 11.125f) * c5)) / 2f + 1f;
                }

                case Ease.InBounce:
                    return 1f - OutBounce(1f - t);
                case Ease.OutBounce:
                    return OutBounce(t);
                case Ease.InOutBounce:
                    return t < 0.5f
                        ? (1f - OutBounce(1f - 2f * t)) / 2f
                        : (1f + OutBounce(2f * t - 1f)) / 2f;

                default:
                    return t;
            }
        }

        static float OutBounce(float t)
        {
            const float n1 = 7.5625f;
            const float d1 = 2.75f;
            if (t < 1f / d1)
            {
                return n1 * t * t;
            }
            if (t < 2f / d1)
            {
                t -= 1.5f / d1;
                return n1 * t * t + 0.75f;
            }
            if (t < 2.5f / d1)
            {
                t -= 2.25f / d1;
                return n1 * t * t + 0.9375f;
            }
            t -= 2.625f / d1;
            return n1 * t * t + 0.984375f;
        }
    }
}
