# UI Tween Kit — Full Documentation

This is the complete reference. For a quick tour, see README.md.

Contents: the generic core (UITween.To) · shortcuts on VisualElement · configuring a tween · playback control · sequences · juice helpers · path movement · animated USS classes · animation clips · UITweenPlayer · visual clip editor · global control · easing · extending the library · performance and pooling · build safety · samples

---

## The generic core: UITween.To

Everything is built on one primitive — animate a value through a getter and setter. Typed overloads know how to interpolate their type:

    UITween.To(() => health, v => { health = v; bar.style.width = v; }, 0f, 1f)
           .SetEase(Ease.OutCubic);

Overloads: float, Vector2, Vector3, Color, int. Each returns a typed Tween<T>.

The start value (from) is captured when the tween starts, not when it is created — which matters for sequences and delays (the element may change before the tween begins).

---

## Shortcuts on VisualElement

Transform:

    ve.TweenMove(Vector2 to, float dur);
    ve.TweenMoveX(float to, float dur);
    ve.TweenMoveY(float to, float dur);
    ve.TweenScale(float uniform, float dur);
    ve.TweenScale(Vector2 to, float dur);
    ve.TweenRotate(float degrees, float dur);

Opacity and color:

    ve.TweenFade(float to, float dur);
    ve.TweenFadeIn(float dur);
    ve.TweenFadeOut(float dur);
    ve.TweenColor(Color to, float dur);
    ve.TweenTextColor(Color to, float dur);

Layout position:

    ve.TweenLeft(float to, float dur);
    ve.TweenTop(float to, float dur);
    ve.TweenRight(float to, float dur);
    ve.TweenBottom(float to, float dur);
    ve.TweenPosition(Vector2 to, float dur);

Size:

    ve.TweenWidth(float to, float dur);
    ve.TweenHeight(float to, float dur);
    ve.TweenSize(Vector2 to, float dur);

Box and border — animate all sides/corners to one value, or target specific ones with Edges / Corners:

    ve.TweenMargin(float to, float dur);
    ve.TweenMargin(float to, float dur, Edges.Bottom);
    ve.TweenPadding(float to, float dur);
    ve.TweenBorderWidth(float to, float dur);
    ve.TweenBorderRadius(float to, float dur);
    ve.TweenBorderRadius(float to, float dur, Corners.Top);
    ve.TweenBorderColor(Color to, float dur);

Edges: Left, Right, Top, Bottom, Horizontal, Vertical, All.
Corners: TopLeft, TopRight, BottomLeft, BottomRight, Top, Bottom, Left, Right, All.

Note: shortcuts animate in pixels. Values are read from resolvedStyle (resolved pixels).

---

## Configuring a tween (chainable, any order)

    button.TweenScale(1.2f, 0.2f)
        .SetEase(Ease.OutBack)          // or SetEase(AnimationCurve)
        .SetDelay(0.1f)
        .SetLoops(-1, LoopType.Yoyo)    // -1 = infinite
        .SetUnscaledTime(true)          // play while Time.timeScale = 0
        .SetRelative()                  // 'to' is a delta from the start
        .From(1f)                       // explicit start value (type-safe)
        .SetId("ui")                    // for group control
        .SetTarget(button)              // target for kill-by-target (shortcuts set this automatically)
        .SetAutoKill(false)             // keep the tween alive after finishing
        .OnStart(() => { })
        .OnUpdate(() => { })
        .OnComplete(() => { })
        .OnKill(() => { });

From(value) is type-safe: on a Tween<float> it takes a float, on a Tween<Vector2> a Vector2, etc. Passing the wrong type is a compile error, not a runtime crash.

By default a tween auto-kills when it finishes, and is killed when its target element leaves the panel.

---

## Playback control

    Tween t = panel.TweenFade(0f, 0.3f);
    t.Pause();
    t.Resume();
    t.Restart();
    t.Complete();     // jump to the end + fire OnComplete
    t.Goto(0.15f);    // jump to a specific time
    t.Flip();         // reverse direction
    t.Kill();         // stop; Kill(true) finishes at the end first

---

## Sequences

    UITween.Sequence()
        .Append(panel.TweenFadeIn(0.3f))                    // after the previous
        .Join(panel.TweenMoveY(0f, 0.3f).From(40f))         // alongside the previous
        .AppendInterval(0.1f)                               // a pause
        .Append(playBtn.TweenScale(1f, 0.2f).From(0f).SetEase(Ease.OutBack))
        .Insert(0f, bg.TweenFade(1f, 0.5f))                 // at an absolute time
        .Prepend(logo.TweenFadeIn(0.2f))                    // at the start (shifts the rest)
        .AppendCallback(() => Debug.Log("menu shown"))
        .SetLoops(1)
        .OnComplete(() => ready = true)
        .Play();

Remember to call .Play(). Each method returns the sequence, so it chains like a sentence.

---

## Juice helpers

    card.TweenShakePosition(strength: 12f, duration: 0.4f);   // + frequency, fadeOut
    icon.TweenShakeScale(0.2f, 0.3f);
    icon.TweenShakeRotation(15f, 0.3f);

    button.TweenPunchScale(0.3f, 0.3f);
    button.TweenPunchPosition(new Vector2(0, 8f), 0.3f);
    button.TweenPunchRotation(10f, 0.3f);

    reward.TweenPop(0.3f);                                    // scale 0 -> 1, OutBack
    panel.TweenFadeIn(0.3f);
    panel.TweenFadeOut(0.3f);
    toast.TweenSlideIn(SlideEdge.Top, 0.3f);                 // slide in from an edge
    toast.TweenSlideOut(SlideEdge.Right, 0.3f);
    heart.TweenPulse(scale: 1.1f, duration: 0.5f);           // breathing loop
    label.TweenFlash(Color.red, 0.2f);
    dialogue.TweenTypewriter("Hello, traveler.", 1.5f);      // Label / TextElement only

Shake and punch restore the element to its original transform when they finish or are killed.

TweenTypewriter works on Label/TextElement; on a non-text element it returns null, so call it on text elements.

---

## Path movement

    ufo.TweenPath(new[]{ p0, p1, p2, p3 }, 2f, smooth: false);  // straight segments
    ufo.TweenPath(new[]{ p0, p1, p2, p3 }, 2f, smooth: true);   // Catmull-Rom spline through the points

---

## Animated USS classes

Apply or remove a USS class with an opacity cross-fade:

    element.AddClassAnimated("active", 0.3f);
    element.RemoveClassAnimated("active", 0.3f);

This cross-fades opacity as the class flips. It is not a full property morph — size/color/position do not interpolate to the class's values.

---

## Animation clips

UITweenClip is a serializable ScriptableObject: create one from the menu (Assets → Create → UI Tween Kit → Tween Clip) or build it in code, then play it on a UI hierarchy:

    Tween<float> playback = clip.Play(rootVisualElement);

A clip holds typed tracks — FloatTrack, ColorTrack, VectorTrack — each with keyframes (time, value, easing to the next key) and a target bound by element name or USS selector (BindMode.ByName / BindMode.BySelector). Each track also has a muted flag to exclude it without deleting it. The clip itself has an explicit duration in seconds (if left at 0, the last key time is used), a frameRate used as the editor's snapping grid, and a markers list — named points in time that UITweenPlayer fires as events during playback.

Playback samples the clip: on every frame each track evaluates its keyframes at the current clip time and writes the result to its element. Before a track's first key the first value is held, after the last key the last value is held — so a track whose first key sits at 0.5s pins its element to that starting value from time 0. Key order in the asset does not matter; keys are sorted when the clip is bound.

Play returns a regular Tween<float> that drives the clip, so everything tweens can do, clips can do:

    clip.Play(root).SetLoops(-1);                    // loop forever
    clip.Play(root).SetLoops(2, LoopType.Yoyo);      // play forward then backward
    clip.Play(root).OnComplete(ShowNextScreen);

    var playback = clip.Play(root).SetAutoKill(false);
    playback.Pause();
    playback.Goto(0.75f);                            // scrub: seconds map 1:1 to clip time

For scrubbing or repeated sampling, bind once and reuse the binding — Bind resolves every target a single time and bakes sorted key arrays:

    UITweenClipBinding binding = clip.Bind(root);
    binding.Sample(time);                            // apply the clip at any time, no tween involved

Sample never touches the tween runner, so it is safe anywhere, including editor tooling. binding.Duration, binding.TotalTrackCount and binding.BoundTrackCount tell you how much of the clip actually resolved against the given root. clip.Sample(root, time) is a one-shot convenience that binds and samples in one call; prefer a stored binding when calling every frame. Tracks that are muted, have no keys, or whose target is not found under the root are skipped silently.

Detaching the root you passed to Play kills the playback (same rule as every tween). One quirk inherited from the code API: single-axis ScaleX/ScaleY (and TranslateX/TranslateY) tracks read the other axis from resolvedStyle, which lags a frame — when animating both axes, prefer one vector Scale/Translate track.

(The visual clip editor creates and edits this same clip format.)

---

## Playing clips in a scene without code (UITweenPlayer)

UITweenPlayer is a runtime component (Add Component → UI Tween Kit → UI Tween Player) that plays a UITweenClip on a UIDocument with zero scripting. Put it on the GameObject holding the UIDocument (or point the Document field at one), assign a clip, and it plays on enable.

Inspector fields: Clip, Document (auto-found on the same GameObject if empty), Root Name (optional — play on a named element inside the document instead of the whole root, so several players on one document can drive different panels), Play On Enable, Delay (seconds; the clip's first frame is pinned immediately, so a delayed entrance never flashes its pre-animation state), Loops (-1 = infinite) with Loop Type (Restart / Yoyo), Use Unscaled Time (on by default, so UI keeps animating while the game is paused).

Events are UnityEvents, wireable in the Inspector or from code via AddListener: onStarted (playback begins, after the delay), onCompleted (all loops finished; not called on Stop or detach), and onMarker(string) with the marker's name. Markers fire whenever the playhead crosses their time: each Restart pass re-fires them, and Yoyo fires them in reverse on backward passes. A marker placed exactly at the clip's duration acts as a per-loop beat. Markers outside [0, duration] never fire. Goto never fires markers — it is a seek, not playback.

    player.Play();                 // also: Play(otherClip)
    player.Pause();  player.Resume();
    player.Stop();                 // freeze where it is, no onCompleted
    player.Complete();             // jump to the end of the current pass, fire remaining markers + onCompleted
    player.Goto(0.5f);             // sample the clip at a time, silently
    player.IsPlaying;  player.IsPaused;  player.CurrentTime;  player.Duration;

All public methods are plain void calls, so they can be wired to Buttons or other UnityEvents directly. The player runs its own clamped clock over a clip binding — it is not a tween, so UITween.KillAll / PauseAll do not affect it; use the player's own Stop / Pause. Playback stops silently if the element it plays on leaves the panel. Multiple players on one GameObject are allowed. Frame spikes are clamped the same way as tweens (max 0.05s per frame).

---

## Visual clip editor

### The stage

The second toolbar's Stage field takes a UXML asset (assigning a scene UIDocument fills it automatically from that document). The window then shows the UI itself: the left panel lists every element as a tree, and the stage on the right renders a live instance. Click an element in the tree or directly in the stage to select it — a red outline marks it — and press "+ Track" to add a track animating it, with the element's name filled in for you. Elements without a name (grey dots in the tree) need a name in the UXML before they can be animated. The stage instance is the editor's own copy: nothing in your scene or asset is touched by previewing. Ctrl + wheel zooms the stage, wheel scrolls, middle-drag pans.

The playhead drives the stage: scrub the timeline and the elements move; the ▶ button plays the clip in a loop right there.

### Recording

Turn on ● REC and drag any named element in the stage: when you release it, a translate key is written at the playhead — the Translate track is created automatically the first time. Move the playhead, drag again, and the motion builds up key by key, exactly like animating in a video editor. Recording over an existing key (within half a frame) updates it instead of duplicating.

A small tool bar in the stage's corner switches what dragging does — Move (W) translates the element, Scale (E) scales it (x follows horizontal, y vertical, Shift keeps it uniform), Rotate (R) rotates with horizontal movement — and on release the matching key (translate, scale or rotation) is recorded.

With REC on and an element selected, a properties panel appears under the element tree: move x/y, scale x/y, rotate, opacity, background color and text color, always showing the element's current values at the playhead. Change any of them and a key for that property is recorded at the playhead, with its track created on first use — so a full multi-property animation (move + scale + fade + tint) is authored entirely by scrubbing and typing, no code and no manual track setup. Every numeric field's label also drags: press it and slide left-right to scrub the value, exactly like Unity's Transform fields — the whole slide lands as a single undo step.


Open it any of three ways: Window → UI Tween Kit → Clip Editor, double-click a UI Tween Clip asset, or press "Open in Clip Editor" at the top of the clip's Inspector. Selecting a clip asset in the Project window also loads it into an open editor.

Every track appears as a row (color-tagged by type: float / color / vector) with its keys shown as diamonds at their times, markers appear as flags with names on the time ruler, and the blue line marks the clip duration (the area past it is dimmed).

The whole clip is built without leaving the window: the New button creates a clip asset, the + button on the track panel adds a track of any type and property, and the Templates menu drops in ready-made animations (Fade In/Out, Slide In, Pop In, Pulse) targeted at the clip's current element. Click a track's cell to select it and edit its binding (by name or selector) and target in the status bar inspector; right-click a cell to duplicate or delete the track. New tracks inherit the target of the first named track, so a multi-track animation on one element needs the name typed exactly once.

Editing keys: drag a key to move it in time (snapped to the FPS frame grid; hold Shift for free movement), double-click a lane to insert a key at that time with the value interpolated from the curve, right-click a lane or key for a context menu, press Delete to remove the selected key. Selecting a key opens a mini inspector in the status bar: exact time, value (number, color picker, or x/y), and the easing towards the next key.

Markers: double-click the ruler to add one, drag its flag to move (same snapping), select it to rename or retime in the status bar, right-click or Delete to remove. New tracks are still added in the Inspector; everything about keys and markers is edited right in the window.

Navigation: Ctrl + mouse wheel zooms around the cursor, plain wheel or middle-button drag pans, clicking or dragging on the ruler moves the playhead snapped to frames (Shift for free scrubbing; its time shows in the toolbar). The toolbar edits Duration and FPS (the snapping grid resolution — it never affects playback), and Fit sets the duration to the last key time. Each row has a mute toggle. Every edit supports Undo.

Live preview: turn on the "Live Preview" toggle in the editor's second toolbar to drive a scene UIDocument straight from the timeline — scrubbing the playhead moves the real elements, dragging a key updates the scene as you drag, and the play button runs the clip in the editor without entering Play mode. If no document is assigned the editor picks it up from a UITweenPlayer using this clip (or the first UIDocument in the scene); the Root field scopes the preview the same way as the player's Root Name. Preview writes temporary inline styles only and restores everything it touched the moment you toggle it off, close the window, or enter Play mode.

For custom playback code, two runtime entry points back the player and the preview: clip.CreateBinding(rootElement) returns a UITweenClipBinding you can Sample(time) yourself, and UITweenClipBinding.ResolveTarget(root, bindMode, name, selector) resolves a track target the same way the player does.

---

## Global control

    UITween.Kill("ui");        // by id
    UITween.Kill(panel);       // all tweens targeting this element
    UITween.KillAll();
    UITween.PauseAll();
    UITween.ResumeAll();
    UITween.CompleteAll();

---

## Easing

Full Penner set: Linear, and In/Out/InOut for Quad, Cubic, Quart, Quint, Sine, Expo, Circ, Back, Elastic, Bounce. SetEase also accepts an AnimationCurve.

---

## Extending the library

Because everything builds on UITween.To, you add your own shortcut with a single extension method — no internals needed:

    public static class MyTweens
    {
        public static Tween<float> TweenLetterSpacing(this VisualElement ve, float to, float dur)
        {
            return UITween.To(
                () => ve.resolvedStyle.letterSpacing.value,
                v => ve.style.letterSpacing = v,
                to, dur
            ).SetTarget(ve);
        }
    }

Called like a native one: label.TweenLetterSpacing(4f, 0.3f).SetEase(Ease.OutQuad);

---

## Performance and pooling

Tween objects are pooled and reused to keep GC pressure low, which matters on mobile when you fire many tweens. Pooling is on by default; disable it with `UITween.PoolingEnabled = false`.

One rule that comes with pooling (the same rule DOTween has): **do not call methods on a tween after you kill it.** Once killed, a tween may be recycled into a new animation, so a stale reference could end up controlling the wrong tween. If you need to act on a tween later, keep it alive (`SetAutoKill(false)`) or grab a fresh handle — don't reuse a reference to a tween you already killed.

```csharp
var t = panel.TweenFade(0f, 0.3f);
t.Kill();
// t.Pause();  // don't do this — t may already be reused
```

## Reliability details

- Delta time is clamped (min(dt, 0.05)) so tweens don't jump on the first frame after a scene load or during hitches.
- Tweens auto-kill when they complete (unless SetAutoKill(false)) and when their target element leaves the panel.

---

## Samples

- MenuDemo — staggered menu entrance with hover feedback
- HudDemo — damage shake + flash, score punch, pulsing coin
- NotificationsDemo — toasts sliding in and auto-dismissing
- DialogueDemo — typewriter dialogue with portrait pop
