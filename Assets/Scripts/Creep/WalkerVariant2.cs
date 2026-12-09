public class WalkerVariant2 : Creep
{
    protected virtual void Reset()
    {
        maxHP = 75;
        moveSpeed = 0.3f;
        damage = 10;
        attackInterval = 2.66f;
        attackRangeTiles = 0.5f;
        priority = AttackPriority.First;
    }
}