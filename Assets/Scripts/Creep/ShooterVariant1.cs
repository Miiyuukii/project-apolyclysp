using UnityEngine;

public class ShooterVariant1 : Creep
{
    [Header("Ranged")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;

    protected virtual void Reset()
    {
        maxHP = 50;
        moveSpeed = 0.32f;
        damage = 10;
        attackInterval = 1.33f;
        attackRangeTiles = 3f;
        priority = AttackPriority.First;
    }

    public override void Attack()
    {
        if (currentTarget == null) return;
        SpawnProjectileOrHit(currentTarget, Damage);
    }

    protected void SpawnProjectileOrHit(Facility target, int dmg)
    {
        if (projectilePrefab != null)
        {
            Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
            var projObj = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
            if (projObj.TryGetComponent<CreepProjectile>(out var proj))
            {
                proj.Initialize(target, dmg);
                return;
            }
        }

        ApplyDamageToFacility(target, dmg);
    }
}