using UnityEngine;

public class AIDebugUI : MonoBehaviour
{
    public CombatBrain brain;

    void OnGUI()
    {
        if (brain == null) return;

        var ctx = brain.GetContext();

        GUI.Label(new Rect(10, 10, 300, 200),
            ctx.Profiler.GetDebugText());
    }
}