using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UITweenKit;

namespace UITweenKitSamples
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class MenuDemo : MonoBehaviour
    {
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

            VisualElement panel = root.Q<VisualElement>("Panel");
            List<Button> buttons = root.Query<Button>(className: "menu-button").ToList();

            Sequence seq = UITween.Sequence();

            if (panel != null)
            {
                seq.Append(panel.TweenFadeIn(0.35f))
                   .Join(panel.TweenMoveY(0f, 0.35f).From(40f).SetEase(Ease.OutCubic));
            }

            for (int i = 0; i < buttons.Count; i++)
            {
                Button b = buttons[i];
                seq.Append(b.TweenFadeIn(0.18f))
                   .Join(b.TweenMoveX(0f, 0.18f).From(-24f).SetEase(Ease.OutCubic));
                b.RegisterCallback<PointerEnterEvent>(_ => b.TweenScale(1.06f, 0.12f).SetEase(Ease.OutQuad));
                b.RegisterCallback<PointerLeaveEvent>(_ => b.TweenScale(1f, 0.12f).SetEase(Ease.OutQuad));
            }

            seq.AppendCallback(() => Debug.Log("[MenuDemo] menu ready"));
            seq.Play();
        }
    }
}
