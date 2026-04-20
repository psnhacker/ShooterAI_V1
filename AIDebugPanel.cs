using UnityEngine;

public class AIDebugPanel : MonoBehaviour
{
    public CombatBrain brain;

    void OnGUI()
    {
        if (brain == null) return;

        var ctx = brain.GetContext();

        GUILayout.BeginArea(new Rect(10, 220, 250, 300), GUI.skin.box);

        GUILayout.Label("AI CONTROL PANEL");

        if (GUILayout.Button("Damage AI"))
            ctx.CurrentHealth -= 10f;

        if (GUILayout.Button("Trigger Suppression"))
        {
            ctx.IsSuppressing = true;
            ctx.SuppressTimer = 3f;
        }

        if (GUILayout.Button("Force Peek"))
        {
            ctx.IsPeeking = true;
            ctx.PeekTimer = ctx.PeekDuration;
        }

        if (GUILayout.Button("Refill Ammo"))
            ctx.CurrentAmmo = ctx.MagazineSize;

        GUILayout.EndArea();
    }
}