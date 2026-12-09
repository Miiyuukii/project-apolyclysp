public class TankVariant1 : Creep
{
    protected virtual void Reset()
    {
        maxHP = 200;
        moveSpeed = 0.15f;
        damage = 15;
        attackInterval = 1.33f;
        attackRangeTiles = 0.6f;
        priority = AttackPriority.First;
    }
}