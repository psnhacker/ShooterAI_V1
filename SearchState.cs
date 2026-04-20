using UnityEngine;

public class SearchState : AIState
{
    public SearchState(AIContext ctx) : base(ctx) { }

    public override void Enter()
    {
        ctx.SearchTimer = 5f;

        if (ctx.HasLastKnownPosition)
            ctx.Agent.SetDestination(ctx.LastKnownPlayerPosition);
    }

    public override void Tick()
    {
        ctx.SearchTimer -= Time.deltaTime;

        if (ctx.SearchTimer <= 0f) return;

        if (ctx.Agent.remainingDistance < 1f)
        {
            Vector3 rnd = ctx.LastKnownPlayerPosition + Random.insideUnitSphere * 5f;
            ctx.Agent.SetDestination(rnd);
        }
    }
}