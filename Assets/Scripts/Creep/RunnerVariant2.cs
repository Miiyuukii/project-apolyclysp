using UnityEngine;

public class RunnerVariant2 : Creep
{
    [Header("Jump Movement")]
    [SerializeField] private float jumpInterval = 0.8f;
    [SerializeField] private float jumpHeight = 0.35f;
    [SerializeField] private Transform visualChild;

    private float jumpTimer;

    protected virtual void Reset()
    {
        maxHP = 60;
        moveSpeed = .8f;
        damage = 15;
        attackInterval = 1.33f;
        attackRangeTiles = 0.5f;
        priority = AttackPriority.First;
        tier = EnemyTier.Elite;
    }

    public override void Initialize(int lane, float gridTileSize = 1f)
    {
        base.Initialize(lane, gridTileSize);
        jumpTimer = 0f;
    }

    public override void Move()
    {
        float dt = GameSystem.DeltaTime;
        if (dt <= 0f) return;

        jumpTimer += dt;
        float cycle = (jumpTimer % jumpInterval) / jumpInterval;

        float speedMultiplier = cycle < 0.6f ? 1.5f : 0.25f;
        transform.position += Vector3.left * (Speed * speedMultiplier * dt);

        if (visualChild != null)
        {
            float yOffset = cycle < 0.6f ? Mathf.Sin((cycle / 0.6f) * Mathf.PI) * jumpHeight : 0f;
            Vector3 localPos = visualChild.localPosition;
            localPos.y = yOffset;
            visualChild.localPosition = localPos;
        }
    }

    public override void Attack()
    {
        if (visualChild != null)
        {
            Vector3 localPos = visualChild.localPosition;
            localPos.y = 0f;
            visualChild.localPosition = localPos;
        }

        base.Attack();
    }
}