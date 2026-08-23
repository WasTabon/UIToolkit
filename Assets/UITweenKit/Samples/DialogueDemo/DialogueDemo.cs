using UnityEngine;
using UnityEngine.UIElements;
using UITweenKit;

namespace UITweenKitSamples
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class DialogueDemo : MonoBehaviour
    {
        static readonly string[] Lines =
        {
            "Hello, traveler. Welcome to our village.",
            "Dark times have fallen upon these lands.",
            "Will you help us drive back the shadow?",
            "Then let your journey begin."
        };

        VisualElement _portrait;
        Label _text;
        int _index;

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
            var root = (VisualElement)evt.currentTarget;
            root.UnregisterCallback<GeometryChangedEvent>(OnReady);

            root.style.flexGrow = 1f;
            root.style.backgroundColor = new Color(0.10f, 0.11f, 0.14f);
            root.style.justifyContent = Justify.FlexEnd;

            var box = new VisualElement();
            box.style.height = 140f;
            box.style.marginLeft = 20f;
            box.style.marginRight = 20f;
            box.style.marginBottom = 20f;
            box.style.backgroundColor = new Color(0.16f, 0.17f, 0.22f);
            box.style.borderTopLeftRadius = 10f;
            box.style.borderTopRightRadius = 10f;
            box.style.borderBottomLeftRadius = 10f;
            box.style.borderBottomRightRadius = 10f;
            box.style.paddingLeft = 16f;
            box.style.paddingTop = 16f;
            box.style.flexDirection = FlexDirection.Row;
            root.Add(box);

            _portrait = new VisualElement();
            _portrait.style.width = 90f;
            _portrait.style.height = 90f;
            _portrait.style.backgroundColor = new Color(0.4f, 0.6f, 0.9f);
            _portrait.style.borderTopLeftRadius = 8f;
            _portrait.style.borderTopRightRadius = 8f;
            _portrait.style.borderBottomLeftRadius = 8f;
            _portrait.style.borderBottomRightRadius = 8f;
            _portrait.style.marginRight = 16f;
            box.Add(_portrait);

            _text = new Label("");
            _text.style.color = Color.white;
            _text.style.fontSize = 18f;
            _text.style.flexGrow = 1f;
            _text.style.whiteSpace = WhiteSpace.Normal;
            box.Add(_text);

            var hint = new Label("Click to advance dialogue");
            hint.style.position = Position.Absolute;
            hint.style.left = 24f;
            hint.style.top = 24f;
            hint.style.color = new Color(0.7f, 0.7f, 0.75f);
            root.Add(hint);

            root.RegisterCallback<PointerDownEvent>(_ => Advance());
            ShowLine();
        }

        void Advance()
        {
            _index = (_index + 1) % Lines.Length;
            ShowLine();
        }

        void ShowLine()
        {
            _portrait.TweenPop(0.3f);
            _text.TweenTypewriter(Lines[_index], 1.4f);
        }
    }
}
