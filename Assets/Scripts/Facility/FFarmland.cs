using UnityEngine;
public class FFarmland : Facility
{
    int FoodGain = 1;
    public override string GetName() => "Farmland";
    void Start()
    {
        HP = 50;
        Initialize();
        SetupFriendly();
        if (GameController.Instance.Upgrade.Contains(UpgradeID.CHEMICAL_FARM)) FoodGain += 1;
    }
    public override void OnUpgradeSelected(string upgradeKey)
    {
        if (upgradeKey == UpgradeID.CHEMICAL_FARM) FoodGain += 1;
    }
    public override void OnCycleBeforeCompleted()
    {
        GameController.Instance.Food += FoodGain;
    }
}