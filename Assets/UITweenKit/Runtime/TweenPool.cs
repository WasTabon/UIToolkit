using System.Collections.Generic;

namespace UITweenKit
{
    internal static class TweenPool<T>
    {
        const int MaxPoolSize = 256;
        static readonly Stack<Tween<T>> _pool = new Stack<Tween<T>>();

        public static Tween<T> Get()
        {
            if (UITween.PoolingEnabled && _pool.Count > 0)
            {
                Tween<T> reused = _pool.Pop();
                reused.PrepareForReuse();
                return reused;
            }
            return new Tween<T>();
        }

        public static void Return(Tween<T> tween)
        {
            if (!UITween.PoolingEnabled)
            {
                return;
            }
            if (tween == null || tween.IsPooled)
            {
                return;
            }
            if (_pool.Count >= MaxPoolSize)
            {
                return;
            }
            tween.MarkPooled();
            _pool.Push(tween);
        }

        public static void Clear()
        {
            _pool.Clear();
        }
    }
}
