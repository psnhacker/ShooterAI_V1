public class ShootSubState : CombatSubState
{
    ShootingStrategy shooting;

    public ShootSubState(AIContext c, ShootingStrategy s) : base(c)
    {
        shooting = s;
    }

    public override void Tick()
    {
        ctx.WantToShoot = true;
        shooting.Tick(ctx);
    }
}