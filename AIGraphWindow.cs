using UnityEditor;
using UnityEngine;

public class AIGraphWindow : EditorWindow
{
    CombatBrain brain;

    [MenuItem("AI/AI Graph Viewer")]
    public static void Open()
    {
        GetWindow<AIGraphWindow>("AI Graph");
    }

    void OnGUI()
    {
        GUILayout.Label("AI Graph Debugger", EditorStyles.boldLabel);

        brain = EditorGUILayout.ObjectField("Brain", brain, typeof(CombatBrain), true) as CombatBrain;

        if (brain == null) return;

        var ctx = brain.GetContext();
        if (ctx == null) return;

        DrawGraph(ctx);
    }

    void Update()
    {
        Repaint();
    }

    void DrawGraph(AIContext ctx)
    {
        float y = 60;

        DrawNode("COMBAT", ctx.DebugData.CurrentState == "COMBAT", 20, y);
        DrawSubNode(ctx, "ShootSubState", 40, y + 40);
        DrawSubNode(ctx, "MoveSubState", 40, y + 80);

        y += 140;

        DrawNode("COVER", ctx.DebugData.CurrentState == "COVER", 20, y);
        DrawSubNode(ctx, "Peek", 40, y + 40);

        y += 100;

        DrawNode("RELOAD", ctx.DebugData.CurrentState == "RELOAD", 20, y);

        y += 60;

        DrawNode("SEARCH", ctx.DebugData.CurrentState == "SEARCH", 20, y);

        GUILayout.Space(10);
        GUILayout.Label("Utility Scores", EditorStyles.boldLabel);

        GUILayout.Label($"Combat: {ctx.DebugData.CombatScore:F2}");
        GUILayout.Label($"Cover: {ctx.DebugData.CoverScore:F2}");
        GUILayout.Label($"Reload: {ctx.DebugData.ReloadScore:F2}");
        GUILayout.Label($"Search: {ctx.DebugData.SearchScore:F2}");
    }

    void DrawNode(string name, bool active, float x, float y)
    {
        GUI.color = active ? Color.green : Color.gray;
        GUI.Box(new Rect(x, y, 120, 30), name);
        GUI.color = Color.white;
    }

    void DrawSubNode(AIContext ctx, string name, float x, float y)
    {
        bool active = ctx.DebugData.CurrentSubState == name;

        GUI.color = active ? Color.cyan : Color.gray;
        GUI.Box(new Rect(x, y, 100, 25), name);
        GUI.color = Color.white;
    }
}