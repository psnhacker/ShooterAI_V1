using UnityEngine;

public class ShootingStrategy
{
    public AimStrategy aim;

    public void Tick(AIContext ctx)
    {
        RecoverSpread(ctx);

        if (ctx.IsSuppressing)
        {
            HandleSuppression(ctx);
            return;
        }

        if (ctx.BurstCount > 0)
            HandleBurst(ctx);
        else
            TryShoot(ctx);
    }

    void HandleBurst(AIContext ctx)
    {
        if (Time.time < ctx.NextBurstTime) return;

        if (ctx.BurstShotsFired >= ctx.BurstCount)
        {
            ctx.BurstShotsFired = 0;
            ctx.NextBurstTime = Time.time + ctx.BurstCooldown;
            return;
        }

        if (Time.time >= ctx.NextFireTime)
        {
            ctx.BurstShotsFired++;
            Fire(ctx);
        }
    }

    public void TryShoot(AIContext ctx)
    {
        if (!ctx.WantToShoot) return;
        if (ctx.CurrentAmmo <= 0) return;
        if (Time.time < ctx.NextFireTime) return;

        if (!aim.CanShoot(ctx)) return;
        if (!HasLOS(ctx)) return;

        Fire(ctx);
    }

    void HandleSuppression(AIContext ctx)
    {
        if (Time.time < ctx.NextFireTime) return;

        float rate = ctx.FireRate * ctx.SuppressionFireRateMultiplier;

        ctx.NextFireTime = Time.time + 1f / rate;

        if (ctx.CurrentAmmo <= 0) return;

        ctx.CurrentAmmo--;

        FireAt(ctx, ctx.SuppressTarget);
    }

    void Fire(AIContext ctx)
    {
        ctx.NextFireTime = Time.time + 1f / ctx.FireRate;

        if (ctx.CurrentAmmo <= 0) return;

        ctx.CurrentAmmo--;

        ApplySpread(ctx);

        Vector3 target = Predict(ctx);

        FireAt(ctx, target);
    }

    void FireAt(AIContext ctx, Vector3 pos)
    {
        Vector3 dir = (pos - ctx.Self.position).normalized;
        dir += Random.insideUnitSphere * ctx.CurrentSpread;

        Debug.DrawRay(ctx.Self.position, dir * 10f, Color.red, 0.5f);
    }

    Vector3 Predict(AIContext ctx)
    {
        if (ctx.Player == null) return ctx.Self.position + ctx.Self.forward * 10f;

        float dist = Vector3.Distance(ctx.Self.position, ctx.Player.position);
        float t = dist / Mathf.Max(0.01f, ctx.BulletSpeed);

        return ctx.Player.position + ctx.PlayerVelocity * t * ctx.PredictionStrength;
    }

    void ApplySpread(AIContext ctx)
    {
        ctx.CurrentSpread += ctx.SpreadIncreasePerShot;
        ctx.CurrentSpread = Mathf.Clamp(ctx.CurrentSpread, 0f, ctx.MaxSpread);
    }

    void RecoverSpread(AIContext ctx)
    {
        ctx.CurrentSpread = Mathf.Lerp(
            ctx.CurrentSpread,
            0f,
            Time.deltaTime * ctx.SpreadRecoverySpeed
        );
    }

    bool HasLOS(AIContext ctx)
    {
        if (ctx.Player == null) return false;

        return !Physics.Linecast(
            ctx.Self.position + Vector3.up,
            ctx.Player.position + Vector3.up,
            ctx.ObstacleLayer
        );
    }
}