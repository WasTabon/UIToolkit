using UnityEngine;

namespace UITweenKit
{
    static class UITweenDomainReset
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            TweenRunner.ResetForDomainReload();
            UITween.PoolingEnabled = true;
            TweenPool<float>.Clear();
            TweenPool<Vector2>.Clear();
            TweenPool<Vector3>.Clear();
            TweenPool<Color>.Clear();
            TweenPool<int>.Clear();
        }
    }
}
