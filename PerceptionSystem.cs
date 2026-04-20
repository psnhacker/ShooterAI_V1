using UnityEngine;

public class PerceptionSystem
{
    public void Tick(AIContext ctx)
    {
        if (ctx.Player == null) return;

        bool hasLOS = !Physics.Linecast(
            ctx.Self.position + Vector3.up,
            ctx.Player.position + Vector3.up,
            ctx.ObstacleLayer
        );

        if (hasLOS)
        {
            ctx.LastKnownPlayerPosition = ctx.Player.position;
            ctx.HasLastKnownPosition = true;

            ctx.MemoryTimer = ctx.MemoryDuration;

            Vector3 vel = (ctx.Player.position - ctx.LastPlayerPos) / Time.deltaTime;
            ctx.PlayerVelocity = Vector3.Lerp(ctx.PlayerVelocity, vel, 0.5f);

            ctx.LastPlayerPos = ctx.Player.position;
        }
        else
        {
            ctx.MemoryTimer -= Time.deltaTime;

            if (ctx.MemoryTimer <= 0f)
                ctx.HasLastKnownPosition = false;
        }
    }
}