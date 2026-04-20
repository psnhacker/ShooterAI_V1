using UnityEngine;

public static class UtilityAI
{
    public static float EvaluateCombat(AIContext ctx)
    {
        if (ctx.Player == null) return 0f;

        float dist = Vector3.Distance(ctx.Self.position, ctx.Player.position);

        float score = Mathf.InverseLerp(25f, 0f, dist);

        if (HasLOS(ctx)) score += 0.5f;

        return score;
    }

    public static float EvaluateTakeCover(AIContext ctx)
    {
        float hp = 1f - (ctx.CurrentHealth / ctx.MaxHealth);
        float suppression = ctx.IsSuppressing ? 1f : 0f;

        return hp * 0.7f + suppression * 1.2f;
    }

    public static float EvaluateReload(AIContext ctx)
    {
        return 1f - (float)ctx.CurrentAmmo / ctx.MagazineSize;
    }

    public static float EvaluateSearch(AIContext ctx)
    {
        return ctx.HasLastKnownPosition ? 0.6f : 0f;
    }

    static bool HasLOS(AIContext ctx)
    {
        return !Physics.Linecast(
            ctx.Self.position + Vector3.up,
            ctx.Player.position + Vector3.up,
            ctx.ObstacleLayer
        );
    }
}