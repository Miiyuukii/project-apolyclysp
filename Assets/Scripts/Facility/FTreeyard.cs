using UnityEngine;
public class FTreeyard : Facility
{
    int WoodGain = 1;
    public override string GetName() => "Treeyard";
    void Start()
    {
        HP = 50;
        Initialize();
        SetupFriendly();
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