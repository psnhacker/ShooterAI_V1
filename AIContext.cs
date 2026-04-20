using UnityEngine;
using UnityEngine.AI;

public class AIContext
{
    // CORE
    public Transform Self;
    public Transform Player;
    public NavMeshAgent Agent;
    public Animator Animator;

    // DEBUG DATA (для visual graph)
    public AIStateDebugData DebugData = new AIStateDebugData();

    // HEALTH
    public float MaxHealth = 100f;
    public float CurrentHealth = 100f;
    public bool IsDead;

    // WEAPON
    public int CurrentAmmo;
    public float NextFireTime;
    public float FireRate = 5f;
    public int MagazineSize = 30;

    // AIM
    public float MaxShootAngle = 10f;

    // SHOOTING
    public bool WantToShoot;
    public bool IsShooting;

    // BURST
    public int BurstCount = 3;
    public int BurstShotsFired;
    public float BurstCooldown = 1f;
    public float NextBurstTime;

    // SPREAD
    public float CurrentSpread;
    public float MaxSpread = 0.2f;
    public float SpreadIncreasePerShot = 0.05f;
    public float SpreadRecoverySpeed = 5f;

    // PLAYER TRACK
    public Vector3 LastPlayerPos;
    public Vector3 PlayerVelocity;
    public Vector3 LastKnownPlayerPosition;
    public bool HasLastKnownPosition;

    // MEMORY
    public float MemoryDuration = 5f;
    public float MemoryTimer;

    // COVER
    public Vector3 CoverPosition;
    public Vector3 CoverNormal;
    public Vector3 PeekLeft;
    public Vector3 PeekRight;
    public bool PeekLeftSide;

    // PEEK
    public bool IsPeeking;
    public float PeekDuration = 2f;
    public float PeekTimer;
    public float PeekCooldown = 3f;
    public float NextPeekTime;

    // SUPPRESSION
    public bool IsSuppressing;
    public float SuppressTimer;
    public float SuppressionDuration = 3f;
    public float SuppressionFireRateMultiplier = 2f;
    public Vector3 SuppressTarget;

    // HIT
    public bool IsInHitReaction;
    public float HitReactionTimer;
    public float HitStunDuration = 0.5f;

    // SEARCH
    public bool IsSearching;
    public float SearchTimer;

    // MOVEMENT
    public float StrafeTimer;
    public float StrafeInterval = 2f;
    public Vector3 StrafeDirection;

    // DECISION LOCK (hysteresis)
    public float DecisionLockTimer;
    public float DecisionLockDuration = 1.5f;
    public string LockedState;

    // DEBUG
    public AIProfiler Profiler;
    public bool DebugEnabled = true;

    // CONFIG
    public float SightDistance = 25f;
    public float CombatDistance = 15f;

    public float BulletSpeed = 20f;
    public float PredictionStrength = 1f;

    public LayerMask ObstacleLayer;
}