public class TankVariant2 : Creep
{
    protected virtual void Reset()
    {
        maxHP = 250;
        moveSpeed = 0.15f;
        damage = 20;
        attackInterval = 1.33f;
        attackRangeTiles = 0.6f;
        priority = AttackPriority.First;
    }
}