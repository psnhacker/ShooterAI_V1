using UnityEngine;

public class AimStrategy
{
    public float RotationSpeed = 360f;

    public void Tick(AIContext ctx)
    {
        if (ctx.Player == null) return;

        Vector3 dir = (ctx.Player.position - ctx.Self.position).normalized;

        Quaternion target = Quaternion.LookRotation(dir);

        ctx.Self.rotation = Quaternion.RotateTowards(
            ctx.Self.rotation,
            target,
            RotationSpeed * Time.deltaTime
        );
    }

    public bool CanShoot(AIContext ctx)
    {
        Vector3 forward = ctx.Self.forward;
        Vector3 toTarget = (ctx.Player.position - ctx.Self.position).normalized;

        float angle = Vector3.Angle(forward, toTarget);

        return angle <= ctx.MaxShootAngle;
    }
}