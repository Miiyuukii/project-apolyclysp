public class ShooterVariant2 : ShooterVariant1
{
    protected override void Reset()
    {
        maxHP = 50;
        moveSpeed = 0.35f;
        damage = 20;
        attackInterval = 1.33f;
        attackRangeTiles = 1f;
        priority = AttackPriority.First;
    }
}