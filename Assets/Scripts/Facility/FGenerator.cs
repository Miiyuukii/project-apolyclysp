using UnityEngine;
public class FGenerator : Facility
{
    int EnergyGain = 1;
    public override void Start()
    {
        base.Start();
        if (GameController.Instance.Upgrade.Contains(UpgradeID.ENERGY_EFF)) EnergyGain += 1;
    }
    public override void OnUpgradeSelected(string upgradeKey)
    {
        if (upgradeKey == UpgradeID.ENERGY_EFF) EnergyGain += 1;
    }
    public override void OnCycleBeforeCompleted()
    {
        GameController.Instance.Energy += EnergyGain;
    }
}