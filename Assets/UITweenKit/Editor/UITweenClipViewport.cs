using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace UITweenKit.Editor
{
    public enum StageTool
    {
        Move,
        Scale,
        Rotate
    }

    public sealed class UITweenClipViewport : VisualElement
    {
        VisualTreeAsset _asset;
        VisualElement _instanceRoot;
        VisualElement _stage;
        VisualElement _stageContent;
        VisualElement _treeHost;
        ScrollView _treeScroll;
        VisualElement _selectionOutline;
        Label _treeHeaderLabel;
        Label _emptyHint;
        Button _addTrackButton;
        VisualElement _selectedElement;
        VisualElement _selectedTreeRow;
        readonly Dictionary<VisualElement, VisualElement> _treeRows = new Dictionary<VisualElement, VisualElement>();

        float _zoom = 1f;
        Vector2 _panOffset;
        int _panPointerId = -1;
        Vector2 _panLast;

        bool _recording;
        StageTool _tool = StageTool.Move;
        VisualElement _toolBar;
        readonly List<Button> _toolButtons = new List<Button>();
        VisualElement _draggedElement;
        int _dragPointerId = -1;
        Vector2 _dragStartPointer;
        Vector2 _dragStartTranslate;
        Vector2 _dragStartScale;
        float _dragStartRotate;

        public event Action RecordStrokeStarted;
        public event Action RecordStrokeEnded;
        public event Action<VisualElement> ElementSelected;
        public event Action<string> AddTrackRequested;
        public event Action<string, Vector2> TranslateRecorded;
        public event Action<string, FloatTrackProperty, float> FloatRecorded;
        public event Action<string, VectorTrackProperty, Vector2> VectorRecorded;
        public event Action<string, ColorTrackProperty, Color> ColorRecorded;

        VisualElement _recordPanel;
        FloatField _recTx;
        FloatField _recTy;
        FloatField _recSx;
        FloatField _recSy;
        FloatField _recRotate;
        FloatField _recOpacity;
        UnityEditor.UIElements.ColorField _recBackground;
        UnityEditor.UIElements.ColorField _recTextColor;
        bool _refreshingRecordValues;

        public VisualElement InstanceRoot
        {
            get { return _instanceRoot; }
        }

        public VisualElement SelectedElement
        {
            get { return _selectedElement; }
        }

        public bool Recording
        {
            get { return _recording; }
            set
            {
                _recording = value;
                UpdateHint();
                UpdateRecordPanelVisibility();
            }
        }

        public UITweenClipViewport()
        {
            style.flexDirection = FlexDirection.Row;
            style.height = Length.Percent(46f);
            style.flexShrink = 0f;
            style.borderBottomWidth = 1f;
            style.borderBottomColor = Theme.Line;
            BuildChrome();
        }

        void BuildChrome()
        {
            VisualElement treePanel = new VisualElement();
            treePanel.style.width = Theme.TrackPanelWidth;
            treePanel.style.flexShrink = 0f;
            treePanel.style.backgroundColor = Theme.PanelBackground;
            treePanel.style.borderRightWidth = 1f;
            treePanel.style.borderRightColor = Theme.Line;
            Add(treePanel);

            VisualElement treeHeader = new VisualElement();
            treeHeader.style.flexDirection = FlexDirection.Row;
            treeHeader.style.alignItems = Align.Center;
            treeHeader.style.height = 24f;
            treeHeader.style.flexShrink = 0f;
            treeHeader.style.borderBottomWidth = 1f;
            treeHeader.style.borderBottomColor = Theme.Line;
            treePanel.Add(treeHeader);

            _treeHeaderLabel = new Label("Elements");
            _treeHeaderLabel.style.color = Theme.TextDim;
            _treeHeaderLabel.style.fontSize = 11f;
            _treeHeaderLabel.style.marginLeft = 8f;
            _treeHeaderLabel.style.flexGrow = 1f;
            treeHeader.Add(_treeHeaderLabel);

            _addTrackButton = new Button(OnAddTrackClicked);
            _addTrackButton.text = "+ Track";
            _addTrackButton.tooltip = "Add a track animating the selected element";
            _addTrackButton.style.height = 18f;
            _addTrackButton.style.fontSize = 10f;
            _addTrackButton.style.marginRight = 4f;
            _addTrackButton.SetEnabled(false);
            treeHeader.Add(_addTrackButton);

            _treeScroll = new ScrollView();
            _treeScroll.style.flexGrow = 1f;
            treePanel.Add(_treeScroll);

            _treeHost = new VisualElement();
            _treeScroll.Add(_treeHost);

            BuildRecordPanel(treePanel);

            _stage = new VisualElement();
            _stage.style.flexGrow = 1f;
            _stage.style.backgroundColor = Theme.Background;
            _stage.style.overflow = Overflow.Hidden;
            Add(_stage);
            _stage.RegisterCallback<WheelEvent>(OnStageWheel, TrickleDown.TrickleDown);
            _stage.RegisterCallback<PointerDownEvent>(OnStagePointerDown, TrickleDown.TrickleDown);
            _stage.RegisterCallback<PointerMoveEvent>(OnStagePointerMove, TrickleDown.TrickleDown);
            _stage.RegisterCallback<PointerUpEvent>(OnStagePointerUp, TrickleDown.TrickleDown);

            _stageContent = new VisualElement();
            _stageContent.style.position = Position.Absolute;
            _stageContent.style.left = 0f;
            _stageContent.style.top = 0f;
            _stageContent.style.right = 0f;
            _stageContent.style.bottom = 0f;
            _stage.Add(_stageContent);

            _selectionOutline = new VisualElement();
            _selectionOutline.style.position = Position.Absolute;
            _selectionOutline.style.borderLeftWidth = 1.5f;
            _selectionOutline.style.borderRightWidth = 1.5f;
            _selectionOutline.style.borderTopWidth = 1.5f;
            _selectionOutline.style.borderBottomWidth = 1.5f;
            _selectionOutline.style.borderLeftColor = Theme.Playhead;
            _selectionOutline.style.borderRightColor = Theme.Playhead;
            _selectionOutline.style.borderTopColor = Theme.Playhead;
            _selectionOutline.style.borderBottomColor = Theme.Playhead;
            _selectionOutline.style.display = DisplayStyle.None;
            _selectionOutline.pickingMode = PickingMode.Ignore;
            _stage.Add(_selectionOutline);

            VisualElement toolBar = new VisualElement();
            _toolBar = toolBar;
            toolBar.style.position = Position.Absolute;
            toolBar.style.left = 8f;
            toolBar.style.top = 8f;
            toolBar.style.flexDirection = FlexDirection.Row;
            toolBar.style.backgroundColor = Theme.PanelBackground;
            toolBar.style.borderLeftWidth = 1f;
            toolBar.style.borderRightWidth = 1f;
            toolBar.style.borderTopWidth = 1f;
            toolBar.style.borderBottomWidth = 1f;
            toolBar.style.borderLeftColor = Theme.Line;
            toolBar.style.borderRightColor = Theme.Line;
            toolBar.style.borderTopColor = Theme.Line;
            toolBar.style.borderBottomColor = Theme.Line;
            _stage.Add(toolBar);
            AddToolButton(toolBar, "Move", StageTool.Move, "Drag moves the element (W)");
            AddToolButton(toolBar, "Scale", StageTool.Scale, "Drag scales: x right, y down, Shift uniform (E)");
            AddToolButton(toolBar, "Rotate", StageTool.Rotate, "Drag left-right rotates (R)");
            SetTool(StageTool.Move);

            focusable = true;
            RegisterCallback<KeyDownEvent>(evt =>
            {
                if (evt.keyCode == KeyCode.W)
                {
                    SetTool(StageTool.Move);
                }
                else if (evt.keyCode == KeyCode.E)
                {
                    SetTool(StageTool.Scale);
                }
                else if (evt.keyCode == KeyCode.R)
                {
                    SetTool(StageTool.Rotate);
                }
            });

            _emptyHint = new Label("Assign a UXML asset (or a UIDocument) in the toolbar to see and animate its elements here");
            _emptyHint.style.position = Position.Absolute;
            _emptyHint.style.left = 12f;
            _emptyHint.style.bottom = 8f;
            _emptyHint.style.color = Theme.TextDim;
            _emptyHint.style.fontSize = 12f;
            _emptyHint.pickingMode = PickingMode.Ignore;
            _stage.Add(_emptyHint);
        }

        public void SetAsset(VisualTreeAsset asset)
        {
            _asset = asset;
            _selectedElement = null;
            _selectedTreeRow = null;
            _addTrackButton.SetEnabled(false);
            _selectionOutline.style.display = DisplayStyle.None;
            _stageContent.Clear();
            _treeHost.Clear();
            _treeRows.Clear();
            _instanceRoot = null;
            _zoom = 1f;
            _panOffset = Vector2.zero;
            ApplyStageTransform();
            if (_asset == null)
            {
                _treeHeaderLabel.text = "Elements";
                UpdateHint();
                return;
            }
            TemplateContainer instance = _asset.Instantiate();
            instance.style.flexGrow = 1f;
            _instanceRoot = instance;
            _stageContent.Add(instance);
            RebuildTree();
            UpdateHint();
        }

        void AddToolButton(VisualElement bar, string text, StageTool tool, string tip)
        {
            Button button = new Button(() => SetTool(tool));
            button.text = text;
            button.tooltip = tip;
            button.style.height = 20f;
            button.style.fontSize = 10f;
            _toolButtons.Add(button);
            bar.Add(button);
        }

        public void SetTool(StageTool tool)
        {
            _tool = tool;
            for (int i = 0; i < _toolButtons.Count; i++)
            {
                bool active = i == (int)tool;
                _toolButtons[i].style.backgroundColor = active ? Theme.TrackSelected : Theme.PanelBackground;
                _toolButtons[i].style.color = active ? Theme.Text : Theme.TextDim;
            }
        }

        void UpdateHint()
        {
            if (_asset == null)
            {
                _emptyHint.text = "Assign a UXML asset (or a UIDocument) in the toolbar to see and animate its elements here";
                _emptyHint.style.display = DisplayStyle.Flex;
                return;
            }
            if (_recording)
            {
                _emptyHint.text = "REC: drag a named element to record translate keys at the playhead";
                _emptyHint.style.display = DisplayStyle.Flex;
                _emptyHint.style.color = Theme.Playhead;
            }
            else
            {
                _emptyHint.style.display = DisplayStyle.None;
                _emptyHint.style.color = Theme.TextDim;
            }
        }

        void RebuildTree()
        {
            _treeHost.Clear();
            _treeRows.Clear();
            int count = 0;
            if (_instanceRoot != null)
            {
                count = AddTreeRowsRecursive(_instanceRoot, 0);
            }
            _treeHeaderLabel.text = "Elements (" + count + ")";
        }

        int AddTreeRowsRecursive(VisualElement element, int depth)
        {
            int count = 1;
            AddTreeRow(element, depth);
            for (int i = 0; i < element.childCount; i++)
            {
                count += AddTreeRowsRecursive(element[i], depth + 1);
            }
            return count;
        }

        void AddTreeRow(VisualElement element, int depth)
        {
            VisualElement row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;
            row.style.height = 20f;
            row.style.flexShrink = 0f;
            row.style.paddingLeft = 6f + depth * 12f;
            _treeHost.Add(row);
            _treeRows[element] = row;

            bool named = !string.IsNullOrEmpty(element.name);
            VisualElement dot = new VisualElement();
            dot.style.width = 6f;
            dot.style.height = 6f;
            dot.style.backgroundColor = named ? Theme.Key : Theme.TickMinor;
            dot.style.borderTopLeftRadius = 3f;
            dot.style.borderTopRightRadius = 3f;
            dot.style.borderBottomLeftRadius = 3f;
            dot.style.borderBottomRightRadius = 3f;
            row.Add(dot);

            Label label = new Label(named ? element.name : "(" + element.GetType().Name + ")");
            label.style.fontSize = 11f;
            label.style.color = named ? Theme.Text : Theme.TextDim;
            label.style.marginLeft = 6f;
            label.style.overflow = Overflow.Hidden;
            label.style.whiteSpace = WhiteSpace.NoWrap;
            row.Add(label);

            row.RegisterCallback<PointerDownEvent>(evt =>
            {
                if (evt.button == 0)
                {
                    SelectElement(element);
                    evt.StopPropagation();
                }
            });
        }

        void BuildRecordPanel(VisualElement treePanel)
        {
            _recordPanel = new VisualElement();
            _recordPanel.style.flexShrink = 0f;
            _recordPanel.style.borderTopWidth = 1f;
            _recordPanel.style.borderTopColor = Theme.Line;
            _recordPanel.style.paddingTop = 4f;
            _recordPanel.style.paddingBottom = 6f;
            _recordPanel.style.display = DisplayStyle.None;
            treePanel.Add(_recordPanel);

            Label header = new Label("Record on selected");
            header.style.fontSize = 10f;
            header.style.color = Theme.Playhead;
            header.style.marginLeft = 8f;
            header.style.marginBottom = 3f;
            _recordPanel.Add(header);

            _recTx = AddRecordFloatRow("move x", v => Vec(VectorTrackProperty.Translate, _recTx, _recTy));
            _recTy = AddRecordFloatRow("move y", v => Vec(VectorTrackProperty.Translate, _recTx, _recTy));
            _recSx = AddRecordFloatRow("scale x", v => Vec(VectorTrackProperty.Scale, _recSx, _recSy));
            _recSy = AddRecordFloatRow("scale y", v => Vec(VectorTrackProperty.Scale, _recSx, _recSy));
            _recRotate = AddRecordFloatRow("rotate", v => Flt(FloatTrackProperty.Rotation, v));
            _recOpacity = AddRecordFloatRow("opacity", v => Flt(FloatTrackProperty.Opacity, v));
            _recBackground = AddRecordColorRow("bg color", c => Col(ColorTrackProperty.BackgroundColor, c));
            _recTextColor = AddRecordColorRow("text", c => Col(ColorTrackProperty.TextColor, c));
        }

        void Vec(VectorTrackProperty property, FloatField xField, FloatField yField)
        {
            if (_refreshingRecordValues || _selectedElement == null || string.IsNullOrEmpty(_selectedElement.name))
            {
                return;
            }
            if (VectorRecorded != null)
            {
                VectorRecorded(_selectedElement.name, property, new Vector2(xField.value, yField.value));
            }
        }

        void Flt(FloatTrackProperty property, float value)
        {
            if (_refreshingRecordValues || _selectedElement == null || string.IsNullOrEmpty(_selectedElement.name))
            {
                return;
            }
            if (FloatRecorded != null)
            {
                FloatRecorded(_selectedElement.name, property, value);
            }
        }

        void Col(ColorTrackProperty property, Color value)
        {
            if (_refreshingRecordValues || _selectedElement == null || string.IsNullOrEmpty(_selectedElement.name))
            {
                return;
            }
            if (ColorRecorded != null)
            {
                ColorRecorded(_selectedElement.name, property, value);
            }
        }

        FloatField AddRecordFloatRow(string label, Action<float> onChanged)
        {
            Label labelElement;
            VisualElement row = MakeRecordRow(label, out labelElement);
            FloatField field = new FloatField();
            field.style.flexGrow = 1f;
            field.style.height = 15f;
            field.style.marginRight = 6f;
            field.RegisterValueChangedCallback(evt => onChanged(evt.newValue));
            row.Add(field);
            MakeLabelDraggable(labelElement, field);
            return field;
        }

        void MakeLabelDraggable(Label labelElement, FloatField field)
        {
            FieldMouseDragger<float> dragger = new FieldMouseDragger<float>(field);
            dragger.SetDragZone(labelElement);
            labelElement.AddToClassList(BaseField<float>.labelDraggerVariantUssClassName);
            labelElement.RegisterCallback<PointerDownEvent>(evt =>
            {
                if (evt.button == 0 && RecordStrokeStarted != null)
                {
                    RecordStrokeStarted();
                }
            });
            labelElement.RegisterCallback<PointerUpEvent>(evt =>
            {
                if (RecordStrokeEnded != null)
                {
                    RecordStrokeEnded();
                }
            });
        }

        UnityEditor.UIElements.ColorField AddRecordColorRow(string label, Action<Color> onChanged)
        {
            Label unused;
            VisualElement row = MakeRecordRow(label, out unused);
            UnityEditor.UIElements.ColorField field = new UnityEditor.UIElements.ColorField();
            field.style.flexGrow = 1f;
            field.style.height = 15f;
            field.style.marginRight = 6f;
            field.RegisterValueChangedCallback(evt => onChanged(evt.newValue));
            row.Add(field);
            return field;
        }

        VisualElement MakeRecordRow(string label, out Label labelElement)
        {
            VisualElement row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;
            row.style.height = 18f;
            row.style.flexShrink = 0f;
            _recordPanel.Add(row);
            Label text = new Label(label);
            text.style.fontSize = 10f;
            text.style.color = Theme.TextDim;
            text.style.width = 52f;
            text.style.marginLeft = 8f;
            text.tooltip = "Drag left-right to change the value";
            row.Add(text);
            labelElement = text;
            return row;
        }

        void UpdateRecordPanelVisibility()
        {
            bool show = _recording && _selectedElement != null && !string.IsNullOrEmpty(_selectedElement.name);
            _recordPanel.style.display = show ? DisplayStyle.Flex : DisplayStyle.None;
            if (show)
            {
                RefreshRecordValues();
            }
        }

        public void RefreshRecordValues()
        {
            if (_selectedElement == null || _recordPanel.style.display.value == DisplayStyle.None)
            {
                return;
            }
            _refreshingRecordValues = true;
            Vector3 translate = _selectedElement.resolvedStyle.translate;
            _recTx.SetValueWithoutNotify(translate.x);
            _recTy.SetValueWithoutNotify(translate.y);
            Vector3 scale = _selectedElement.resolvedStyle.scale.value;
            _recSx.SetValueWithoutNotify(scale.x);
            _recSy.SetValueWithoutNotify(scale.y);
            _recRotate.SetValueWithoutNotify(_selectedElement.resolvedStyle.rotate.angle.value);
            _recOpacity.SetValueWithoutNotify(_selectedElement.resolvedStyle.opacity);
            _recBackground.SetValueWithoutNotify(_selectedElement.resolvedStyle.backgroundColor);
            _recTextColor.SetValueWithoutNotify(_selectedElement.resolvedStyle.color);
            _refreshingRecordValues = false;
        }

        public void SelectElement(VisualElement element)
        {
            _selectedElement = element;
            if (_selectedTreeRow != null)
            {
                _selectedTreeRow.style.backgroundColor = new Color(0f, 0f, 0f, 0f);
            }
            VisualElement row;
            if (element != null && _treeRows.TryGetValue(element, out row))
            {
                row.style.backgroundColor = Theme.TrackSelected;
                _selectedTreeRow = row;
            }
            else
            {
                _selectedTreeRow = null;
            }
            _addTrackButton.SetEnabled(element != null && !string.IsNullOrEmpty(element.name));
            RefreshSelectionOutline();
            UpdateRecordPanelVisibility();
            if (ElementSelected != null)
            {
                ElementSelected(element);
            }
        }

        public void RefreshSelectionOutline()
        {
            if (_selectedElement == null || _selectedElement.panel == null)
            {
                _selectionOutline.style.display = DisplayStyle.None;
                return;
            }
            Rect bound = _selectedElement.worldBound;
            Vector2 topLeft = _stage.WorldToLocal(new Vector2(bound.x, bound.y));
            Vector2 bottomRight = _stage.WorldToLocal(new Vector2(bound.x + bound.width, bound.y + bound.height));
            _selectionOutline.style.display = DisplayStyle.Flex;
            _selectionOutline.style.left = topLeft.x - 2f;
            _selectionOutline.style.top = topLeft.y - 2f;
            _selectionOutline.style.width = bottomRight.x - topLeft.x + 4f;
            _selectionOutline.style.height = bottomRight.y - topLeft.y + 4f;
        }

        void OnAddTrackClicked()
        {
            if (_selectedElement == null || string.IsNullOrEmpty(_selectedElement.name))
            {
                return;
            }
            if (AddTrackRequested != null)
            {
                AddTrackRequested(_selectedElement.name);
            }
        }

        void ApplyStageTransform()
        {
            _stageContent.style.translate = new Translate(_panOffset.x, _panOffset.y);
            _stageContent.style.scale = new Scale(new Vector3(_zoom, _zoom, 1f));
        }

        void OnStageWheel(WheelEvent evt)
        {
            if (evt.ctrlKey)
            {
                float factor = evt.delta.y < 0f ? 1.12f : 1f / 1.12f;
                _zoom = Mathf.Clamp(_zoom * factor, 0.25f, 3f);
            }
            else
            {
                _panOffset.y -= evt.delta.y * 14f;
            }
            ApplyStageTransform();
            RefreshSelectionOutline();
            evt.StopPropagation();
        }

        static bool IsInside(VisualElement element, VisualElement container)
        {
            while (element != null)
            {
                if (element == container)
                {
                    return true;
                }
                element = element.parent;
            }
            return false;
        }

        void OnStagePointerDown(PointerDownEvent evt)
        {
            if (IsInside(evt.target as VisualElement, _toolBar))
            {
                return;
            }
            if (evt.button == 2)
            {
                _panPointerId = evt.pointerId;
                _panLast = new Vector2(evt.position.x, evt.position.y);
                _stage.CapturePointer(evt.pointerId);
                return;
            }
            if (evt.button != 0 || _instanceRoot == null)
            {
                return;
            }
            VisualElement hit = evt.target as VisualElement;
            if (hit == null || hit == _stage || hit == _stageContent)
            {
                SelectElement(null);
                evt.StopPropagation();
                return;
            }
            VisualElement candidate = hit;
            while (candidate != null && candidate != _stageContent && !_treeRows.ContainsKey(candidate))
            {
                candidate = candidate.parent;
            }
            if (candidate == null || candidate == _stageContent)
            {
                evt.StopPropagation();
                return;
            }
            SelectElement(candidate);
            if (_recording)
            {
                if (!string.IsNullOrEmpty(candidate.name))
                {
                    _draggedElement = candidate;
                    _dragPointerId = evt.pointerId;
                    _dragStartPointer = new Vector2(evt.position.x, evt.position.y);
                    Translate current = candidate.style.translate.value;
                    _dragStartTranslate = new Vector2(current.x.value, current.y.value);
                    Vector3 currentScale = candidate.resolvedStyle.scale.value;
                    _dragStartScale = new Vector2(currentScale.x, currentScale.y);
                    _dragStartRotate = candidate.resolvedStyle.rotate.angle.value;
                    _stage.CapturePointer(evt.pointerId);
                }
                else
                {
                    _emptyHint.text = "(" + candidate.GetType().Name + ") has no name \u2014 name it in UXML to record keys on it";
                    _emptyHint.style.display = DisplayStyle.Flex;
                    _emptyHint.style.color = Theme.Playhead;
                }
            }
            evt.StopPropagation();
        }

        void OnStagePointerMove(PointerMoveEvent evt)
        {
            if (_panPointerId == evt.pointerId && _stage.HasPointerCapture(evt.pointerId))
            {
                Vector2 now = new Vector2(evt.position.x, evt.position.y);
                _panOffset.x += now.x - _panLast.x;
                _panOffset.y += now.y - _panLast.y;
                _panLast = now;
                ApplyStageTransform();
                RefreshSelectionOutline();
                return;
            }
            if (_draggedElement == null || _dragPointerId != evt.pointerId || !_stage.HasPointerCapture(evt.pointerId))
            {
                return;
            }
            Vector2 pointer = new Vector2(evt.position.x, evt.position.y);
            Vector2 delta = (pointer - _dragStartPointer) / Mathf.Max(0.01f, _zoom);
            if (_tool == StageTool.Move)
            {
                Vector2 value = _dragStartTranslate + delta;
                _draggedElement.style.translate = new Translate(value.x, value.y);
            }
            else if (_tool == StageTool.Scale)
            {
                float sx = _dragStartScale.x + delta.x * 0.01f;
                float sy = evt.shiftKey ? _dragStartScale.y + delta.x * 0.01f : _dragStartScale.y + delta.y * 0.01f;
                _draggedElement.style.scale = new Scale(new Vector3(sx, sy, 1f));
            }
            else
            {
                float angle = _dragStartRotate + delta.x * 0.5f;
                _draggedElement.style.rotate = new Rotate(new Angle(angle, AngleUnit.Degree));
            }
            RefreshSelectionOutline();
            RefreshRecordValues();
        }

        void OnStagePointerUp(PointerUpEvent evt)
        {
            if (_panPointerId == evt.pointerId)
            {
                _stage.ReleasePointer(evt.pointerId);
                _panPointerId = -1;
                return;
            }
            if (_draggedElement == null || _dragPointerId != evt.pointerId)
            {
                return;
            }
            _stage.ReleasePointer(evt.pointerId);
            VisualElement dragged = _draggedElement;
            _draggedElement = null;
            _dragPointerId = -1;
            if (_tool == StageTool.Move)
            {
                Translate final = dragged.style.translate.value;
                if (VectorRecorded != null)
                {
                    VectorRecorded(dragged.name, VectorTrackProperty.Translate, new Vector2(final.x.value, final.y.value));
                }
            }
            else if (_tool == StageTool.Scale)
            {
                Vector3 final = dragged.resolvedStyle.scale.value;
                if (VectorRecorded != null)
                {
                    VectorRecorded(dragged.name, VectorTrackProperty.Scale, new Vector2(final.x, final.y));
                }
            }
            else
            {
                float final = dragged.resolvedStyle.rotate.angle.value;
                if (FloatRecorded != null)
                {
                    FloatRecorded(dragged.name, FloatTrackProperty.Rotation, final);
                }
            }
            RefreshRecordValues();
        }
    }
}
