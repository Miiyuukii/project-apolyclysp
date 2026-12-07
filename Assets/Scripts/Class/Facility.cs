public abstract class Facility : BaseBehaviour, ITileUnit
{
    protected int HP;
    protected bool AllowMove;
    protected bool AllowDestroy;
    protected bool AllowRepair;
    public abstract void MoveUnit();
    public abstract void DestroyUnit();
    public abstract void RepairUnit();
    public abstract void OnCycleCompleted();
}