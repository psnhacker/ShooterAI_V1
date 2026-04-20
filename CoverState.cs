public class CoverState : AIState
{
    AdvancedCoverStrategy cover;
    PeekStrategy peek;
    ShootingStrategy shooting;

    public CoverState(AIContext ctx,
        AdvancedCoverStrategy c,
        PeekStrategy p,
        ShootingStrategy s) : base(ctx)
    {
        cover = c;
        peek = p;
        shooting = s;
    }

    public override void Enter()
    {
        cover.FindBestCover(ctx);
    }

    public override void Tick()
    {
        peek.Tick(ctx);

        if (ctx.IsPeeking)
            shooting.Tick(ctx);
        else
            ctx.WantToShoot = false;
    }
}