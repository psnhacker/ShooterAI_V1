using UnityEngine;
using UnityEngine.AI;

public class CombatBrain : MonoBehaviour
{
    public AISettings settings;

    [SerializeField]
    AIContext ctx;
    AIState state;

    // systems
    PerceptionSystem perception = new PerceptionSystem();
    ShootingStrategy shooting = new ShootingStrategy();
    MovementStrategy movement = new MovementStrategy();
    AdvancedCoverStrategy cover = new AdvancedCoverStrategy();
    PeekStrategy peek = new PeekStrategy();
    SuppressionStrategy suppression = new SuppressionStrategy();
    HitReactionStrategy hit = new HitReactionStrategy();
    RepositionStrategy reposition = new RepositionStrategy();
    TauntStrategy taunt = new TauntStrategy();
    AnimationStrategy anim = new AnimationStrategy();
    DeathStrategy death = new DeathStrategy();
    AimStrategy aim = new AimStrategy();

    void Start()
    {
        ctx = new AIContext
        {
            Self = transform,
            Agent = GetComponent<NavMeshAgent>(),
            Animator = GetComponent<Animator>(),
            Profiler = new AIProfiler()
        };

        ctx.Player = GameObject.FindGameObjectWithTag("Player")?.transform;
        ctx.ObstacleLayer = LayerMask.GetMask("Obstacle");

        ApplySettings();

        shooting.aim = aim;

        SwitchState("COMBAT");
    }

    void ApplySettings()
    {
        if (settings == null) return;

        ctx.FireRate = settings.fireRate;
        ctx.MagazineSize = settings.magazineSize;
        ctx.CurrentAmmo = settings.magazineSize;

        ctx.MaxSpread = settings.maxSpread;
        ctx.SpreadIncreasePerShot = settings.spreadIncrease;
        ctx.SpreadRecoverySpeed = settings.spreadRecovery;

        ctx.CombatDistance = settings.combatDistance;
        ctx.StrafeInterval = settings.strafeInterval;

        ctx.SightDistance = settings.sightDistance;
        ctx.MemoryDuration = settings.memoryDuration;

        ctx.DecisionLockDuration = settings.decisionLock;

        ctx.PeekDuration = settings.peekDuration;
        ctx.PeekCooldown = settings.peekCooldown;
    }

    void Update()
    {
        if (ctx.IsDead) return;

        perception.Tick(ctx);
        hit.Tick(ctx);
        suppression.Tick(ctx);
        aim.Tick(ctx);

        UpdateDecision();

        state?.Tick();

        reposition.Tick(ctx);
        taunt.Tick(ctx);
        anim.Tick(ctx);
    }

    void UpdateDecision()
    {
        ctx.DecisionLockTimer -= Time.deltaTime;

        if (ctx.DecisionLockTimer > 0f) return;

        float combat = UtilityAI.EvaluateCombat(ctx);
        float coverScore = UtilityAI.EvaluateTakeCover(ctx);
        float reload = UtilityAI.EvaluateReload(ctx);
        float search = UtilityAI.EvaluateSearch(ctx);

        ctx.Profiler.RecordScores(combat, coverScore, reload, search);

        ctx.DebugData.CombatScore = combat;
        ctx.DebugData.CoverScore = coverScore;
        ctx.DebugData.ReloadScore = reload;
        ctx.DebugData.SearchScore = search;

        string next = "COMBAT";

        if (ctx.CurrentHealth <= 0)
        {
            death.Kill(ctx);
            return;
        }

        if (reload > 0.8f) next = "RELOAD";
        else if (coverScore > combat) next = "COVER";
        else if (search > combat) next = "SEARCH";

        if (next != ctx.LockedState)
        {
            ctx.LockedState = next;
            ctx.DecisionLockTimer = ctx.DecisionLockDuration;

            SwitchState(next);
        }

        ctx.Profiler.SetState(next);
        ctx.DebugData.CurrentState = next;
    }

    void SwitchState(string name)
    {
        state?.Exit();

        switch (name)
        {
            case "COMBAT":
                state = new CombatState(ctx, shooting, movement);
                break;
            case "COVER":
                state = new CoverState(ctx, cover, peek, shooting);
                break;
            case "RELOAD":
                state = new ReloadState(ctx);
                break;
            case "SEARCH":
                state = new SearchState(ctx);
                break;
        }

        state.Enter();
    }

    public void ForceState(string stateName)
    {
        SwitchState(stateName);
    }

    public AIContext GetContext() => ctx;
}