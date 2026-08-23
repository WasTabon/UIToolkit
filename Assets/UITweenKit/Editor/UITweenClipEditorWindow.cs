using System;
using System.Globalization;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace UITweenKit.Editor
{
    public sealed class UITweenClipEditorWindow : EditorWindow
    {
        [SerializeField] UITweenClip _clip;
        [SerializeField] UIDocument _previewDocument;
        [SerializeField] string _previewRootName = "";
        [SerializeField] VisualTreeAsset _viewportAsset;

        UITweenClipTimelineView _timeline;
        ObjectField _clipField;
        FloatField _durationField;
        IntegerField _frameRateField;
        Label _playheadLabel;
        ToolbarToggle _previewToggle;
        ObjectField _documentField;
        TextField _rootField;
        ToolbarButton _playButton;
        Label _previewStatus;
        readonly UITweenClipPreview _preview = new UITweenClipPreview();
        UITweenClipViewport _viewport;
        ObjectField _viewportAssetField;
        ToolbarToggle _recordToggle;
        UITweenClipBinding _viewportBinding;
        bool _editorPlaying;
        double _lastTickTime;

        [MenuItem("Window/UI Tween Kit/Clip Editor")]
        public static void ShowWindow()
        {
            GetConfiguredWindow();
        }

        public static void Open(UITweenClip clip)
        {
            UITweenClipEditorWindow window = GetConfiguredWindow();
            window.SetClip(clip);
        }

        static UITweenClipEditorWindow GetConfiguredWindow()
        {
            UITweenClipEditorWindow window = GetWindow<UITweenClipEditorWindow>();
            window.titleContent = new GUIContent("UI Tween Clip");
            window.minSize = new Vector2(720f, 280f);
            window.Show();
            return window;
        }

        void OnEnable()
        {
            Undo.undoRedoPerformed += OnUndoRedo;
            EditorApplication.update += OnEditorTick;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        void OnDisable()
        {
            StopPreview();
            Undo.undoRedoPerformed -= OnUndoRedo;
            EditorApplication.update -= OnEditorTick;
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
        }

        public void CreateGUI()
        {
            VisualElement root = rootVisualElement;

            Toolbar toolbar = new Toolbar();
            root.Add(toolbar);

            ToolbarButton newClip = new ToolbarButton(CreateNewClip);
            newClip.text = "New";
            newClip.tooltip = "Create a new UI Tween Clip asset";
            toolbar.Add(newClip);

            _clipField = new ObjectField();
            _clipField.objectType = typeof(UITweenClip);
            _clipField.style.width = 210f;
            _clipField.RegisterValueChangedCallback(OnClipFieldChanged);
            toolbar.Add(_clipField);

            ToolbarButton templates = new ToolbarButton(ShowTemplatesMenu);
            templates.text = "Templates";
            templates.tooltip = "Add a ready-made animation to this clip";
            toolbar.Add(templates);

            toolbar.Add(MakeToolbarLabel("Duration"));
            _durationField = new FloatField();
            _durationField.style.width = 56f;
            _durationField.RegisterValueChangedCallback(OnDurationChanged);
            toolbar.Add(_durationField);

            ToolbarButton fit = new ToolbarButton(FitDuration);
            fit.text = "Fit";
            fit.tooltip = "Set duration to the last key time";
            toolbar.Add(fit);

            toolbar.Add(MakeToolbarLabel("FPS"));
            _frameRateField = new IntegerField();
            _frameRateField.style.width = 42f;
            _frameRateField.tooltip = "Editor snapping hint, does not affect playback";
            _frameRateField.RegisterValueChangedCallback(OnFrameRateChanged);
            toolbar.Add(_frameRateField);

            VisualElement spacer = new VisualElement();
            spacer.style.flexGrow = 1f;
            toolbar.Add(spacer);

            _playheadLabel = MakeToolbarLabel("0.000s");
            _playheadLabel.style.marginRight = 8f;
            toolbar.Add(_playheadLabel);

            Toolbar previewBar = new Toolbar();
            root.Add(previewBar);

            _previewToggle = new ToolbarToggle();
            _previewToggle.text = "Live Preview";
            _previewToggle.tooltip = "Drive the scene's UIDocument from the timeline. Styles are restored when turned off";
            _previewToggle.RegisterValueChangedCallback(evt =>
            {
                if (evt.newValue)
                {
                    StartPreview();
                }
                else
                {
                    StopPreview();
                }
            });
            previewBar.Add(_previewToggle);

            _documentField = new ObjectField();
            _documentField.objectType = typeof(UIDocument);
            _documentField.style.width = 200f;
            _documentField.tooltip = "Scene UIDocument to preview on";
            _documentField.SetValueWithoutNotify(_previewDocument);
            _documentField.RegisterValueChangedCallback(evt =>
            {
                _previewDocument = evt.newValue as UIDocument;
                if (_preview.Active)
                {
                    StartPreview();
                }
                if (_viewportAsset == null)
                {
                    RebuildViewportInstance();
                }
            });
            previewBar.Add(_documentField);

            previewBar.Add(MakeToolbarLabel("Root"));
            _rootField = new TextField();
            _rootField.style.width = 90f;
            _rootField.tooltip = "Optional named element inside the document, same as UITweenPlayer's Root Name";
            _rootField.SetValueWithoutNotify(_previewRootName);
            _rootField.RegisterValueChangedCallback(evt =>
            {
                _previewRootName = evt.newValue;
                if (_preview.Active)
                {
                    StartPreview();
                }
            });
            previewBar.Add(_rootField);

            _playButton = new ToolbarButton(TogglePlayback);
            _playButton.text = "▶";
            _playButton.tooltip = "Play the clip in the editor without entering Play mode";
            previewBar.Add(_playButton);

            _previewStatus = MakeToolbarLabel("");
            _previewStatus.style.color = Theme.TextDim;
            previewBar.Add(_previewStatus);

            Toolbar viewportBar = new Toolbar();
            root.Add(viewportBar);

            viewportBar.Add(MakeToolbarLabel("Stage"));
            _viewportAssetField = new ObjectField();
            _viewportAssetField.objectType = typeof(VisualTreeAsset);
            _viewportAssetField.style.width = 200f;
            _viewportAssetField.tooltip = "UXML asset shown in the stage below";
            _viewportAssetField.SetValueWithoutNotify(_viewportAsset);
            _viewportAssetField.RegisterValueChangedCallback(evt =>
            {
                _viewportAsset = evt.newValue as VisualTreeAsset;
                RebuildViewportInstance();
            });
            viewportBar.Add(_viewportAssetField);

            _recordToggle = new ToolbarToggle();
            _recordToggle.text = "● REC";
            _recordToggle.tooltip = "Record mode: dragging an element in the stage writes translate keys at the playhead";
            _recordToggle.RegisterValueChangedCallback(evt =>
            {
                if (_viewport != null)
                {
                    _viewport.Recording = evt.newValue;
                }
            });
            viewportBar.Add(_recordToggle);

            _viewport = new UITweenClipViewport();
            _viewport.AddTrackRequested += OnViewportAddTrack;
            _viewport.TranslateRecorded += OnViewportTranslateRecorded;
            _viewport.FloatRecorded += OnViewportFloatRecorded;
            _viewport.VectorRecorded += OnViewportVectorRecorded;
            _viewport.ColorRecorded += OnViewportColorRecorded;
            _viewport.RecordStrokeStarted += OnRecordStrokeStarted;
            _viewport.RecordStrokeEnded += OnRecordStrokeEnded;
            root.Add(_viewport);

            _timeline = new UITweenClipTimelineView();
            _timeline.PlayheadChanged += OnPlayheadChanged;
            _timeline.ClipMutated += OnClipMutated;
            root.Add(_timeline);

            RebuildViewportInstance();
            SetClip(_clip);
        }

        void OnSelectionChange()
        {
            UITweenClip selected = Selection.activeObject as UITweenClip;
            if (selected != null)
            {
                SetClip(selected);
            }
        }

        public void SetClip(UITweenClip clip)
        {
            bool changed = !ReferenceEquals(_clip, clip);
            _clip = clip;
            if (_timeline == null)
            {
                return;
            }
            if (changed)
            {
                StopPreview();
            }
            else if (_preview.Active)
            {
                _preview.Rebind();
                _preview.Sample(_timeline.PlayheadTime);
            }
            bool hasClip = clip != null;
            _clipField.SetValueWithoutNotify(clip);
            _durationField.SetEnabled(hasClip);
            _frameRateField.SetEnabled(hasClip);
            _durationField.SetValueWithoutNotify(hasClip ? clip.duration : 0f);
            _frameRateField.SetValueWithoutNotify(hasClip ? clip.frameRate : 0);
            _timeline.SetClip(clip);
            RebindViewport();
            SampleViewport(_timeline.PlayheadTime);
        }

        void OnUndoRedo()
        {
            SetClip(_clip);
        }

        void OnClipFieldChanged(ChangeEvent<Object> evt)
        {
            SetClip(evt.newValue as UITweenClip);
        }

        void OnDurationChanged(ChangeEvent<float> evt)
        {
            if (_clip == null)
            {
                return;
            }
            Undo.RecordObject(_clip, "Edit Clip Duration");
            _clip.duration = Mathf.Max(0f, evt.newValue);
            EditorUtility.SetDirty(_clip);
            _durationField.SetValueWithoutNotify(_clip.duration);
            _timeline.RefreshView();
            OnClipMutated();
        }

        void OnFrameRateChanged(ChangeEvent<int> evt)
        {
            if (_clip == null)
            {
                return;
            }
            Undo.RecordObject(_clip, "Edit Clip Frame Rate");
            _clip.frameRate = Mathf.Clamp(evt.newValue, 1, 240);
            EditorUtility.SetDirty(_clip);
            _frameRateField.SetValueWithoutNotify(_clip.frameRate);
            _timeline.RefreshView();
            OnClipMutated();
        }

        void FitDuration()
        {
            if (_clip == null)
            {
                return;
            }
            Undo.RecordObject(_clip, "Fit Clip Duration");
            _clip.duration = _clip.LastKeyTime;
            EditorUtility.SetDirty(_clip);
            _durationField.SetValueWithoutNotify(_clip.duration);
            _timeline.RefreshView();
            OnClipMutated();
        }

        void CreateNewClip()
        {
            string path = EditorUtility.SaveFilePanelInProject("New UI Tween Clip", "UITweenClip", "asset", "");
            if (string.IsNullOrEmpty(path))
            {
                return;
            }
            UITweenClip clip = ScriptableObject.CreateInstance<UITweenClip>();
            AssetDatabase.CreateAsset(clip, path);
            AssetDatabase.SaveAssets();
            SetClip(clip);
            Selection.activeObject = clip;
        }

        void ShowTemplatesMenu()
        {
            if (_clip == null)
            {
                return;
            }
            GenericMenu menu = new GenericMenu();
            menu.AddItem(new GUIContent("Fade In"), false, () => ApplyTemplate(ClipTemplate.FadeIn));
            menu.AddItem(new GUIContent("Fade Out"), false, () => ApplyTemplate(ClipTemplate.FadeOut));
            menu.AddItem(new GUIContent("Slide In From Top"), false, () => ApplyTemplate(ClipTemplate.SlideInFromTop));
            menu.AddItem(new GUIContent("Slide In From Bottom"), false, () => ApplyTemplate(ClipTemplate.SlideInFromBottom));
            menu.AddItem(new GUIContent("Pop In"), false, () => ApplyTemplate(ClipTemplate.PopIn));
            menu.AddItem(new GUIContent("Pulse"), false, () => ApplyTemplate(ClipTemplate.Pulse));
            menu.ShowAsContext();
        }

        void ApplyTemplate(ClipTemplate template)
        {
            Undo.RecordObject(_clip, "Apply Template");
            string target = UITweenClipEditing.InferDefaultTarget(_clip);
            UITweenClipTemplates.Apply(_clip, template, target);
            EditorUtility.SetDirty(_clip);
            _durationField.SetValueWithoutNotify(_clip.duration);
            _timeline.SetClip(_clip);
            OnClipMutated();
        }

        void OnPlayheadChanged(float time)
        {
            _playheadLabel.text = time.ToString("0.000", CultureInfo.InvariantCulture) + "s";
            if (_preview.Active)
            {
                _preview.Sample(time);
            }
            SampleViewport(time);
        }

        void OnClipMutated()
        {
            if (_preview.Active)
            {
                _preview.Rebind();
                _preview.Sample(_timeline.PlayheadTime);
            }
            RebindViewport();
            SampleViewport(_timeline != null ? _timeline.PlayheadTime : 0f);
        }

        void RebuildViewportInstance()
        {
            if (_viewport == null)
            {
                return;
            }
            VisualTreeAsset asset = _viewportAsset;
            if (asset == null && _previewDocument != null)
            {
                asset = _previewDocument.visualTreeAsset;
                _viewportAssetField.SetValueWithoutNotify(asset);
            }
            _viewport.SetAsset(asset);
            RebindViewport();
            SampleViewport(_timeline != null ? _timeline.PlayheadTime : 0f);
        }

        void RebindViewport()
        {
            if (_viewport == null || _viewport.InstanceRoot == null || _clip == null)
            {
                _viewportBinding = null;
                return;
            }
            _viewportBinding = _clip.CreateBinding(_viewport.InstanceRoot);
        }

        void SampleViewport(float time)
        {
            if (_viewportBinding == null)
            {
                return;
            }
            _viewportBinding.Sample(time);
            _viewport.RefreshSelectionOutline();
            _viewport.RefreshRecordValues();
        }

        void OnViewportAddTrack(string elementName)
        {
            if (_clip == null)
            {
                return;
            }
            GenericMenu menu = new GenericMenu();
            foreach (FloatTrackProperty property in Enum.GetValues(typeof(FloatTrackProperty)))
            {
                FloatTrackProperty captured = property;
                menu.AddItem(new GUIContent("Float/" + captured), false, () => AddViewportTrack(elementName, 0, (int)captured));
            }
            foreach (ColorTrackProperty property in Enum.GetValues(typeof(ColorTrackProperty)))
            {
                ColorTrackProperty captured = property;
                menu.AddItem(new GUIContent("Color/" + captured), false, () => AddViewportTrack(elementName, 1, (int)captured));
            }
            foreach (VectorTrackProperty property in Enum.GetValues(typeof(VectorTrackProperty)))
            {
                VectorTrackProperty captured = property;
                menu.AddItem(new GUIContent("Vector/" + captured), false, () => AddViewportTrack(elementName, 2, (int)captured));
            }
            menu.ShowAsContext();
        }

        void AddViewportTrack(string elementName, int kind, int property)
        {
            Undo.RecordObject(_clip, "Add Track");
            if (kind == 0)
            {
                FloatTrack track = new FloatTrack();
                track.bindMode = BindMode.ByName;
                track.targetName = elementName;
                track.property = (FloatTrackProperty)property;
                _clip.floatTracks.Add(track);
            }
            else if (kind == 1)
            {
                ColorTrack track = new ColorTrack();
                track.bindMode = BindMode.ByName;
                track.targetName = elementName;
                track.property = (ColorTrackProperty)property;
                _clip.colorTracks.Add(track);
            }
            else
            {
                VectorTrack track = new VectorTrack();
                track.bindMode = BindMode.ByName;
                track.targetName = elementName;
                track.property = (VectorTrackProperty)property;
                _clip.vectorTracks.Add(track);
            }
            EditorUtility.SetDirty(_clip);
            _timeline.RefreshStructure();
            OnClipMutated();
        }

        void OnViewportTranslateRecorded(string elementName, Vector2 value)
        {
            OnViewportVectorRecorded(elementName, VectorTrackProperty.Translate, value);
        }

        void OnViewportVectorRecorded(string elementName, VectorTrackProperty property, Vector2 value)
        {
            if (_clip == null || string.IsNullOrEmpty(elementName))
            {
                return;
            }
            if (!_recordStroke) Undo.RecordObject(_clip, "Record Key");
            UITweenClipEditing.RecordVectorKey(_clip, elementName, property, _timeline.PlayheadTime, value, _clip.frameRate);
            FinishRecording();
        }

        void OnViewportFloatRecorded(string elementName, FloatTrackProperty property, float value)
        {
            if (_clip == null || string.IsNullOrEmpty(elementName))
            {
                return;
            }
            if (!_recordStroke) Undo.RecordObject(_clip, "Record Key");
            UITweenClipEditing.RecordFloatKey(_clip, elementName, property, _timeline.PlayheadTime, value, _clip.frameRate);
            FinishRecording();
        }

        void OnViewportColorRecorded(string elementName, ColorTrackProperty property, Color value)
        {
            if (_clip == null || string.IsNullOrEmpty(elementName))
            {
                return;
            }
            if (!_recordStroke) Undo.RecordObject(_clip, "Record Key");
            UITweenClipEditing.RecordColorKey(_clip, elementName, property, _timeline.PlayheadTime, value, _clip.frameRate);
            FinishRecording();
        }

        bool _recordStroke;

        void OnRecordStrokeStarted()
        {
            if (_clip == null)
            {
                return;
            }
            Undo.RecordObject(_clip, "Record Keys");
            _recordStroke = true;
        }

        void OnRecordStrokeEnded()
        {
            _recordStroke = false;
            if (_clip == null)
            {
                return;
            }
            EditorUtility.SetDirty(_clip);
            _timeline.RefreshStructure();
            OnClipMutated();
        }

        void FinishRecording()
        {
            EditorUtility.SetDirty(_clip);
            _durationField.SetValueWithoutNotify(_clip.duration);
            if (!_recordStroke)
            {
                _timeline.RefreshStructure();
            }
            OnClipMutated();
        }

        void StartPreview()
        {
            if (_clip == null)
            {
                _previewStatus.text = "select a clip first";
                _previewToggle.SetValueWithoutNotify(false);
                return;
            }
            if (_previewDocument == null)
            {
                AutoFindDocument();
                _documentField.SetValueWithoutNotify(_previewDocument);
                _rootField.SetValueWithoutNotify(_previewRootName);
            }
            if (_previewDocument == null)
            {
                _previewStatus.text = "assign a UIDocument from the scene";
                _previewToggle.SetValueWithoutNotify(false);
                return;
            }
            VisualElement root = _previewDocument.rootVisualElement;
            if (root == null)
            {
                _previewStatus.text = "document has no root, is its GameObject active?";
                _previewToggle.SetValueWithoutNotify(false);
                return;
            }
            if (root.childCount == 0)
            {
                _previewStatus.text = "document tree is empty in Edit mode — assign a Source Asset (UXML) to the UIDocument, e.g. Samples/PreviewStage/PreviewStage.uxml";
                _previewToggle.SetValueWithoutNotify(false);
                return;
            }
            string warning = "";
            if (!string.IsNullOrEmpty(_previewRootName))
            {
                VisualElement scoped = root.Q<VisualElement>(_previewRootName);
                if (scoped != null)
                {
                    root = scoped;
                }
                else
                {
                    warning = " · root \"" + _previewRootName + "\" not found, using document root";
                }
            }
            _preview.Begin(_clip, root);
            _previewToggle.SetValueWithoutNotify(true);
            _previewStatus.text = _preview.BoundTrackCount + "/" + _preview.TotalTrackCount + " tracks bound" + warning;
            _preview.Sample(_timeline.PlayheadTime);
        }

        void StopPreview()
        {
            _editorPlaying = false;
            if (_playButton != null)
            {
                _playButton.text = "▶";
                _playButton.SetEnabled(false);
            }
            if (_preview.Active)
            {
                _preview.End();
            }
            if (_previewToggle != null)
            {
                _previewToggle.SetValueWithoutNotify(false);
            }
            if (_previewStatus != null)
            {
                _previewStatus.text = "";
            }
        }

        void AutoFindDocument()
        {
            UITweenPlayer[] players = Object.FindObjectsByType<UITweenPlayer>(FindObjectsSortMode.None);
            for (int i = 0; i < players.Length; i++)
            {
                if (players[i].clip == _clip && players[i].document != null)
                {
                    _previewDocument = players[i].document;
                    _previewRootName = players[i].rootName;
                    return;
                }
            }
            UIDocument[] documents = Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None);
            if (documents.Length > 0)
            {
                _previewDocument = documents[0];
            }
        }

        void TogglePlayback()
        {
            if (!_preview.Active && _viewportBinding == null)
            {
                return;
            }
            _editorPlaying = !_editorPlaying;
            _playButton.text = _editorPlaying ? "■" : "▶";
            _lastTickTime = EditorApplication.timeSinceStartup;
        }

        void OnEditorTick()
        {
            bool hasTarget = _preview.Active || _viewportBinding != null;
            if (!_editorPlaying || !hasTarget || _clip == null || _timeline == null)
            {
                return;
            }
            double now = EditorApplication.timeSinceStartup;
            float dt = (float)(now - _lastTickTime);
            _lastTickTime = now;
            float duration = Mathf.Max(0.0001f, _clip.EffectiveDuration);
            float time = _timeline.PlayheadTime + dt;
            if (time > duration)
            {
                time -= duration * Mathf.Floor(time / duration);
            }
            _timeline.SetPlayheadTime(time);
        }

        void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.ExitingEditMode)
            {
                StopPreview();
            }
        }

        static Label MakeToolbarLabel(string text)
        {
            Label label = new Label(text);
            label.style.alignSelf = Align.Center;
            label.style.marginLeft = 6f;
            label.style.marginRight = 4f;
            label.style.fontSize = 11f;
            return label;
        }
    }
}
