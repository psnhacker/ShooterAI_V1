using UnityEngine;

public class ReloadState : AIState
{
    float timer;

    public ReloadState(AIContext ctx) : base(ctx) { }

    public override void Enter()
    {
        timer = 1.5f;
        ctx.WantToShoot = false;
    }

    public override void Tick()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            ctx.CurrentAmmo = ctx.MagazineSize;
        }
    }
}