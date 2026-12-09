using UnityEngine;

public class WalkerVariant1 : Creep
{
    protected virtual void Reset()
    {
        maxHP = 50;
        moveSpeed = 0.3f;
        damage = 10;
        attackInterval = 2.66f;
        attackRangeTiles = 0.5f;
        priority = AttackPriority.First;
    }
}
