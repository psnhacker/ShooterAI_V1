using UnityEngine;

public class MovementStrategy
{
    public void ExecuteCombatMove(AIContext ctx)
    {
        if (ctx.Player == null) return;

        float dist = Vector3.Distance(ctx.Self.position, ctx.Player.position);

        if (dist > ctx.CombatDistance)
        {
            ctx.Agent.SetDestination(ctx.Player.position);
        }
        else
        {
            Vector3 toPlayer = (ctx.Player.position - ctx.Self.position).normalized;
            Vector3 side = Vector3.Cross(Vector3.up, toPlayer);

            Vector3 target = ctx.Self.position +
                             (Random.value > 0.5f ? side : -side) * 2.5f;

            ctx.Agent.SetDestination(target);
        }
    }
}