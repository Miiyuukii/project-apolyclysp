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

public abstract class Creep : BaseBehaviour
{
    protected int HP;
    protected float Speed;
    protected int Damage;
    protected CreepState State;
    protected AttackPriority Priority;

    public abstract void Move();
    public abstract void Attack();
}
