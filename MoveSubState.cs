public class MoveSubState : CombatSubState
{
    MovementStrategy move;

    public MoveSubState(AIContext c, MovementStrategy m) : base(c)
    {
        move = m;
    }

    public override void Tick()
    {
        ctx.WantToShoot = false;
        move.ExecuteCombatMove(ctx);
    }
}