using UnityEngine;

public class HitReactionStrategy
{
    public void Tick(AIContext ctx)
    {
        if (!ctx.IsInHitReaction) return;

        ctx.HitReactionTimer -= Time.deltaTime;

        if (ctx.HitReactionTimer <= 0f)
        {
            ctx.IsInHitReaction = false;
        }
    }

    public void Trigger(AIContext ctx, float force = 1f)
    {
        ctx.IsInHitReaction = true;
        ctx.HitReactionTimer = ctx.HitStunDuration * force;
        ctx.WantToShoot = false;
    }
}