using UnityEngine;

public class AIRuntimeTweaker : MonoBehaviour
{
    public CombatBrain brain;

    void OnGUI()
    {
        if (brain == null) return;

        var ctx = brain.GetContext();

        GUILayout.BeginArea(new Rect(300, 10, 250, 400), GUI.skin.box);

        GUILayout.Label("LIVE TUNING");

        GUILayout.Label("Fire Rate");
        ctx.FireRate = GUILayout.HorizontalSlider(ctx.FireRate, 1f, 15f);

        GUILayout.Label("Spread");
        ctx.MaxSpread = GUILayout.HorizontalSlider(ctx.MaxSpread, 0f, 1f);

        GUILayout.Label("Decision Lock");
        ctx.DecisionLockDuration = GUILayout.HorizontalSlider(ctx.DecisionLockDuration, 0.1f, 3f);

        GUILayout.Label("Peek Duration");
        ctx.PeekDuration = GUILayout.HorizontalSlider(ctx.PeekDuration, 0.5f, 5f);

        GUILayout.EndArea();
    }
}