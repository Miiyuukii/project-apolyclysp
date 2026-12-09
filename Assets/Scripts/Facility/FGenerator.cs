using UnityEngine;
public class FGenerator : Facility
{
    int EnergyGain = 1;
    public override string GetName() => "Generator";
    void Start()
    {
        HP = 50;
        Initialize();
        SetupFriendly();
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