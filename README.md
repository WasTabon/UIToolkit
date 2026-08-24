# UI Tween Kit

Animate any Unity UI Toolkit element in one line:

    myElement.TweenFade(1f, 0.3f);

Add `using UITweenKit;` to your script — that's the entire setup. No managers, no prefabs, nothing to configure.

---

## Install

Import from the Asset Store, or drop the UITweenKit folder into your Assets. Done.

Requires Unity 2022.3+ (Unity 6 ready), any render pipeline.

---

## Quick start

**Fade a panel in when the scene starts:**

    using UnityEngine;
    using UnityEngine.UIElements;
    using UITweenKit;

    public class Menu : MonoBehaviour
    {
        void Start()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            root.Q("Panel").TweenFadeIn(0.3f);
        }
    }

**Make a button react to the mouse:**

    button.RegisterCallback<PointerEnterEvent>(_ => button.TweenScale(1.06f, 0.12f));
    button.RegisterCallback<PointerLeaveEvent>(_ => button.TweenScale(1f, 0.12f));

**Tune any tween by chaining — easing, delay, loops, callbacks, in any order:**

    panel.TweenMoveY(0f, 0.4f)
         .From(40f)
         .SetEase(Ease.OutCubic)
         .SetDelay(0.1f)
         .OnComplete(() => Debug.Log("done"));

**Play several animations as one entrance:**

    UITween.Sequence()
        .Append(panel.TweenFadeIn(0.35f))
        .Join(panel.TweenMoveY(0f, 0.35f).From(40f))
        .Append(playButton.TweenPop(0.3f));

**Or build animations visually, without code.** Open Window → UI Tween Kit → Clip Editor (or just double-click a UI Tween Clip asset):

1. Press **New** to create a clip, or pick a ready-made start from the **Templates** menu (Fade In, Pop In, Pulse...).
2. Press **+** to add a track for any property, and type the name of the element it animates.
3. Double-click a lane to place a key, drag keys to retime them, pick easing per key.
4. Assign your UXML in the **Stage** field — the window shows your UI with an element tree; click any element to select it and add tracks for it directly. Turn on **● REC** and drag elements in the stage to record movement keys at the playhead, like in a video editor.
5. Drop a **UITweenPlayer** component next to your UIDocument, assign the clip, and it plays in the game — with inspector events you can wire like Buttons.

That's 90% of everyday use. Everything returns the tween, everything chains.

---

## What's in the box

**Tween any property** — opacity, position, scale, rotation, size, colors, margins, borders — with `Tween...` shortcuts on every VisualElement. Or animate literally anything through a getter/setter:

    UITween.To(() => health, v => { health = v; bar.style.width = v; }, 0f, 1f);

**Juice effects, one-liners** — `TweenShakePosition`, `TweenPunchScale`, `TweenPop`, `TweenSlideIn(SlideEdge.Top)`, `TweenPulse`, `TweenFlash`, `TweenTypewriter("Hello...")`, path movement.

**Visual keyframe editor** — build animations with the mouse, no code: Window → UI Tween Kit → Clip Editor (or double-click a clip asset). Create a clip, add tracks and keys on a timeline, drag them around, and watch the real scene move with Live Preview — all before ever pressing Play. Ready-made templates included (Fade In, Pop In, Pulse...).

**Play clips without code** — add a UITweenPlayer component, assign a clip, done. Inspector events (onStarted, onCompleted, onMarker) wire to your UI like Buttons do.

**Control everything** — `t.Pause()`, `t.Restart()`, `UITween.Kill(panel)`, `UITween.KillAll()`, unscaled time for paused-game menus, infinite yoyo loops.

---

## Performance

Tween objects are pooled and reused, so firing lots of animations stays light on the garbage collector — important on mobile. Tweens clean themselves up when they finish or when their element leaves the panel, and frame-time spikes are smoothed out so animations never jump after a scene load.

---

## Full documentation

Every API, the complete editor manual, clips, sequences, easing list, extending the library with your own tweens — see **DOCUMENTATION.md** in this folder.

## Samples

- MenuDemo — staggered menu entrance with hover feedback
- HudDemo — damage shake + flash, score punch, pulsing coin
- NotificationsDemo — toasts sliding in and auto-dismissing
- DialogueDemo — typewriter dialogue with portrait pop
- PreviewStage — a minimal UXML stage for the clip editor's Live Preview
- ShowcaseDemo — a polished landing scene combining sequences, juice, a clip-driven popup and notifications

## Support

For issues or questions, contact: verycoolgamestudio@gmail.com
