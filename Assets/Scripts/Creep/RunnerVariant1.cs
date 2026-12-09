using UnityEngine;

public class RunnerVariant1 : Creep
{
    protected virtual void Reset()
    {
        maxHP = 60;
        moveSpeed = .8f;
        damage = 15;
        attackInterval = 1.33f;
        attackRangeTiles = 0.5f;
        priority = AttackPriority.First;
    }
}