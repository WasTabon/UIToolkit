using UnityEngine;
using UnityEngine.UIElements;
using UITweenKit;

namespace UITweenKitSamples
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class NotificationsDemo : MonoBehaviour
    {
        VisualElement _root;
        VisualElement _stack;
        int _counter;

        void OnEnable()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            if (root == null)
            {
                return;
            }
            root.RegisterCallback<GeometryChangedEvent>(OnReady);
        }

        void OnReady(GeometryChangedEvent evt)
        {
            _root = (VisualElement)evt.currentTarget;
            _root.UnregisterCallback<GeometryChangedEvent>(OnReady);

            _root.style.flexGrow = 1f;
            _root.style.backgroundColor = new Color(0.10f, 0.11f, 0.14f);

            _stack = new VisualElement();
            _stack.style.position = Position.Absolute;
            _stack.style.right = 20f;
            _stack.style.top = 20f;
            _stack.style.width = 240f;
            _root.Add(_stack);

            var hint = new Label("Click anywhere to push a notification");
            hint.style.position = Position.Absolute;
            hint.style.left = 24f;
            hint.style.top = 24f;
            hint.style.color = new Color(0.7f, 0.7f, 0.75f);
            _root.Add(hint);

            _root.RegisterCallback<PointerDownEvent>(_ => Push());
            Push();
        }

        void Push()
        {
            _counter++;
            var toast = new VisualElement();
            toast.style.height = 48f;
            toast.style.marginBottom = 10f;
            toast.style.backgroundColor = new Color(0.24f, 0.45f, 0.85f);
            toast.style.borderTopLeftRadius = 8f;
            toast.style.borderTopRightRadius = 8f;
            toast.style.borderBottomLeftRadius = 8f;
            toast.style.borderBottomRightRadius = 8f;
            toast.style.paddingLeft = 14f;
            toast.style.justifyContent = Justify.Center;

            var label = new Label("Notification #" + _counter);
            label.style.color = Color.white;
            toast.Add(label);

            _stack.Add(toast);

            toast.TweenSlideIn(SlideEdge.Right, 0.35f);

            toast.TweenFade(1f, 0.3f)
                .SetDelay(2.5f)
                .OnComplete(() =>
                {
                    toast.TweenSlideOut(SlideEdge.Right, 0.3f)
                        .OnComplete(() =>
                        {
                            if (toast.parent != null)
                            {
                                toast.RemoveFromHierarchy();
                            }
                        });
                });
        }
    }
}
