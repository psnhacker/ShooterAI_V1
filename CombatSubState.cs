public abstract class CombatSubState
{
    protected AIContext ctx;

    public CombatSubState(AIContext c)
    {
        ctx = c;
    }

    public virtual void Tick() { }
}