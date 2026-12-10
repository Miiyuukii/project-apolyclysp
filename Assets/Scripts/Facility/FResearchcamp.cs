using UnityEngine;

public class FResearchcamp : Facility
{
    [SerializeField] float baseTimer;
    bool isActive;
    float mult = 1;
    float timer;
    int count;

    int FoodUse = 1;
    int Energyuse = 1;

    public override string GetName() => "Research Camp";

    void Start()
    {
        HP = 50;
        Initialize();
        SetupFriendly();
        if (GameController.Instance.Upgrade.Contains(UpgradeID.WORKFLOWS_OVERHAUL)) mult -= 1;
    }

    public override void Update()
    {
        base.Update();

        if (isActive)
        {
            timer += GameSystem.DeltaTime;
            if (timer > baseTimer * ((float)count * 0.3f) * mult)
            {
                GameController.Instance.ResearchPoint += 1;
                count++;
                isActive = false;
            }
        }
    }

    public override void OnCycleAfterCompleted()
    {
        if (isActive) return;
        if (GameController.Instance.Food - FoodUse > 0 && GameController.Instance.Energy - Energyuse > 0)
        {
            GameController.Instance.Food -= FoodUse;
            GameController.Instance.Energy -= Energyuse;
            isActive = true;
        }
        else
        {
            isActive = false;
        }
    }

    public override void OnUpgradeSelected(string upgradeKey)
    {
        if (upgradeKey == UpgradeID.WORKFLOWS_OVERHAUL) mult -= .1f;
    }
}
