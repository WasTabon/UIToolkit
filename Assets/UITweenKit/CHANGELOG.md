# Changelog

## [1.0.0] - Initial release

- Runtime tween library for UI Toolkit: chainable DOTween-style API, generic UITween.To over any getter/setter, full VisualElement property coverage, sequences, 31 easing curves plus AnimationCurve support, juice helpers (shake, punch, pop, slide, pulse, flash, typewriter), path movement, animated USS class transitions, global control, tween pooling
- Animation clips: UITweenClip asset with typed tracks (float, color, vector), markers, and a UITweenPlayer component with inspector events (onStarted, onCompleted, onMarker)
- Visual Clip Editor: timeline with tracks, draggable keys, per-key easing, markers, frame snapping, templates, undo support throughout
- Stage: a live view of your UXML right in the editor window with an element tree, selection, Move/Scale/Rotate tools, record mode that writes keys as you drag elements or scrub property fields, and playback without entering Play mode
- Live Preview: drive a scene UIDocument from the timeline with automatic style restore
- Samples: MenuDemo, HudDemo, NotificationsDemo, DialogueDemo, ShowcaseDemo, PreviewStage
