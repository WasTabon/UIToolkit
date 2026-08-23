using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;

namespace UITweenKit.Editor
{
    [CustomEditor(typeof(UITweenClip))]
    public sealed class UITweenClipAssetEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            if (GUILayout.Button("Open in Clip Editor", GUILayout.Height(26f)))
            {
                UITweenClipEditorWindow.Open((UITweenClip)target);
            }
            DrawDefaultInspector();
        }
    }

    static class UITweenClipOpenAssetHook
    {
        [OnOpenAsset]
        static bool OnOpenClipAsset(int instanceID, int line)
        {
            UITweenClip clip = EditorUtility.InstanceIDToObject(instanceID) as UITweenClip;
            if (clip == null)
            {
                return false;
            }
            UITweenClipEditorWindow.Open(clip);
            return true;
        }
    }
}
