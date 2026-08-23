using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace UITweenKit.Editor
{
    public sealed class UITweenClipTimelineView : VisualElement
    {
        enum TrackKind
        {
            Float,
            Color,
            Vector
        }

        sealed class KeyHandle : VisualElement
        {
            public TrackKind kind;
            public object track;
            public int keyIndex;
            public VisualElement lane;
        }

        UITweenClip _clip;
        float _pixelsPerSecond = 200f;
        float _timeOffset;
        float _playheadTime;
        int _panPointerId = -1;
        float _panLastX;
        int _scrubPointerId = -1;
        KeyHandle _selectedKey;
        int _selectedMarkerIndex = -1;
        object _selectedTrackObj;
        TrackKind _selectedTrackKind;
        VisualElement _selectedTrackCell;
        object _trackRestorePending;
        KeyHandle _draggedKey;
        float _dragGrabOffset;
        bool _draggingMarker;
        readonly List<KeyHandle> _keyHandles = new List<KeyHandle>();

        VisualElement _ruler;
        Label _cornerLabel;
        VisualElement _rowsHost;
        ScrollView _bodyScroll;
        VisualElement _bodyOverlay;
        VisualElement _playheadLine;
        VisualElement _durationLine;
        VisualElement _durationDim;
        VisualElement _statusBar;
        Label _statusLabel;
        VisualElement _inspectorHost;
        FloatField _inspectorTimeField;
        Label _emptyHint;

        public event Action<float> PlayheadChanged;
        public event Action ClipMutated;

        public float PlayheadTime
        {
            get { return _playheadTime; }
        }

        public void SetPlayheadTime(float time)
        {
            _playheadTime = Mathf.Max(0f, time);
            if (PlayheadChanged != null)
            {
                PlayheadChanged(_playheadTime);
            }
            RefreshView();
        }

        void MarkClipDirty()
        {
            EditorUtility.SetDirty(_clip);
            if (ClipMutated != null)
            {
                ClipMutated();
            }
        }

        public UITweenClipTimelineView()
        {
            style.flexGrow = 1f;
            style.backgroundColor = Theme.Background;
            focusable = true;
            BuildChrome();
            RegisterCallback<WheelEvent>(OnWheel);
            RegisterCallback<PointerDownEvent>(OnPanDown);
            RegisterCallback<PointerMoveEvent>(OnPanMove);
            RegisterCallback<PointerUpEvent>(OnPanUp);
            RegisterCallback<KeyDownEvent>(OnKeyDown);
        }

        void BuildChrome()
        {
            VisualElement header = new VisualElement();
            header.style.flexDirection = FlexDirection.Row;
            header.style.height = Theme.RulerHeight;
            header.style.flexShrink = 0f;
            Add(header);

            VisualElement corner = new VisualElement();
            corner.style.width = Theme.TrackPanelWidth;
            corner.style.flexShrink = 0f;
            corner.style.backgroundColor = Theme.PanelBackground;
            corner.style.justifyContent = Justify.Center;
            corner.style.borderRightWidth = 1f;
            corner.style.borderRightColor = Theme.Line;
            corner.style.borderBottomWidth = 1f;
            corner.style.borderBottomColor = Theme.Line;
            corner.style.flexDirection = FlexDirection.Row;
            corner.style.alignItems = Align.Center;
            _cornerLabel = new Label("Tracks");
            _cornerLabel.style.color = Theme.TextDim;
            _cornerLabel.style.fontSize = 11f;
            _cornerLabel.style.marginLeft = 8f;
            _cornerLabel.style.flexGrow = 1f;
            corner.Add(_cornerLabel);
            Button addTrack = new Button(ShowAddTrackMenu);
            addTrack.text = "+";
            addTrack.tooltip = "Add a track";
            addTrack.style.width = 20f;
            addTrack.style.height = 18f;
            addTrack.style.marginRight = 4f;
            addTrack.style.fontSize = 12f;
            corner.Add(addTrack);
            header.Add(corner);

            _ruler = new VisualElement();
            _ruler.style.flexGrow = 1f;
            _ruler.style.backgroundColor = Theme.RulerBackground;
            _ruler.style.overflow = Overflow.Hidden;
            _ruler.style.borderBottomWidth = 1f;
            _ruler.style.borderBottomColor = Theme.Line;
            header.Add(_ruler);
            _ruler.RegisterCallback<PointerDownEvent>(OnRulerDown);
            _ruler.RegisterCallback<PointerMoveEvent>(OnRulerMove);
            _ruler.RegisterCallback<PointerUpEvent>(OnRulerUp);
            _ruler.RegisterCallback<GeometryChangedEvent>(OnRulerGeometry);

            VisualElement body = new VisualElement();
            body.style.flexGrow = 1f;
            Add(body);

            _bodyScroll = new ScrollView();
            _bodyScroll.style.position = Position.Absolute;
            _bodyScroll.style.left = 0f;
            _bodyScroll.style.top = 0f;
            _bodyScroll.style.right = 0f;
            _bodyScroll.style.bottom = 0f;
            body.Add(_bodyScroll);
            _bodyScroll.RegisterCallback<PointerDownEvent>(OnBodyDown);

            _rowsHost = new VisualElement();
            _bodyScroll.Add(_rowsHost);

            _bodyOverlay = new VisualElement();
            _bodyOverlay.style.position = Position.Absolute;
            _bodyOverlay.style.left = Theme.TrackPanelWidth;
            _bodyOverlay.style.top = 0f;
            _bodyOverlay.style.right = 0f;
            _bodyOverlay.style.bottom = 0f;
            _bodyOverlay.style.overflow = Overflow.Hidden;
            _bodyOverlay.pickingMode = PickingMode.Ignore;
            body.Add(_bodyOverlay);

            _durationDim = new VisualElement();
            _durationDim.style.position = Position.Absolute;
            _durationDim.style.top = 0f;
            _durationDim.style.bottom = 0f;
            _durationDim.style.right = 0f;
            _durationDim.style.backgroundColor = Theme.OutsideDim;
            _durationDim.pickingMode = PickingMode.Ignore;
            _bodyOverlay.Add(_durationDim);

            _durationLine = new VisualElement();
            _durationLine.style.position = Position.Absolute;
            _durationLine.style.top = 0f;
            _durationLine.style.bottom = 0f;
            _durationLine.style.width = 2f;
            _durationLine.style.backgroundColor = Theme.DurationLine;
            _durationLine.pickingMode = PickingMode.Ignore;
            _bodyOverlay.Add(_durationLine);

            _playheadLine = new VisualElement();
            _playheadLine.style.position = Position.Absolute;
            _playheadLine.style.top = 0f;
            _playheadLine.style.bottom = 0f;
            _playheadLine.style.width = 1f;
            _playheadLine.style.backgroundColor = Theme.Playhead;
            _playheadLine.pickingMode = PickingMode.Ignore;
            _bodyOverlay.Add(_playheadLine);

            _emptyHint = new Label("Select a UI Tween Clip asset to view its timeline");
            _emptyHint.style.position = Position.Absolute;
            _emptyHint.style.left = Theme.TrackPanelWidth + 24f;
            _emptyHint.style.top = 24f;
            _emptyHint.style.color = Theme.TextDim;
            _emptyHint.style.fontSize = 12f;
            _emptyHint.pickingMode = PickingMode.Ignore;
            body.Add(_emptyHint);

            _statusBar = new VisualElement();
            _statusBar.style.flexDirection = FlexDirection.Row;
            _statusBar.style.height = Theme.StatusHeight;
            _statusBar.style.flexShrink = 0f;
            _statusBar.style.backgroundColor = Theme.PanelBackground;
            _statusBar.style.alignItems = Align.Center;
            Add(_statusBar);

            _statusLabel = new Label("");
            _statusLabel.style.flexGrow = 1f;
            _statusLabel.style.color = Theme.TextDim;
            _statusLabel.style.fontSize = 11f;
            _statusLabel.style.marginLeft = 8f;
            _statusLabel.style.overflow = Overflow.Hidden;
            _statusLabel.style.whiteSpace = WhiteSpace.NoWrap;
            _statusBar.Add(_statusLabel);

            _inspectorHost = new VisualElement();
            _inspectorHost.style.flexDirection = FlexDirection.Row;
            _inspectorHost.style.flexShrink = 0f;
            _inspectorHost.style.alignItems = Align.Center;
            _inspectorHost.style.display = DisplayStyle.None;
            _inspectorHost.style.marginRight = 4f;
            _statusBar.Add(_inspectorHost);
        }

        public void SetClip(UITweenClip clip)
        {
            _clip = clip;
            _selectedKey = null;
            _selectedMarkerIndex = -1;
            _selectedTrackObj = null;
            _selectedTrackCell = null;
            _draggedKey = null;
            _draggingMarker = false;
            HideInspector();
            RebuildRows();
            RefreshView();
        }

        public void RefreshStructure()
        {
            RebuildRows();
            RefreshView();
        }

        public void RefreshView()
        {
            _timeOffset = Mathf.Max(0f, _timeOffset);
            _pixelsPerSecond = UITweenTimelineMath.ClampZoom(_pixelsPerSecond);
            RebuildRuler();
            RefreshKeyPositions();
            RefreshOverlay();
            if (_selectedKey == null && _selectedMarkerIndex < 0 && _selectedTrackObj == null)
            {
                _statusLabel.text = SummaryText();
            }
        }

        void RebuildRows()
        {
            object restoreTrack = _selectedKey != null ? _selectedKey.track : null;
            int restoreIndex = _selectedKey != null ? _selectedKey.keyIndex : -1;
            _selectedKey = null;
            _trackRestorePending = _selectedTrackObj;
            _selectedTrackObj = null;
            _selectedTrackCell = null;
            _rowsHost.Clear();
            _keyHandles.Clear();
            int total = _clip != null ? _clip.TotalTrackCount : 0;
            _cornerLabel.text = _clip != null ? "Tracks (" + total + ")" : "Tracks";
            if (_clip == null)
            {
                _emptyHint.text = "Select a UI Tween Clip asset to view its timeline";
                _emptyHint.style.display = DisplayStyle.Flex;
                return;
            }
            if (total == 0)
            {
                _emptyHint.text = "Clip has no tracks. Click + in the track panel to add one, or pick a template from the toolbar";
                _emptyHint.style.display = DisplayStyle.Flex;
            }
            else
            {
                _emptyHint.style.display = DisplayStyle.None;
            }
            int rowIndex = 0;
            for (int i = 0; i < _clip.floatTracks.Count; i++)
            {
                AddFloatRow(_clip.floatTracks[i], rowIndex);
                rowIndex++;
            }
            for (int i = 0; i < _clip.colorTracks.Count; i++)
            {
                AddColorRow(_clip.colorTracks[i], rowIndex);
                rowIndex++;
            }
            for (int i = 0; i < _clip.vectorTracks.Count; i++)
            {
                AddVectorRow(_clip.vectorTracks[i], rowIndex);
                rowIndex++;
            }
            if (restoreTrack != null)
            {
                for (int i = 0; i < _keyHandles.Count; i++)
                {
                    if (ReferenceEquals(_keyHandles[i].track, restoreTrack) && _keyHandles[i].keyIndex == restoreIndex)
                    {
                        SelectKey(_keyHandles[i]);
                        return;
                    }
                }
                HideInspector();
                _statusLabel.text = SummaryText();
            }
        }

        void AddFloatRow(FloatTrack track, int rowIndex)
        {
            string trackLabel = DescribeTarget(track.bindMode, track.targetName, track.targetSelector) + " \u00b7 " + track.property;
            Toggle mute;
            VisualElement cell;
            VisualElement lane = AddRowChrome(rowIndex, Theme.FloatTag, trackLabel, track.muted, out mute, out cell);
            HookTrackCell(cell, track, TrackKind.Float);
            mute.RegisterValueChangedCallback(evt =>
            {
                Undo.RecordObject(_clip, "Toggle Track Mute");
                track.muted = evt.newValue;
                MarkClipDirty();
                lane.style.opacity = evt.newValue ? 0.3f : 1f;
            });
            HookLane(lane, time => UITweenClipEditing.AddFloatKey(track, time, _clip.frameRate), track, TrackKind.Float);
            for (int i = 0; i < track.keys.Count; i++)
            {
                AddKeyHandle(lane, TrackKind.Float, track, i);
            }
        }

        void AddColorRow(ColorTrack track, int rowIndex)
        {
            string trackLabel = DescribeTarget(track.bindMode, track.targetName, track.targetSelector) + " \u00b7 " + track.property;
            Toggle mute;
            VisualElement cell;
            VisualElement lane = AddRowChrome(rowIndex, Theme.ColorTag, trackLabel, track.muted, out mute, out cell);
            HookTrackCell(cell, track, TrackKind.Color);
            mute.RegisterValueChangedCallback(evt =>
            {
                Undo.RecordObject(_clip, "Toggle Track Mute");
                track.muted = evt.newValue;
                MarkClipDirty();
                lane.style.opacity = evt.newValue ? 0.3f : 1f;
            });
            HookLane(lane, time => UITweenClipEditing.AddColorKey(track, time, _clip.frameRate), track, TrackKind.Color);
            for (int i = 0; i < track.keys.Count; i++)
            {
                AddKeyHandle(lane, TrackKind.Color, track, i);
            }
        }

        void AddVectorRow(VectorTrack track, int rowIndex)
        {
            string trackLabel = DescribeTarget(track.bindMode, track.targetName, track.targetSelector) + " \u00b7 " + track.property;
            Toggle mute;
            VisualElement cell;
            VisualElement lane = AddRowChrome(rowIndex, Theme.VectorTag, trackLabel, track.muted, out mute, out cell);
            HookTrackCell(cell, track, TrackKind.Vector);
            mute.RegisterValueChangedCallback(evt =>
            {
                Undo.RecordObject(_clip, "Toggle Track Mute");
                track.muted = evt.newValue;
                MarkClipDirty();
                lane.style.opacity = evt.newValue ? 0.3f : 1f;
            });
            HookLane(lane, time => UITweenClipEditing.AddVectorKey(track, time, _clip.frameRate), track, TrackKind.Vector);
            for (int i = 0; i < track.keys.Count; i++)
            {
                AddKeyHandle(lane, TrackKind.Vector, track, i);
            }
        }

        void HookTrackCell(VisualElement cell, object track, TrackKind kind)
        {
            cell.RegisterCallback<PointerDownEvent>(evt =>
            {
                if (evt.button == 0)
                {
                    SelectTrack(track, kind, cell);
                    evt.StopPropagation();
                }
                else if (evt.button == 1)
                {
                    SelectTrack(track, kind, cell);
                    GenericMenu menu = new GenericMenu();
                    menu.AddItem(new GUIContent("Duplicate Track"), false, DuplicateSelectedTrack);
                    menu.AddItem(new GUIContent("Delete Track"), false, DeleteSelection);
                    menu.ShowAsContext();
                    evt.StopPropagation();
                }
            });
            if (_trackRestorePending != null && ReferenceEquals(track, _trackRestorePending))
            {
                _trackRestorePending = null;
                SelectTrack(track, kind, cell);
            }
        }

        void SelectTrack(object track, TrackKind kind, VisualElement cell)
        {
            ClearSelectionVisual();
            _selectedKey = null;
            bool markerWasSelected = _selectedMarkerIndex >= 0;
            _selectedMarkerIndex = -1;
            ClearTrackSelectionVisual();
            _selectedTrackObj = track;
            _selectedTrackKind = kind;
            _selectedTrackCell = cell;
            cell.style.backgroundColor = Theme.TrackSelected;
            _statusLabel.text = DescribeTrack(track, kind);
            BuildTrackInspector();
            if (markerWasSelected)
            {
                RebuildRuler();
            }
            Focus();
        }

        void ClearTrackSelectionVisual()
        {
            if (_selectedTrackCell != null)
            {
                _selectedTrackCell.style.backgroundColor = new Color(0f, 0f, 0f, 0f);
            }
            _selectedTrackObj = null;
            _selectedTrackCell = null;
        }

        string DescribeTrack(object track, TrackKind kind)
        {
            switch (kind)
            {
                case TrackKind.Float:
                {
                    FloatTrack t = (FloatTrack)track;
                    return DescribeTarget(t.bindMode, t.targetName, t.targetSelector) + " \u00b7 " + t.property + " \u2014 " + t.keys.Count + " keys";
                }
                case TrackKind.Color:
                {
                    ColorTrack t = (ColorTrack)track;
                    return DescribeTarget(t.bindMode, t.targetName, t.targetSelector) + " \u00b7 " + t.property + " \u2014 " + t.keys.Count + " keys";
                }
                default:
                {
                    VectorTrack t = (VectorTrack)track;
                    return DescribeTarget(t.bindMode, t.targetName, t.targetSelector) + " \u00b7 " + t.property + " \u2014 " + t.keys.Count + " keys";
                }
            }
        }

        void BuildTrackInspector()
        {
            _inspectorHost.Clear();
            _inspectorHost.style.display = DisplayStyle.Flex;
            _inspectorTimeField = null;

            BindMode mode = GetTrackBindMode(_selectedTrackObj, _selectedTrackKind);

            _inspectorHost.Add(MakeInspectorLabel("bind"));
            EnumField bindField = new EnumField();
            bindField.Init(mode);
            bindField.style.width = 84f;
            bindField.style.height = 16f;
            bindField.style.marginLeft = 2f;
            bindField.RegisterValueChangedCallback(evt =>
            {
                if (_selectedTrackObj == null)
                {
                    return;
                }
                Undo.RecordObject(_clip, "Edit Track Binding");
                SetTrackBindMode(_selectedTrackObj, _selectedTrackKind, (BindMode)evt.newValue);
                MarkClipDirty();
                RebuildRows();
                RefreshView();
            });
            _inspectorHost.Add(bindField);

            _inspectorHost.Add(MakeInspectorLabel(mode == BindMode.ByName ? "name" : "selector"));
            TextField targetField = new TextField();
            targetField.SetValueWithoutNotify(GetTrackTargetText(_selectedTrackObj, _selectedTrackKind));
            targetField.style.width = 100f;
            targetField.style.height = 16f;
            targetField.style.marginLeft = 2f;
            targetField.tooltip = mode == BindMode.ByName ? "Element name inside the bound root" : "#name or .class selector";
            targetField.RegisterCallback<FocusInEvent>(evt =>
            {
                if (_selectedTrackObj != null)
                {
                    Undo.RecordObject(_clip, "Edit Track Target");
                }
            });
            targetField.RegisterValueChangedCallback(evt =>
            {
                if (_selectedTrackObj == null)
                {
                    return;
                }
                SetTrackTargetText(_selectedTrackObj, _selectedTrackKind, evt.newValue);
                MarkClipDirty();
            });
            targetField.RegisterCallback<FocusOutEvent>(evt =>
            {
                if (_selectedTrackObj == null)
                {
                    return;
                }
                RebuildRows();
                RefreshView();
            });
            _inspectorHost.Add(targetField);

            _inspectorHost.Add(MakeInspectorDeleteButton());
        }

        static BindMode GetTrackBindMode(object track, TrackKind kind)
        {
            switch (kind)
            {
                case TrackKind.Float:
                    return ((FloatTrack)track).bindMode;
                case TrackKind.Color:
                    return ((ColorTrack)track).bindMode;
                default:
                    return ((VectorTrack)track).bindMode;
            }
        }

        static void SetTrackBindMode(object track, TrackKind kind, BindMode mode)
        {
            switch (kind)
            {
                case TrackKind.Float:
                    ((FloatTrack)track).bindMode = mode;
                    break;
                case TrackKind.Color:
                    ((ColorTrack)track).bindMode = mode;
                    break;
                default:
                    ((VectorTrack)track).bindMode = mode;
                    break;
            }
        }

        static string GetTrackTargetText(object track, TrackKind kind)
        {
            BindMode mode = GetTrackBindMode(track, kind);
            switch (kind)
            {
                case TrackKind.Float:
                    return mode == BindMode.ByName ? ((FloatTrack)track).targetName : ((FloatTrack)track).targetSelector;
                case TrackKind.Color:
                    return mode == BindMode.ByName ? ((ColorTrack)track).targetName : ((ColorTrack)track).targetSelector;
                default:
                    return mode == BindMode.ByName ? ((VectorTrack)track).targetName : ((VectorTrack)track).targetSelector;
            }
        }

        static void SetTrackTargetText(object track, TrackKind kind, string value)
        {
            BindMode mode = GetTrackBindMode(track, kind);
            switch (kind)
            {
                case TrackKind.Float:
                    if (mode == BindMode.ByName) ((FloatTrack)track).targetName = value; else ((FloatTrack)track).targetSelector = value;
                    break;
                case TrackKind.Color:
                    if (mode == BindMode.ByName) ((ColorTrack)track).targetName = value; else ((ColorTrack)track).targetSelector = value;
                    break;
                default:
                    if (mode == BindMode.ByName) ((VectorTrack)track).targetName = value; else ((VectorTrack)track).targetSelector = value;
                    break;
            }
        }

        void ShowAddTrackMenu()
        {
            if (_clip == null)
            {
                return;
            }
            GenericMenu menu = new GenericMenu();
            foreach (FloatTrackProperty property in Enum.GetValues(typeof(FloatTrackProperty)))
            {
                FloatTrackProperty captured = property;
                menu.AddItem(new GUIContent("Float/" + captured), false, () => AddTrackOfKind(TrackKind.Float, (int)captured));
            }
            foreach (ColorTrackProperty property in Enum.GetValues(typeof(ColorTrackProperty)))
            {
                ColorTrackProperty captured = property;
                menu.AddItem(new GUIContent("Color/" + captured), false, () => AddTrackOfKind(TrackKind.Color, (int)captured));
            }
            foreach (VectorTrackProperty property in Enum.GetValues(typeof(VectorTrackProperty)))
            {
                VectorTrackProperty captured = property;
                menu.AddItem(new GUIContent("Vector/" + captured), false, () => AddTrackOfKind(TrackKind.Vector, (int)captured));
            }
            menu.ShowAsContext();
        }

        void AddTrackOfKind(TrackKind kind, int property)
        {
            Undo.RecordObject(_clip, "Add Track");
            string target = UITweenClipEditing.InferDefaultTarget(_clip);
            object created;
            switch (kind)
            {
                case TrackKind.Float:
                {
                    FloatTrack track = new FloatTrack();
                    track.bindMode = BindMode.ByName;
                    track.targetName = target;
                    track.property = (FloatTrackProperty)property;
                    _clip.floatTracks.Add(track);
                    created = track;
                    break;
                }
                case TrackKind.Color:
                {
                    ColorTrack track = new ColorTrack();
                    track.bindMode = BindMode.ByName;
                    track.targetName = target;
                    track.property = (ColorTrackProperty)property;
                    _clip.colorTracks.Add(track);
                    created = track;
                    break;
                }
                default:
                {
                    VectorTrack track = new VectorTrack();
                    track.bindMode = BindMode.ByName;
                    track.targetName = target;
                    track.property = (VectorTrackProperty)property;
                    _clip.vectorTracks.Add(track);
                    created = track;
                    break;
                }
            }
            MarkClipDirty();
            _selectedTrackObj = created;
            RebuildRows();
            RefreshView();
            if (string.IsNullOrEmpty(target))
            {
                _statusLabel.text = "Track added \u2014 set its target name in the status bar inspector";
            }
        }

        void DuplicateSelectedTrack()
        {
            if (_clip == null || _selectedTrackObj == null)
            {
                return;
            }
            Undo.RecordObject(_clip, "Duplicate Track");
            object created;
            switch (_selectedTrackKind)
            {
                case TrackKind.Float:
                {
                    FloatTrack copy = UITweenClipEditing.DuplicateFloatTrack((FloatTrack)_selectedTrackObj);
                    _clip.floatTracks.Add(copy);
                    created = copy;
                    break;
                }
                case TrackKind.Color:
                {
                    ColorTrack copy = UITweenClipEditing.DuplicateColorTrack((ColorTrack)_selectedTrackObj);
                    _clip.colorTracks.Add(copy);
                    created = copy;
                    break;
                }
                default:
                {
                    VectorTrack copy = UITweenClipEditing.DuplicateVectorTrack((VectorTrack)_selectedTrackObj);
                    _clip.vectorTracks.Add(copy);
                    created = copy;
                    break;
                }
            }
            MarkClipDirty();
            _selectedTrackObj = created;
            RebuildRows();
            RefreshView();
        }

        void HookLane(VisualElement lane, Func<float, int> addKeyAt, object track, TrackKind kind)
        {
            lane.RegisterCallback<PointerDownEvent>(evt =>
            {
                if (_clip == null)
                {
                    return;
                }
                float time = UITweenClipEditing.Snap(UITweenTimelineMath.PixelToTime(evt.localPosition.x, _timeOffset, _pixelsPerSecond), _clip.frameRate, !evt.shiftKey);
                if (evt.button == 0 && evt.clickCount >= 2)
                {
                    AddKeyCommon(addKeyAt, track, kind, time);
                    evt.StopPropagation();
                }
                else if (evt.button == 1)
                {
                    GenericMenu menu = new GenericMenu();
                    menu.AddItem(new GUIContent("Add Key Here"), false, () => AddKeyCommon(addKeyAt, track, kind, time));
                    menu.ShowAsContext();
                    evt.StopPropagation();
                }
            });
        }

        void AddKeyCommon(Func<float, int> addKeyAt, object track, TrackKind kind, float time)
        {
            Undo.RecordObject(_clip, "Add Key");
            int index = addKeyAt(time);
            MarkClipDirty();
            RebuildRows();
            for (int i = 0; i < _keyHandles.Count; i++)
            {
                if (ReferenceEquals(_keyHandles[i].track, track) && _keyHandles[i].keyIndex == index)
                {
                    SelectKey(_keyHandles[i]);
                    break;
                }
            }
            RefreshView();
        }

        VisualElement AddRowChrome(int rowIndex, Color tagColor, string label, bool muted, out Toggle muteToggle, out VisualElement cellOut)
        {
            VisualElement row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.height = Theme.RowHeight;
            row.style.flexShrink = 0f;
            row.style.backgroundColor = rowIndex % 2 == 0 ? Theme.RowEven : Theme.RowOdd;
            _rowsHost.Add(row);

            VisualElement cell = new VisualElement();
            cellOut = cell;
            cell.style.width = Theme.TrackPanelWidth;
            cell.style.flexShrink = 0f;
            cell.style.flexDirection = FlexDirection.Row;
            cell.style.alignItems = Align.Center;
            cell.style.borderRightWidth = 1f;
            cell.style.borderRightColor = Theme.Line;
            row.Add(cell);

            VisualElement tag = new VisualElement();
            tag.style.width = 4f;
            tag.style.height = 16f;
            tag.style.marginLeft = 6f;
            tag.style.backgroundColor = tagColor;
            tag.style.borderTopLeftRadius = 2f;
            tag.style.borderTopRightRadius = 2f;
            tag.style.borderBottomLeftRadius = 2f;
            tag.style.borderBottomRightRadius = 2f;
            cell.Add(tag);

            Label text = new Label(label);
            text.style.flexGrow = 1f;
            text.style.fontSize = 11f;
            text.style.color = Theme.Text;
            text.style.marginLeft = 6f;
            text.style.overflow = Overflow.Hidden;
            text.style.whiteSpace = WhiteSpace.NoWrap;
            cell.Add(text);

            muteToggle = new Toggle();
            muteToggle.SetValueWithoutNotify(muted);
            muteToggle.tooltip = "Mute track";
            muteToggle.style.marginRight = 4f;
            cell.Add(muteToggle);

            VisualElement lane = new VisualElement();
            lane.style.flexGrow = 1f;
            lane.style.overflow = Overflow.Hidden;
            lane.style.opacity = muted ? 0.3f : 1f;
            row.Add(lane);
            return lane;
        }

        void AddKeyHandle(VisualElement lane, TrackKind kind, object track, int keyIndex)
        {
            KeyHandle key = new KeyHandle();
            key.kind = kind;
            key.track = track;
            key.keyIndex = keyIndex;
            key.lane = lane;
            key.style.position = Position.Absolute;
            key.style.width = Theme.KeySize;
            key.style.height = Theme.KeySize;
            key.style.top = (Theme.RowHeight - Theme.KeySize) / 2f;
            key.style.backgroundColor = Theme.Key;
            key.style.rotate = new Rotate(new Angle(45f, AngleUnit.Degree));
            key.style.borderLeftWidth = 1f;
            key.style.borderRightWidth = 1f;
            key.style.borderTopWidth = 1f;
            key.style.borderBottomWidth = 1f;
            key.tooltip = DescribeKey(key) + " \u2014 drag to move, Del to delete";
            key.RegisterCallback<PointerDownEvent>(evt => OnKeyPointerDown(key, evt));
            key.RegisterCallback<PointerMoveEvent>(evt => OnKeyPointerMove(key, evt));
            key.RegisterCallback<PointerUpEvent>(evt => OnKeyPointerUp(key, evt));
            key.RegisterCallback<PointerEnterEvent>(evt =>
            {
                if (_selectedKey != key)
                {
                    key.style.backgroundColor = Theme.KeyHover;
                }
            });
            key.RegisterCallback<PointerLeaveEvent>(evt =>
            {
                if (_selectedKey != key)
                {
                    key.style.backgroundColor = Theme.Key;
                }
            });
            _keyHandles.Add(key);
            lane.Add(key);
        }

        void OnKeyPointerDown(KeyHandle key, PointerDownEvent evt)
        {
            if (evt.button == 1)
            {
                SelectKey(key);
                GenericMenu menu = new GenericMenu();
                menu.AddItem(new GUIContent("Delete Key"), false, DeleteSelection);
                menu.ShowAsContext();
                evt.StopPropagation();
                return;
            }
            if (evt.button != 0)
            {
                return;
            }
            SelectKey(key);
            _draggedKey = key;
            float laneX = key.lane.WorldToLocal(new Vector2(evt.position.x, evt.position.y)).x;
            _dragGrabOffset = GetKeyTime(key) - UITweenTimelineMath.PixelToTime(laneX, _timeOffset, _pixelsPerSecond);
            Undo.RecordObject(_clip, "Move Key");
            key.CapturePointer(evt.pointerId);
            evt.StopPropagation();
        }

        void OnKeyPointerMove(KeyHandle key, PointerMoveEvent evt)
        {
            if (_draggedKey != key || !key.HasPointerCapture(evt.pointerId))
            {
                return;
            }
            float laneX = key.lane.WorldToLocal(new Vector2(evt.position.x, evt.position.y)).x;
            float raw = UITweenTimelineMath.PixelToTime(laneX, _timeOffset, _pixelsPerSecond) + _dragGrabOffset;
            float time = UITweenClipEditing.Snap(raw, _clip.frameRate, !evt.shiftKey);
            SetKeyTime(key, time);
            key.style.left = UITweenTimelineMath.TimeToPixel(time, _timeOffset, _pixelsPerSecond) - Theme.KeySize / 2f;
            if (_inspectorTimeField != null)
            {
                _inspectorTimeField.SetValueWithoutNotify(time);
            }
            _statusLabel.text = DescribeKey(key);
            RebuildRuler();
            RefreshOverlay();
            if (ClipMutated != null)
            {
                ClipMutated();
            }
        }

        void OnKeyPointerUp(KeyHandle key, PointerUpEvent evt)
        {
            if (_draggedKey != key)
            {
                return;
            }
            key.ReleasePointer(evt.pointerId);
            _draggedKey = null;
            key.keyIndex = SortTrackedKey(key);
            MarkClipDirty();
            RebuildRows();
            RefreshView();
        }

        void SelectKey(KeyHandle key)
        {
            ClearSelectionVisual();
            _selectedMarkerIndex = -1;
            _selectedKey = key;
            key.style.backgroundColor = Theme.Key;
            key.style.borderLeftColor = Theme.KeySelected;
            key.style.borderRightColor = Theme.KeySelected;
            key.style.borderTopColor = Theme.KeySelected;
            key.style.borderBottomColor = Theme.KeySelected;
            key.style.scale = new Scale(new Vector3(1.25f, 1.25f, 1f));
            _statusLabel.text = DescribeKey(key);
            BuildKeyInspector(key);
            Focus();
        }

        void DeselectAll()
        {
            ClearSelectionVisual();
            ClearTrackSelectionVisual();
            _selectedKey = null;
            bool markerWasSelected = _selectedMarkerIndex >= 0;
            _selectedMarkerIndex = -1;
            HideInspector();
            _statusLabel.text = SummaryText();
            if (markerWasSelected)
            {
                RebuildRuler();
            }
        }

        void ClearSelectionVisual()
        {
            if (_selectedKey == null)
            {
                return;
            }
            Color transparent = new Color(0f, 0f, 0f, 0f);
            _selectedKey.style.borderLeftColor = transparent;
            _selectedKey.style.borderRightColor = transparent;
            _selectedKey.style.borderTopColor = transparent;
            _selectedKey.style.borderBottomColor = transparent;
            _selectedKey.style.scale = new Scale(new Vector3(1f, 1f, 1f));
            _selectedKey.style.backgroundColor = Theme.Key;
        }

        void SelectMarker(int markerIndex)
        {
            ClearSelectionVisual();
            _selectedKey = null;
            _selectedMarkerIndex = markerIndex;
            ClipMarker marker = _clip.markers[markerIndex];
            _statusLabel.text = "Marker \"" + marker.name + "\" at " + FormatTime(marker.time) + "s";
            BuildMarkerInspector();
            RebuildRuler();
            Focus();
        }

        void HideInspector()
        {
            _inspectorHost.Clear();
            _inspectorHost.style.display = DisplayStyle.None;
            _inspectorTimeField = null;
        }

        void BuildKeyInspector(KeyHandle key)
        {
            _inspectorHost.Clear();
            _inspectorHost.style.display = DisplayStyle.Flex;

            _inspectorHost.Add(MakeInspectorLabel("t"));
            _inspectorTimeField = MakeInspectorFloatField(56f, GetKeyTime(key));
            _inspectorTimeField.RegisterValueChangedCallback(evt =>
            {
                if (_selectedKey == null)
                {
                    return;
                }
                Undo.RecordObject(_clip, "Edit Key Time");
                SetKeyTime(_selectedKey, Mathf.Max(0f, evt.newValue));
                _selectedKey.keyIndex = SortTrackedKey(_selectedKey);
                MarkClipDirty();
                RebuildRows();
                RefreshView();
            });
            _inspectorHost.Add(_inspectorTimeField);

            switch (key.kind)
            {
                case TrackKind.Float:
                {
                    FloatTrack track = (FloatTrack)key.track;
                    _inspectorHost.Add(MakeInspectorLabel("value"));
                    FloatField valueField = MakeInspectorFloatField(56f, track.keys[key.keyIndex].value);
                    valueField.RegisterValueChangedCallback(evt =>
                    {
                        if (_selectedKey == null)
                        {
                            return;
                        }
                        Undo.RecordObject(_clip, "Edit Key Value");
                        FloatKey k = track.keys[_selectedKey.keyIndex];
                        k.value = evt.newValue;
                        track.keys[_selectedKey.keyIndex] = k;
                        MarkClipDirty();
                        _statusLabel.text = DescribeKey(_selectedKey);
                    });
                    _inspectorHost.Add(valueField);
                    break;
                }
                case TrackKind.Color:
                {
                    ColorTrack track = (ColorTrack)key.track;
                    _inspectorHost.Add(MakeInspectorLabel("value"));
                    ColorField colorField = new ColorField();
                    colorField.value = track.keys[key.keyIndex].value;
                    colorField.style.width = 60f;
                    colorField.style.height = 16f;
                    colorField.style.marginLeft = 2f;
                    colorField.RegisterValueChangedCallback(evt =>
                    {
                        if (_selectedKey == null)
                        {
                            return;
                        }
                        Undo.RecordObject(_clip, "Edit Key Value");
                        ColorKey k = track.keys[_selectedKey.keyIndex];
                        k.value = evt.newValue;
                        track.keys[_selectedKey.keyIndex] = k;
                        MarkClipDirty();
                        _statusLabel.text = DescribeKey(_selectedKey);
                    });
                    _inspectorHost.Add(colorField);
                    break;
                }
                case TrackKind.Vector:
                {
                    VectorTrack track = (VectorTrack)key.track;
                    _inspectorHost.Add(MakeInspectorLabel("x"));
                    FloatField xField = MakeInspectorFloatField(48f, track.keys[key.keyIndex].value.x);
                    xField.RegisterValueChangedCallback(evt =>
                    {
                        if (_selectedKey == null)
                        {
                            return;
                        }
                        Undo.RecordObject(_clip, "Edit Key Value");
                        VectorKey k = track.keys[_selectedKey.keyIndex];
                        k.value = new Vector2(evt.newValue, k.value.y);
                        track.keys[_selectedKey.keyIndex] = k;
                        MarkClipDirty();
                        _statusLabel.text = DescribeKey(_selectedKey);
                    });
                    _inspectorHost.Add(xField);
                    _inspectorHost.Add(MakeInspectorLabel("y"));
                    FloatField yField = MakeInspectorFloatField(48f, track.keys[key.keyIndex].value.y);
                    yField.RegisterValueChangedCallback(evt =>
                    {
                        if (_selectedKey == null)
                        {
                            return;
                        }
                        Undo.RecordObject(_clip, "Edit Key Value");
                        VectorKey k = track.keys[_selectedKey.keyIndex];
                        k.value = new Vector2(k.value.x, evt.newValue);
                        track.keys[_selectedKey.keyIndex] = k;
                        MarkClipDirty();
                        _statusLabel.text = DescribeKey(_selectedKey);
                    });
                    _inspectorHost.Add(yField);
                    break;
                }
            }

            _inspectorHost.Add(MakeInspectorLabel("ease"));
            EnumField easeField = new EnumField();
            easeField.Init(GetKeyEase(key));
            easeField.style.width = 100f;
            easeField.style.height = 16f;
            easeField.style.marginLeft = 2f;
            easeField.tooltip = "Easing towards the next key";
            easeField.RegisterValueChangedCallback(evt =>
            {
                if (_selectedKey == null)
                {
                    return;
                }
                Undo.RecordObject(_clip, "Edit Key Easing");
                SetKeyEase(_selectedKey, (Ease)evt.newValue);
                MarkClipDirty();
                _statusLabel.text = DescribeKey(_selectedKey);
            });
            _inspectorHost.Add(easeField);

            _inspectorHost.Add(MakeInspectorDeleteButton());
        }

        void BuildMarkerInspector()
        {
            _inspectorHost.Clear();
            _inspectorHost.style.display = DisplayStyle.Flex;
            ClipMarker marker = _clip.markers[_selectedMarkerIndex];

            _inspectorHost.Add(MakeInspectorLabel("marker"));
            TextField nameField = new TextField();
            nameField.SetValueWithoutNotify(marker.name);
            nameField.style.width = 100f;
            nameField.style.height = 16f;
            nameField.style.marginLeft = 2f;
            nameField.RegisterCallback<FocusInEvent>(evt =>
            {
                if (_selectedMarkerIndex >= 0)
                {
                    Undo.RecordObject(_clip, "Rename Marker");
                }
            });
            nameField.RegisterValueChangedCallback(evt =>
            {
                if (_selectedMarkerIndex < 0)
                {
                    return;
                }
                ClipMarker m = _clip.markers[_selectedMarkerIndex];
                m.name = evt.newValue;
                _clip.markers[_selectedMarkerIndex] = m;
                MarkClipDirty();
                _statusLabel.text = "Marker \"" + m.name + "\" at " + FormatTime(m.time) + "s";
                RebuildRuler();
            });
            _inspectorHost.Add(nameField);

            _inspectorHost.Add(MakeInspectorLabel("t"));
            _inspectorTimeField = MakeInspectorFloatField(56f, marker.time);
            _inspectorTimeField.RegisterValueChangedCallback(evt =>
            {
                if (_selectedMarkerIndex < 0)
                {
                    return;
                }
                Undo.RecordObject(_clip, "Move Marker");
                ClipMarker m = _clip.markers[_selectedMarkerIndex];
                m.time = Mathf.Max(0f, evt.newValue);
                _clip.markers[_selectedMarkerIndex] = m;
                _selectedMarkerIndex = UITweenClipEditing.SortMarkersTracking(_clip, _selectedMarkerIndex);
                MarkClipDirty();
                _statusLabel.text = "Marker \"" + m.name + "\" at " + FormatTime(m.time) + "s";
                RebuildRuler();
            });
            _inspectorHost.Add(_inspectorTimeField);

            _inspectorHost.Add(MakeInspectorDeleteButton());
        }

        Label MakeInspectorLabel(string text)
        {
            Label label = new Label(text);
            label.style.fontSize = 10f;
            label.style.color = Theme.TextDim;
            label.style.marginLeft = 6f;
            return label;
        }

        FloatField MakeInspectorFloatField(float width, float value)
        {
            FloatField field = new FloatField();
            field.SetValueWithoutNotify(value);
            field.isDelayed = true;
            field.style.width = width;
            field.style.height = 16f;
            field.style.marginLeft = 2f;
            return field;
        }

        Button MakeInspectorDeleteButton()
        {
            Button button = new Button(DeleteSelection);
            button.text = "\u2715";
            button.tooltip = "Delete (Del)";
            button.style.width = 20f;
            button.style.height = 16f;
            button.style.marginLeft = 6f;
            button.style.fontSize = 10f;
            return button;
        }

        void DeleteSelection()
        {
            if (_clip == null)
            {
                return;
            }
            if (_selectedKey != null)
            {
                KeyHandle key = _selectedKey;
                Undo.RecordObject(_clip, "Delete Key");
                RemoveKeyAt(key);
                MarkClipDirty();
                _selectedKey = null;
                HideInspector();
                RebuildRows();
                RefreshView();
                return;
            }
            if (_selectedMarkerIndex >= 0)
            {
                Undo.RecordObject(_clip, "Delete Marker");
                _clip.markers.RemoveAt(_selectedMarkerIndex);
                _selectedMarkerIndex = -1;
                MarkClipDirty();
                HideInspector();
                RefreshView();
                return;
            }
            if (_selectedTrackObj != null)
            {
                Undo.RecordObject(_clip, "Delete Track");
                switch (_selectedTrackKind)
                {
                    case TrackKind.Float:
                        _clip.floatTracks.Remove((FloatTrack)_selectedTrackObj);
                        break;
                    case TrackKind.Color:
                        _clip.colorTracks.Remove((ColorTrack)_selectedTrackObj);
                        break;
                    default:
                        _clip.vectorTracks.Remove((VectorTrack)_selectedTrackObj);
                        break;
                }
                ClearTrackSelectionVisual();
                MarkClipDirty();
                HideInspector();
                RebuildRows();
                RefreshView();
            }
        }

        void OnKeyDown(KeyDownEvent evt)
        {
            if (evt.keyCode == KeyCode.Delete || evt.keyCode == KeyCode.Backspace)
            {
                if (_selectedKey != null || _selectedMarkerIndex >= 0 || _selectedTrackObj != null)
                {
                    DeleteSelection();
                    evt.StopPropagation();
                }
            }
        }

        float GetKeyTime(KeyHandle handle)
        {
            switch (handle.kind)
            {
                case TrackKind.Float:
                    return ((FloatTrack)handle.track).keys[handle.keyIndex].time;
                case TrackKind.Color:
                    return ((ColorTrack)handle.track).keys[handle.keyIndex].time;
                default:
                    return ((VectorTrack)handle.track).keys[handle.keyIndex].time;
            }
        }

        void SetKeyTime(KeyHandle handle, float time)
        {
            switch (handle.kind)
            {
                case TrackKind.Float:
                {
                    FloatTrack track = (FloatTrack)handle.track;
                    FloatKey key = track.keys[handle.keyIndex];
                    key.time = time;
                    track.keys[handle.keyIndex] = key;
                    break;
                }
                case TrackKind.Color:
                {
                    ColorTrack track = (ColorTrack)handle.track;
                    ColorKey key = track.keys[handle.keyIndex];
                    key.time = time;
                    track.keys[handle.keyIndex] = key;
                    break;
                }
                default:
                {
                    VectorTrack track = (VectorTrack)handle.track;
                    VectorKey key = track.keys[handle.keyIndex];
                    key.time = time;
                    track.keys[handle.keyIndex] = key;
                    break;
                }
            }
        }

        Ease GetKeyEase(KeyHandle handle)
        {
            switch (handle.kind)
            {
                case TrackKind.Float:
                    return ((FloatTrack)handle.track).keys[handle.keyIndex].easeToNext;
                case TrackKind.Color:
                    return ((ColorTrack)handle.track).keys[handle.keyIndex].easeToNext;
                default:
                    return ((VectorTrack)handle.track).keys[handle.keyIndex].easeToNext;
            }
        }

        void SetKeyEase(KeyHandle handle, Ease ease)
        {
            switch (handle.kind)
            {
                case TrackKind.Float:
                {
                    FloatTrack track = (FloatTrack)handle.track;
                    FloatKey key = track.keys[handle.keyIndex];
                    key.easeToNext = ease;
                    track.keys[handle.keyIndex] = key;
                    break;
                }
                case TrackKind.Color:
                {
                    ColorTrack track = (ColorTrack)handle.track;
                    ColorKey key = track.keys[handle.keyIndex];
                    key.easeToNext = ease;
                    track.keys[handle.keyIndex] = key;
                    break;
                }
                default:
                {
                    VectorTrack track = (VectorTrack)handle.track;
                    VectorKey key = track.keys[handle.keyIndex];
                    key.easeToNext = ease;
                    track.keys[handle.keyIndex] = key;
                    break;
                }
            }
        }

        int SortTrackedKey(KeyHandle handle)
        {
            switch (handle.kind)
            {
                case TrackKind.Float:
                    return UITweenClipEditing.SortFloatTrackTracking((FloatTrack)handle.track, handle.keyIndex);
                case TrackKind.Color:
                    return UITweenClipEditing.SortColorTrackTracking((ColorTrack)handle.track, handle.keyIndex);
                default:
                    return UITweenClipEditing.SortVectorTrackTracking((VectorTrack)handle.track, handle.keyIndex);
            }
        }

        void RemoveKeyAt(KeyHandle handle)
        {
            switch (handle.kind)
            {
                case TrackKind.Float:
                    ((FloatTrack)handle.track).keys.RemoveAt(handle.keyIndex);
                    break;
                case TrackKind.Color:
                    ((ColorTrack)handle.track).keys.RemoveAt(handle.keyIndex);
                    break;
                default:
                    ((VectorTrack)handle.track).keys.RemoveAt(handle.keyIndex);
                    break;
            }
        }

        string DescribeKey(KeyHandle handle)
        {
            switch (handle.kind)
            {
                case TrackKind.Float:
                {
                    FloatTrack track = (FloatTrack)handle.track;
                    FloatKey key = track.keys[handle.keyIndex];
                    return DescribeTarget(track.bindMode, track.targetName, track.targetSelector) + " \u00b7 " + track.property + " \u2014 key " + (handle.keyIndex + 1) + "/" + track.keys.Count + ": t=" + FormatTime(key.time) + "s, value=" + key.value.ToString("0.###", CultureInfo.InvariantCulture) + ", ease=" + key.easeToNext;
                }
                case TrackKind.Color:
                {
                    ColorTrack track = (ColorTrack)handle.track;
                    ColorKey key = track.keys[handle.keyIndex];
                    return DescribeTarget(track.bindMode, track.targetName, track.targetSelector) + " \u00b7 " + track.property + " \u2014 key " + (handle.keyIndex + 1) + "/" + track.keys.Count + ": t=" + FormatTime(key.time) + "s, value=(" + key.value.r.ToString("0.##", CultureInfo.InvariantCulture) + ", " + key.value.g.ToString("0.##", CultureInfo.InvariantCulture) + ", " + key.value.b.ToString("0.##", CultureInfo.InvariantCulture) + ", " + key.value.a.ToString("0.##", CultureInfo.InvariantCulture) + "), ease=" + key.easeToNext;
                }
                default:
                {
                    VectorTrack track = (VectorTrack)handle.track;
                    VectorKey key = track.keys[handle.keyIndex];
                    return DescribeTarget(track.bindMode, track.targetName, track.targetSelector) + " \u00b7 " + track.property + " \u2014 key " + (handle.keyIndex + 1) + "/" + track.keys.Count + ": t=" + FormatTime(key.time) + "s, value=(" + key.value.x.ToString("0.###", CultureInfo.InvariantCulture) + ", " + key.value.y.ToString("0.###", CultureInfo.InvariantCulture) + "), ease=" + key.easeToNext;
                }
            }
        }

        void RebuildRuler()
        {
            _ruler.Clear();
            if (_clip == null)
            {
                return;
            }
            float width = _ruler.resolvedStyle.width;
            if (float.IsNaN(width) || width <= 0f)
            {
                return;
            }
            float effectiveDuration = _clip.EffectiveDuration;
            float durationPixel = UITweenTimelineMath.TimeToPixel(effectiveDuration, _timeOffset, _pixelsPerSecond);

            VisualElement rulerDim = new VisualElement();
            rulerDim.style.position = Position.Absolute;
            rulerDim.style.top = 0f;
            rulerDim.style.bottom = 0f;
            rulerDim.style.right = 0f;
            rulerDim.style.left = Mathf.Max(0f, durationPixel);
            rulerDim.style.backgroundColor = Theme.OutsideDim;
            rulerDim.pickingMode = PickingMode.Ignore;
            _ruler.Add(rulerDim);

            float endTime = UITweenTimelineMath.PixelToTime(width, _timeOffset, _pixelsPerSecond);

            float frameStep = 1f / Mathf.Max(1, _clip.frameRate);
            if (frameStep * _pixelsPerSecond >= 7f)
            {
                float t = Mathf.Ceil(Mathf.Max(0f, _timeOffset) / frameStep) * frameStep;
                int guard = 0;
                while (t <= endTime && guard < 500)
                {
                    AddRulerTick(t, 5f, Theme.TickMinor);
                    t += frameStep;
                    guard++;
                }
            }

            float step = UITweenTimelineMath.NiceStep(_pixelsPerSecond, 70f);
            float major = Mathf.Ceil(Mathf.Max(0f, _timeOffset) / step) * step;
            int majorGuard = 0;
            while (major <= endTime && majorGuard < 200)
            {
                float x = UITweenTimelineMath.TimeToPixel(major, _timeOffset, _pixelsPerSecond);
                AddRulerTick(major, 9f, Theme.TickMajor);
                Label tickLabel = new Label(FormatTime(major));
                tickLabel.style.position = Position.Absolute;
                tickLabel.style.left = x + 3f;
                tickLabel.style.top = 2f;
                tickLabel.style.fontSize = 10f;
                tickLabel.style.color = Theme.TextDim;
                tickLabel.pickingMode = PickingMode.Ignore;
                _ruler.Add(tickLabel);
                major += step;
                majorGuard++;
            }

            for (int i = 0; i < _clip.markers.Count; i++)
            {
                ClipMarker marker = _clip.markers[i];
                float x = UITweenTimelineMath.TimeToPixel(marker.time, _timeOffset, _pixelsPerSecond);
                if (x < -40f || x > width + 40f)
                {
                    continue;
                }
                bool selected = i == _selectedMarkerIndex;
                VisualElement stem = new VisualElement();
                stem.style.position = Position.Absolute;
                stem.style.left = x;
                stem.style.top = Theme.RulerHeight - 12f;
                stem.style.width = 1f;
                stem.style.height = 12f;
                stem.style.backgroundColor = Theme.Marker;
                stem.pickingMode = PickingMode.Ignore;
                _ruler.Add(stem);
                VisualElement flag = new VisualElement();
                flag.style.position = Position.Absolute;
                flag.style.left = x - 1f;
                flag.style.top = Theme.RulerHeight - 20f;
                flag.style.width = 9f;
                flag.style.height = 9f;
                flag.style.backgroundColor = selected ? Theme.MarkerSelected : Theme.Marker;
                flag.style.borderLeftWidth = 1f;
                flag.style.borderRightWidth = 1f;
                flag.style.borderTopWidth = 1f;
                flag.style.borderBottomWidth = 1f;
                Color border = selected ? Theme.KeySelected : new Color(0f, 0f, 0f, 0f);
                flag.style.borderLeftColor = border;
                flag.style.borderRightColor = border;
                flag.style.borderTopColor = border;
                flag.style.borderBottomColor = border;
                flag.tooltip = "Marker \"" + marker.name + "\" \u2014 drag to move, Del to delete";
                flag.userData = i;
                _ruler.Add(flag);
                Label markerLabel = new Label(marker.name);
                markerLabel.style.position = Position.Absolute;
                markerLabel.style.left = x + 10f;
                markerLabel.style.top = Theme.RulerHeight - 21f;
                markerLabel.style.fontSize = 9f;
                markerLabel.style.color = Theme.Marker;
                markerLabel.pickingMode = PickingMode.Ignore;
                _ruler.Add(markerLabel);
            }

            VisualElement durationSeg = new VisualElement();
            durationSeg.style.position = Position.Absolute;
            durationSeg.style.left = durationPixel;
            durationSeg.style.top = 0f;
            durationSeg.style.bottom = 0f;
            durationSeg.style.width = 2f;
            durationSeg.style.backgroundColor = Theme.DurationLine;
            durationSeg.pickingMode = PickingMode.Ignore;
            _ruler.Add(durationSeg);

            float playheadPixel = UITweenTimelineMath.TimeToPixel(_playheadTime, _timeOffset, _pixelsPerSecond);
            VisualElement playheadSeg = new VisualElement();
            playheadSeg.style.position = Position.Absolute;
            playheadSeg.style.left = playheadPixel;
            playheadSeg.style.top = 0f;
            playheadSeg.style.bottom = 0f;
            playheadSeg.style.width = 1f;
            playheadSeg.style.backgroundColor = Theme.Playhead;
            playheadSeg.pickingMode = PickingMode.Ignore;
            _ruler.Add(playheadSeg);
            VisualElement handle = new VisualElement();
            handle.style.position = Position.Absolute;
            handle.style.left = playheadPixel - 4.5f;
            handle.style.top = Theme.RulerHeight - 9f;
            handle.style.width = 9f;
            handle.style.height = 9f;
            handle.style.backgroundColor = Theme.Playhead;
            handle.style.rotate = new Rotate(new Angle(45f, AngleUnit.Degree));
            handle.pickingMode = PickingMode.Ignore;
            _ruler.Add(handle);
        }

        void AddRulerTick(float time, float height, Color color)
        {
            VisualElement tick = new VisualElement();
            tick.style.position = Position.Absolute;
            tick.style.left = UITweenTimelineMath.TimeToPixel(time, _timeOffset, _pixelsPerSecond);
            tick.style.top = Theme.RulerHeight - height;
            tick.style.width = 1f;
            tick.style.height = height;
            tick.style.backgroundColor = color;
            tick.pickingMode = PickingMode.Ignore;
            _ruler.Add(tick);
        }

        void RefreshKeyPositions()
        {
            for (int i = 0; i < _keyHandles.Count; i++)
            {
                KeyHandle key = _keyHandles[i];
                key.style.left = UITweenTimelineMath.TimeToPixel(GetKeyTime(key), _timeOffset, _pixelsPerSecond) - Theme.KeySize / 2f;
            }
        }

        void RefreshOverlay()
        {
            if (_clip == null)
            {
                _playheadLine.style.display = DisplayStyle.None;
                _durationLine.style.display = DisplayStyle.None;
                _durationDim.style.display = DisplayStyle.None;
                return;
            }
            _playheadLine.style.display = DisplayStyle.Flex;
            _durationLine.style.display = DisplayStyle.Flex;
            _durationDim.style.display = DisplayStyle.Flex;
            float durationPixel = UITweenTimelineMath.TimeToPixel(_clip.EffectiveDuration, _timeOffset, _pixelsPerSecond);
            _durationLine.style.left = durationPixel;
            _durationDim.style.left = Mathf.Max(0f, durationPixel);
            _playheadLine.style.left = UITweenTimelineMath.TimeToPixel(_playheadTime, _timeOffset, _pixelsPerSecond);
        }

        string SummaryText()
        {
            if (_clip == null)
            {
                return "";
            }
            string durationText = FormatTime(_clip.EffectiveDuration) + "s" + (_clip.duration <= 0f ? " (from last key)" : "");
            return _clip.name + " \u00b7 " + _clip.TotalTrackCount + " tracks \u00b7 duration " + durationText + " \u00b7 " + _clip.markers.Count + " markers \u00b7 dbl-click lane: add key \u00b7 dbl-click ruler: add marker \u00b7 drag to move \u00b7 Del: delete \u00b7 Shift: no snap";
        }

        static string DescribeTarget(BindMode mode, string targetName, string selector)
        {
            if (mode == BindMode.ByName)
            {
                return string.IsNullOrEmpty(targetName) ? "(no target)" : targetName;
            }
            return string.IsNullOrEmpty(selector) ? "(no selector)" : selector;
        }

        static string FormatTime(float time)
        {
            return time.ToString("0.###", CultureInfo.InvariantCulture);
        }

        void OnWheel(WheelEvent evt)
        {
            if (_clip == null)
            {
                return;
            }
            if (evt.ctrlKey)
            {
                float pivotPixel = Mathf.Max(0f, evt.localMousePosition.x - Theme.TrackPanelWidth);
                float pivotTime = UITweenTimelineMath.PixelToTime(pivotPixel, _timeOffset, _pixelsPerSecond);
                float factor = evt.delta.y < 0f ? 1.15f : 1f / 1.15f;
                float newZoom = UITweenTimelineMath.ClampZoom(_pixelsPerSecond * factor);
                _timeOffset = UITweenTimelineMath.OffsetForZoomPivot(pivotTime, pivotPixel, newZoom);
                _pixelsPerSecond = newZoom;
            }
            else
            {
                _timeOffset += evt.delta.y * 24f / _pixelsPerSecond;
            }
            evt.StopPropagation();
            RefreshView();
        }

        void OnPanDown(PointerDownEvent evt)
        {
            if (!IsInsideInspector(evt.target as VisualElement))
            {
                Focus();
            }
            if (_clip == null || evt.button != 2)
            {
                return;
            }
            _panPointerId = evt.pointerId;
            _panLastX = evt.localPosition.x;
            this.CapturePointer(evt.pointerId);
        }

        bool IsInsideInspector(VisualElement element)
        {
            while (element != null)
            {
                if (element == _inspectorHost)
                {
                    return true;
                }
                element = element.parent;
            }
            return false;
        }

        void OnPanMove(PointerMoveEvent evt)
        {
            if (_panPointerId != evt.pointerId || !this.HasPointerCapture(evt.pointerId))
            {
                return;
            }
            float dx = evt.localPosition.x - _panLastX;
            _panLastX = evt.localPosition.x;
            _timeOffset -= dx / _pixelsPerSecond;
            RefreshView();
        }

        void OnPanUp(PointerUpEvent evt)
        {
            if (_panPointerId != evt.pointerId)
            {
                return;
            }
            this.ReleasePointer(evt.pointerId);
            _panPointerId = -1;
        }

        void OnRulerDown(PointerDownEvent evt)
        {
            if (_clip == null)
            {
                return;
            }
            VisualElement target = evt.target as VisualElement;
            bool onMarker = target != null && target.userData is int;
            if (evt.button == 1)
            {
                if (onMarker)
                {
                    int index = (int)target.userData;
                    SelectMarker(index);
                    GenericMenu markerMenu = new GenericMenu();
                    markerMenu.AddItem(new GUIContent("Delete Marker"), false, DeleteSelection);
                    markerMenu.ShowAsContext();
                }
                else
                {
                    float time = UITweenClipEditing.Snap(UITweenTimelineMath.PixelToTime(evt.localPosition.x, _timeOffset, _pixelsPerSecond), _clip.frameRate, !evt.shiftKey);
                    GenericMenu menu = new GenericMenu();
                    menu.AddItem(new GUIContent("Add Marker Here"), false, () => AddMarkerAt(time));
                    menu.ShowAsContext();
                }
                evt.StopPropagation();
                return;
            }
            if (evt.button != 0)
            {
                return;
            }
            if (onMarker)
            {
                SelectMarker((int)target.userData);
                _draggingMarker = true;
                Undo.RecordObject(_clip, "Move Marker");
                _ruler.CapturePointer(evt.pointerId);
                _scrubPointerId = evt.pointerId;
                evt.StopPropagation();
                return;
            }
            if (evt.clickCount >= 2)
            {
                float time = UITweenClipEditing.Snap(UITweenTimelineMath.PixelToTime(evt.localPosition.x, _timeOffset, _pixelsPerSecond), _clip.frameRate, !evt.shiftKey);
                AddMarkerAt(time);
                evt.StopPropagation();
                return;
            }
            _scrubPointerId = evt.pointerId;
            _draggingMarker = false;
            _ruler.CapturePointer(evt.pointerId);
            SetPlayheadFromPixel(evt.localPosition.x, !evt.shiftKey);
            evt.StopPropagation();
        }

        void AddMarkerAt(float time)
        {
            Undo.RecordObject(_clip, "Add Marker");
            int index = UITweenClipEditing.AddMarker(_clip, time);
            MarkClipDirty();
            SelectMarker(index);
        }

        void OnRulerMove(PointerMoveEvent evt)
        {
            if (_scrubPointerId != evt.pointerId || !_ruler.HasPointerCapture(evt.pointerId))
            {
                return;
            }
            if (_draggingMarker && _selectedMarkerIndex >= 0)
            {
                float time = UITweenClipEditing.Snap(UITweenTimelineMath.PixelToTime(evt.localPosition.x, _timeOffset, _pixelsPerSecond), _clip.frameRate, !evt.shiftKey);
                ClipMarker marker = _clip.markers[_selectedMarkerIndex];
                marker.time = time;
                _clip.markers[_selectedMarkerIndex] = marker;
                if (_inspectorTimeField != null)
                {
                    _inspectorTimeField.SetValueWithoutNotify(time);
                }
                _statusLabel.text = "Marker \"" + marker.name + "\" at " + FormatTime(time) + "s";
                RebuildRuler();
                return;
            }
            SetPlayheadFromPixel(evt.localPosition.x, !evt.shiftKey);
        }

        void OnRulerUp(PointerUpEvent evt)
        {
            if (_scrubPointerId != evt.pointerId)
            {
                return;
            }
            _ruler.ReleasePointer(evt.pointerId);
            _scrubPointerId = -1;
            if (_draggingMarker)
            {
                _draggingMarker = false;
                if (_selectedMarkerIndex >= 0)
                {
                    _selectedMarkerIndex = UITweenClipEditing.SortMarkersTracking(_clip, _selectedMarkerIndex);
                    MarkClipDirty();
                    RebuildRuler();
                }
            }
        }

        void OnBodyDown(PointerDownEvent evt)
        {
            if (evt.button == 0 && evt.clickCount < 2)
            {
                DeselectAll();
            }
        }

        void OnRulerGeometry(GeometryChangedEvent evt)
        {
            RefreshView();
        }

        void SetPlayheadFromPixel(float pixel, bool snap)
        {
            float raw = UITweenTimelineMath.PixelToTime(pixel, _timeOffset, _pixelsPerSecond);
            _playheadTime = UITweenClipEditing.Snap(raw, _clip != null ? _clip.frameRate : 0, snap);
            if (PlayheadChanged != null)
            {
                PlayheadChanged(_playheadTime);
            }
            RefreshView();
        }
    }
}
