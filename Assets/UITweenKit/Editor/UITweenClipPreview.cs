using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace UITweenKit.Editor
{
    sealed class StyleSnapshot
    {
        readonly VisualElement _element;
        StyleFloat _opacity;
        StyleLength _left;
        StyleLength _top;
        StyleLength _width;
        StyleLength _height;
        StyleLength _marginLeft;
        StyleLength _marginRight;
        StyleLength _marginTop;
        StyleLength _marginBottom;
        StyleLength _paddingLeft;
        StyleLength _paddingRight;
        StyleLength _paddingTop;
        StyleLength _paddingBottom;
        StyleFloat _borderLeftWidth;
        StyleFloat _borderRightWidth;
        StyleFloat _borderTopWidth;
        StyleFloat _borderBottomWidth;
        StyleLength _borderTopLeftRadius;
        StyleLength _borderTopRightRadius;
        StyleLength _borderBottomLeftRadius;
        StyleLength _borderBottomRightRadius;
        StyleColor _backgroundColor;
        StyleColor _color;
        StyleColor _borderLeftColor;
        StyleColor _borderRightColor;
        StyleColor _borderTopColor;
        StyleColor _borderBottomColor;
        StyleTranslate _translate;
        StyleScale _scale;
        StyleRotate _rotate;

        public VisualElement Element
        {
            get { return _element; }
        }

        public StyleSnapshot(VisualElement element)
        {
            _element = element;
            _opacity = element.style.opacity;
            _left = element.style.left;
            _top = element.style.top;
            _width = element.style.width;
            _height = element.style.height;
            _marginLeft = element.style.marginLeft;
            _marginRight = element.style.marginRight;
            _marginTop = element.style.marginTop;
            _marginBottom = element.style.marginBottom;
            _paddingLeft = element.style.paddingLeft;
            _paddingRight = element.style.paddingRight;
            _paddingTop = element.style.paddingTop;
            _paddingBottom = element.style.paddingBottom;
            _borderLeftWidth = element.style.borderLeftWidth;
            _borderRightWidth = element.style.borderRightWidth;
            _borderTopWidth = element.style.borderTopWidth;
            _borderBottomWidth = element.style.borderBottomWidth;
            _borderTopLeftRadius = element.style.borderTopLeftRadius;
            _borderTopRightRadius = element.style.borderTopRightRadius;
            _borderBottomLeftRadius = element.style.borderBottomLeftRadius;
            _borderBottomRightRadius = element.style.borderBottomRightRadius;
            _backgroundColor = element.style.backgroundColor;
            _color = element.style.color;
            _borderLeftColor = element.style.borderLeftColor;
            _borderRightColor = element.style.borderRightColor;
            _borderTopColor = element.style.borderTopColor;
            _borderBottomColor = element.style.borderBottomColor;
            _translate = element.style.translate;
            _scale = element.style.scale;
            _rotate = element.style.rotate;
        }

        public void Restore()
        {
            if (_element == null || _element.panel == null)
            {
                return;
            }
            _element.style.opacity = _opacity;
            _element.style.left = _left;
            _element.style.top = _top;
            _element.style.width = _width;
            _element.style.height = _height;
            _element.style.marginLeft = _marginLeft;
            _element.style.marginRight = _marginRight;
            _element.style.marginTop = _marginTop;
            _element.style.marginBottom = _marginBottom;
            _element.style.paddingLeft = _paddingLeft;
            _element.style.paddingRight = _paddingRight;
            _element.style.paddingTop = _paddingTop;
            _element.style.paddingBottom = _paddingBottom;
            _element.style.borderLeftWidth = _borderLeftWidth;
            _element.style.borderRightWidth = _borderRightWidth;
            _element.style.borderTopWidth = _borderTopWidth;
            _element.style.borderBottomWidth = _borderBottomWidth;
            _element.style.borderTopLeftRadius = _borderTopLeftRadius;
            _element.style.borderTopRightRadius = _borderTopRightRadius;
            _element.style.borderBottomLeftRadius = _borderBottomLeftRadius;
            _element.style.borderBottomRightRadius = _borderBottomRightRadius;
            _element.style.backgroundColor = _backgroundColor;
            _element.style.color = _color;
            _element.style.borderLeftColor = _borderLeftColor;
            _element.style.borderRightColor = _borderRightColor;
            _element.style.borderTopColor = _borderTopColor;
            _element.style.borderBottomColor = _borderBottomColor;
            _element.style.translate = _translate;
            _element.style.scale = _scale;
            _element.style.rotate = _rotate;
        }
    }

    public sealed class UITweenClipPreview
    {
        UITweenClip _clip;
        VisualElement _root;
        UITweenClipBinding _binding;
        readonly List<StyleSnapshot> _snapshots = new List<StyleSnapshot>();
        readonly HashSet<VisualElement> _snapshotted = new HashSet<VisualElement>();
        bool _active;

        public bool Active
        {
            get { return _active; }
        }

        public int BoundTrackCount
        {
            get { return _binding != null ? _binding.BoundTrackCount : 0; }
        }

        public int TotalTrackCount
        {
            get { return _clip != null ? _clip.TotalTrackCount : 0; }
        }

        public void Begin(UITweenClip clip, VisualElement root)
        {
            End();
            if (clip == null || root == null)
            {
                return;
            }
            _clip = clip;
            _root = root;
            _active = true;
            Rebind();
        }

        public void Rebind()
        {
            if (!_active)
            {
                return;
            }
            CaptureTargets();
            _binding = _clip.CreateBinding(_root);
        }

        public void Sample(float time)
        {
            if (!_active || _binding == null)
            {
                return;
            }
            _binding.Sample(time);
        }

        public void End()
        {
            for (int i = 0; i < _snapshots.Count; i++)
            {
                _snapshots[i].Restore();
            }
            _snapshots.Clear();
            _snapshotted.Clear();
            _binding = null;
            _clip = null;
            _root = null;
            _active = false;
        }

        void CaptureTargets()
        {
            for (int i = 0; i < _clip.floatTracks.Count; i++)
            {
                FloatTrack track = _clip.floatTracks[i];
                CaptureTarget(UITweenClipBinding.ResolveTarget(_root, track.bindMode, track.targetName, track.targetSelector));
            }
            for (int i = 0; i < _clip.colorTracks.Count; i++)
            {
                ColorTrack track = _clip.colorTracks[i];
                CaptureTarget(UITweenClipBinding.ResolveTarget(_root, track.bindMode, track.targetName, track.targetSelector));
            }
            for (int i = 0; i < _clip.vectorTracks.Count; i++)
            {
                VectorTrack track = _clip.vectorTracks[i];
                CaptureTarget(UITweenClipBinding.ResolveTarget(_root, track.bindMode, track.targetName, track.targetSelector));
            }
        }

        void CaptureTarget(VisualElement target)
        {
            if (target == null || _snapshotted.Contains(target))
            {
                return;
            }
            _snapshotted.Add(target);
            _snapshots.Add(new StyleSnapshot(target));
        }
    }
}
