using UnityEngine;

[CreateAssetMenu(menuName = "AI/AI Settings")]
public class AISettings : ScriptableObject
{
    [Header("Combat")]
    public float fireRate = 5f;
    public int magazineSize = 30;

    [Header("Accuracy")]
    public float maxSpread = 0.2f;
    public float spreadIncrease = 0.05f;
    public float spreadRecovery = 5f;

    [Header("Movement")]
    public float combatDistance = 15f;
    public float strafeInterval = 2f;

    [Header("Perception")]
    public float sightDistance = 25f;
    public float memoryDuration = 5f;

    [Header("Decision")]
    public float decisionLock = 1.5f;

    [Header("Peek")]
    public float peekDuration = 2f;
    public float peekCooldown = 3f;
}