using UnityEngine;

public class SuppressionStrategy
{
    public void Tick(AIContext ctx)
    {
        if (!ctx.IsSuppressing) return;

        ctx.SuppressTimer -= Time.deltaTime;

        if (ctx.SuppressTimer <= 0f)
        {
            ctx.IsSuppressing = false;
        }
    }

    public void Start(AIContext ctx, Vector3 target)
    {
        ctx.IsSuppressing = true;
        ctx.SuppressTarget = target;
        ctx.SuppressTimer = ctx.SuppressionDuration;
    }
}