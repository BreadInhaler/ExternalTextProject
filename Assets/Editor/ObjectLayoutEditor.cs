using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(ObjectLayout), true)]
public class ObjectLayoutEditor : Editor{
    public override void OnInspectorGUI(){
        DrawDefaultInspector();

        ObjectLayout layout = (ObjectLayout)target;

        GUILayout.Space(10);

        if (GUILayout.Button("Update Layout")){
            layout.UpdateLayout();

            EditorUtility.SetDirty(layout);

            Undo.RecordObject(layout.transform, "Update Layout");
        }
    }
}