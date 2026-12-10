using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum CreepState
{
    Moving,
    Attacking
}

public enum AttackPriority
{
    First,
    Last,
    Strong,
}

public enum EnemyTier
{
    Normal,
    Elite,
    Boss
}

[RequireComponent(typeof(SpriteRenderer), typeof(AudioSource))]
public abstract class Creep : BaseBehaviour
{
    [Header("Base Stats")]
    [SerializeField] protected int maxHP;
    [SerializeField] protected float moveSpeed;
    [SerializeField] protected int damage;
    [SerializeField] protected float attackInterval = 1.33f;
    [SerializeField] protected float attackRangeTiles = 0.5f;
    [SerializeField] protected AttackPriority priority = AttackPriority.First;
    [SerializeField] protected EnemyTier tier = EnemyTier.Normal;

    protected int HP;
    protected float Speed;
    protected int Damage;
    protected CreepState State;
    protected AttackPriority Priority;

    protected int laneIndex;
    protected float tileSize = 1f;
    protected float attackTimer;
    protected Facility currentTarget;
    protected bool isDead;
    public EnemyTier Tier => tier;

    SpriteRenderer s;
    AudioSource a;
    [SerializeField] AudioClip hurt;

    public virtual void Initialize(int lane, float gridTileSize = 1f)
    {
        laneIndex = lane;
        tileSize = gridTileSize;

        HP = maxHP;
        Speed = moveSpeed;
        Damage = damage;
        Priority = priority;
        State = CreepState.Moving;
        attackTimer = attackInterval;
        isDead = false;

        s = GetComponent<SpriteRenderer>();
        a = GetComponent<AudioSource>();

        a.volume = 0.2f;
    }

    protected virtual void Update()
    {
        if (isDead) return;

        float dt = GameSystem.DeltaTime;
        if (dt <= 0f) return;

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
        else
        {
            State = CreepState.Moving;
            Move();
        }
    }

    public virtual void Move()
    {
        transform.position += Vector3.left * (Speed * GameSystem.DeltaTime);
    }

    public virtual void Attack()
    {
        if (currentTarget == null) return;
        ApplyDamageToFacility(currentTarget, Damage);
    }

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<Tile>(out var t))
        {
            currentTarget = t.CurrentUnit ?? null;
        }
        if (other.TryGetComponent<GameOverArea>(out var a))
        {
            if (a != null) GameController.Instance.HandleGameOver();
        }
    }

    protected virtual void OnTriggerStay2D(Collider2D other)
    {
        if (other.TryGetComponent<Tile>(out var t))
        {
            currentTarget = t.CurrentUnit ?? null;
        }
    }

    protected virtual void ApplyDamageToFacility(Facility target, int amount)
    {
        target.CalculateDamage(amount);
    }

    public virtual void TakeDamage(int amount)
    {
        if (isDead) return;

        HP -= amount;
        StartCoroutine(nameof(Fade));
        a.PlayOneShot(hurt);

        if (HP <= 0)
        {
            HP = 0;
            Die();
        }
    }

    IEnumerator Fade()
    {
        s.color = Color.red;
        yield return new WaitForSeconds(0.13f);
        s.color = Color.white;
    }

    protected virtual void Die()
    {
        if (isDead) return;
        isDead = true;

        if (AiController.Instance != null)
        {
            AiController.Instance.OnCreepDied(this);
        }

        Destroy(gameObject);
    }
}