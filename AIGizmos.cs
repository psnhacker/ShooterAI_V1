using UnityEngine;

public class AIGizmos : MonoBehaviour
{
    public CombatBrain brain;

    void OnDrawGizmos()
    {
        if (brain == null) return;

        var ctx = brain.GetContext();
        if (ctx == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(ctx.Self.position, ctx.SightDistance);

        if (ctx.Player != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(ctx.Self.position, ctx.Player.position);
        }

        if (ctx.CoverPosition != Vector3.zero)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawSphere(ctx.CoverPosition, 0.3f);
        }
    }
}