public abstract class AIState
{
    protected AIContext ctx;

    public AIState(AIContext context)
    {
        ctx = context;
    }

    public virtual void Enter() { }
    public virtual void Exit() { }
    public virtual void Tick() { }
}