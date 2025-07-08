#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.UI;
using UI.Elements;

[CustomEditor(typeof(SoundButton))]
public class SoundButtonEditor : ButtonEditor
{
    SerializedProperty soundNameProperty;

    protected override void OnEnable()
    {
        base.OnEnable();
        soundNameProperty = serializedObject.FindProperty("soundName");
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Sound Settings", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(soundNameProperty, new GUIContent("Sound Name"));
        
        serializedObject.ApplyModifiedProperties();
    }
}
#endif