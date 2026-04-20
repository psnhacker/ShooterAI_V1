using UnityEngine;

public class DeathStrategy
{
    public void Kill(AIContext ctx)
    {
        if (ctx.IsDead) return;

        ctx.IsDead = true;

        if (ctx.Agent != null)
            ctx.Agent.isStopped = true;

        EnableRagdoll(ctx);
    }

    void EnableRagdoll(AIContext ctx)
    {
        var bodies = ctx.Self.GetComponentsInChildren<Rigidbody>();
        foreach (var rb in bodies) rb.isKinematic = false;

        var cols = ctx.Self.GetComponentsInChildren<Collider>();
        foreach (var c in cols) c.enabled = true;
    }
}