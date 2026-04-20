using UnityEngine;

public class PeekStrategy
{
    public void Tick(AIContext ctx)
    {
        if (!ctx.IsPeeking)
        {
            TryStartPeek(ctx);
            return;
        }

        ctx.PeekTimer -= Time.deltaTime;

        Vector3 peekPos = ctx.PeekLeftSide ? ctx.PeekLeft : ctx.PeekRight;

        ctx.Agent.SetDestination(peekPos);

        if (ctx.PeekTimer > 0f)
        {
            ctx.WantToShoot = true;
        }
        else
        {
            ctx.IsPeeking = false;
            ctx.Agent.SetDestination(ctx.CoverPosition);
        }
    }

    void TryStartPeek(AIContext ctx)
    {
        if (Time.time < ctx.NextPeekTime) return;
        if (ctx.Player == null) return;

        ctx.IsPeeking = true;
        ctx.PeekTimer = ctx.PeekDuration;
        ctx.NextPeekTime = Time.time + ctx.PeekCooldown;
    }
}