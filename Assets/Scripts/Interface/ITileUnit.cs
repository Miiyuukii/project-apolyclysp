public interface ITileUnit
{
    void MoveUnit(Tile targetTile);
    void DestroyUnit();
    void RepairUnit();

    void OnCycleBeforeCompleted();
    void OnCycleCompleted();
    void OnCycleAfterCompleted();
}
