public class CombatState : AIState
{
    CombatSubState currentSub;

    ShootSubState shoot;
    MoveSubState move;

    public CombatState(AIContext ctx, ShootingStrategy s, MovementStrategy m) : base(ctx)
    {
        shoot = new ShootSubState(ctx, s);
        move  = new MoveSubState(ctx, m);
    }

    void UpdateSub()
    {
        if (ctx.CurrentAmmo <= 0)
            currentSub = move;
        else
            currentSub = shoot;

        ctx.DebugData.CurrentSubState = currentSub.GetType().Name;
    }

    public override void Tick()
    {
        if (ctx.IsInHitReaction) return;

        UpdateSub();
        currentSub?.Tick();
    }
}