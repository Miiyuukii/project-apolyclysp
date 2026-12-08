using UnityEngine;
public class FTreeyard : Facility
{
    int WoodGain = 1;
    public override void Start()
    {
        base.Start();
        if (GameController.Instance.Upgrade.Contains(UpgradeID.CHEMICAL_FARM)) WoodGain += 1;
    }
    public override void OnUpgradeSelected(string upgradeKey)
    {
        if (upgradeKey == UpgradeID.CHEMICAL_FARM) WoodGain += 1;
    }
    public override void OnCycleBeforeCompleted()
    {
        GameController.Instance.Wood += WoodGain;
    }
}