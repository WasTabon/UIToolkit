using UnityEngine;
using UnityEngine.UIElements;
using UITweenKit;

namespace UITweenKitSamples
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class HudDemo : MonoBehaviour
    {
        VisualElement _healthFill;
        VisualElement _coin;
        Label _score;
        int _points;
        float _health = 1f;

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
            root.style.paddingLeft = 24f;
            root.style.paddingTop = 24f;

            var barTrack = new VisualElement();
            barTrack.style.width = 260f;
            barTrack.style.height = 26f;
            barTrack.style.backgroundColor = new Color(0.2f, 0.2f, 0.25f);
            barTrack.style.borderTopLeftRadius = 6f;
            barTrack.style.borderTopRightRadius = 6f;
            barTrack.style.borderBottomLeftRadius = 6f;
            barTrack.style.borderBottomRightRadius = 6f;
            root.Add(barTrack);

            _healthFill = new VisualElement();
            _healthFill.style.width = 260f;
            _healthFill.style.height = 26f;
            _healthFill.style.backgroundColor = new Color(0.85f, 0.28f, 0.28f);
            _healthFill.style.borderTopLeftRadius = 6f;
            _healthFill.style.borderTopRightRadius = 6f;
            _healthFill.style.borderBottomLeftRadius = 6f;
            _healthFill.style.borderBottomRightRadius = 6f;
            barTrack.Add(_healthFill);

            _coin = new VisualElement();
            _coin.style.marginTop = 24f;
            _coin.style.width = 54f;
            _coin.style.height = 54f;
            _coin.style.backgroundColor = new Color(1f, 0.82f, 0.25f);
            _coin.style.borderTopLeftRadius = 27f;
            _coin.style.borderTopRightRadius = 27f;
            _coin.style.borderBottomLeftRadius = 27f;
            _coin.style.borderBottomRightRadius = 27f;
            root.Add(_coin);
            _coin.TweenPulse(1.12f, 0.7f);

            _score = new Label("Score: 0");
            _score.style.marginTop = 16f;
            _score.style.color = Color.white;
            _score.style.fontSize = 20f;
            root.Add(_score);

            var hint = new Label("Click anywhere: take damage + score");
            hint.style.marginTop = 16f;
            hint.style.color = new Color(0.7f, 0.7f, 0.75f);
            root.Add(hint);

            root.RegisterCallback<PointerDownEvent>(_ => OnClick());
        }

        void OnClick()
        {
            _healthFill.TweenShakePosition(12f, 0.35f);
            _healthFill.TweenFlash(Color.white, 0.2f);
            _health = Mathf.Max(0.15f, _health - 0.12f);
            _healthFill.TweenWidth(260f * _health, 0.25f).SetEase(Ease.OutCubic);

            _points += 10;
            _score.text = "Score: " + _points;
            _score.TweenPunchScale(0.25f, 0.3f);
            _coin.TweenPunchRotation(18f, 0.3f);
        }
    }
}
