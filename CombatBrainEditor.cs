using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(CombatBrain))]
public class CombatBrainEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        CombatBrain brain = (CombatBrain)target;

        GUILayout.Space(10);
        GUILayout.Label("AI Debug Controls", EditorStyles.boldLabel);

        if (Application.isPlaying)
        {
            if (GUILayout.Button("Force Combat"))
                brain.ForceState("COMBAT");

            if (GUILayout.Button("Force Cover"))
                brain.ForceState("COVER");

            if (GUILayout.Button("Force Reload"))
                brain.ForceState("RELOAD");

            if (GUILayout.Button("Force Search"))
                brain.ForceState("SEARCH");
        }
    }
}