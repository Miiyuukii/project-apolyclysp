public interface ITileUnit
{
    string GetName();

    void MoveUnit(Tile targetTile);
    void DestroyUnit();
    void RepairUnit();
    string GetID();

    /// <summary>
    /// Action that do before cycle completed (gain food, wood, energy etc.)
    /// </summary>
    void OnCycleBeforeCompleted();
    /// <summary>
    /// Action that do when cycle completed (update cycle event)
    /// </summary>
    void OnCycleCompleted();
    /// <summary>
    /// Action that do after cycle completed (use food, wood, energy, etc.)
    /// </summary>
    void OnCycleAfterCompleted();
}
