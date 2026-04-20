using UnityEngine;
using UnityEngine.AI;

public class AdvancedCoverStrategy
{
    public void FindBestCover(AIContext ctx)
    {
        float bestScore = float.MinValue;
        Vector3 bestPos = ctx.Self.position;

        for (int i = 0; i < 24; i++)
        {
            Vector3 rnd = ctx.Self.position + Random.insideUnitSphere * 10f;

            if (!NavMesh.SamplePosition(rnd, out NavMeshHit hit, 2f, NavMesh.AllAreas))
                continue;

            float score = EvaluateCover(ctx, hit.position);

            if (score > bestScore)
            {
                bestScore = score;
                bestPos = hit.position;
            }
        }

        SetupCover(ctx, bestPos);
        ctx.Agent.SetDestination(bestPos);
    }

    float EvaluateCover(AIContext ctx, Vector3 pos)
    {
        float score = 0f;

        if (!HasLOS(ctx, pos)) score += 2f;

        float d = Vector3.Distance(pos, ctx.Player.position);
        score += Mathf.InverseLerp(20f, 2f, d);

        float self = Vector3.Distance(ctx.Self.position, pos);
        score -= self * 0.1f;

        return score;
    }

    bool HasLOS(AIContext ctx, Vector3 from)
    {
        if (ctx.Player == null) return false;

        return !Physics.Linecast(
            from + Vector3.up,
            ctx.Player.position + Vector3.up,
            ctx.ObstacleLayer
        );
    }

    void SetupCover(AIContext ctx, Vector3 pos)
    {
        ctx.CoverPosition = pos;

        if (ctx.Player == null) return;

        Vector3 toPlayer = (ctx.Player.position - pos).normalized;
        ctx.CoverNormal = -toPlayer;

        Vector3 right = Vector3.Cross(Vector3.up, ctx.CoverNormal);

        ctx.PeekLeft  = pos - right * 1.0f;
        ctx.PeekRight = pos + right * 1.0f;

        ctx.PeekLeftSide = Random.value > 0.5f;
    }
}