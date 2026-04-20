using UnityEngine;

public class RepositionStrategy
{
    public void Tick(AIContext ctx)
    {
        if (ctx.Player == null) return;

        float dist = Vector3.Distance(ctx.Self.position, ctx.Player.position);

        if (dist < 5f)
        {
            Vector3 back = (ctx.Self.position - ctx.Player.position).normalized;
            ctx.Agent.SetDestination(ctx.Self.position + back * 4f);
        }
        else if (dist > 15f)
        {
            ctx.Agent.SetDestination(ctx.Player.position);
        }
        else
        {
            Strafe(ctx);
        }
    }

    void Strafe(AIContext ctx)
    {
        ctx.StrafeTimer -= Time.deltaTime;

        if (ctx.StrafeTimer <= 0f)
        {
            ctx.StrafeTimer = ctx.StrafeInterval;

            Vector3 toPlayer = (ctx.Player.position - ctx.Self.position).normalized;
            Vector3 side = Vector3.Cross(Vector3.up, toPlayer);

            ctx.StrafeDirection = Random.value > 0.5f ? side : -side;
        }

        ctx.Agent.SetDestination(ctx.Self.position + ctx.StrafeDirection * 3f);
    }
}