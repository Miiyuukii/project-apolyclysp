using UnityEngine;

public class ShooterVariant3 : ShooterVariant1
{
    [Header("Catapult Position")]
    [SerializeField] private float stopOffsetFromSpawnTiles = 1f;
    private float targetStopX;

    protected override void Reset()
    {
        maxHP = 100;
        moveSpeed = 0.225f;
        damage = 5;
        attackInterval = 1.33f;
        attackRangeTiles = 99f; // Full lane range
        priority = AttackPriority.Last; // Targets unit in the back
    }

    public override void Initialize(int lane, float gridTileSize = 1f)
    {
        base.Initialize(lane, gridTileSize);
        // Walks in onto the first enemy tile, then holds position
        targetStopX = transform.position.x - (stopOffsetFromSpawnTiles * gridTileSize);
    }

    protected override void Update()
    {
        if (isDead) return;

        float dt = GameSystem.DeltaTime;
        if (dt <= 0f) return;

        // Walk onto the first tile before firing
        if (transform.position.x > targetStopX)
        {
            State = CreepState.Moving;
            Move();
            return;
        }

        // currentTarget = AcquireTarget();
        if (currentTarget != null)
        {
            State = CreepState.Attacking;
            attackTimer += dt;
            if (attackTimer >= attackInterval)
            {
                attackTimer -= attackInterval;
                Attack();
            }
        }
    }
}