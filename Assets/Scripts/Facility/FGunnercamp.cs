using System.Linq;

public class FGunnercamp : Facility
{
    int FoodUse = 1;
    int Energyuse = 1;
    int Gundamage = 10;

    bool IsActive = false;
    float timer;

    public override void Start()
    {
        base.Start();
        if (GameController.Instance.Upgrade.Contains(UpgradeID.IMP_AMMUNITION)) Gundamage += 15;
    }
    public override void OnUpgradeSelected(string upgradeKey)
    {
        if (upgradeKey == UpgradeID.IMP_AMMUNITION) Gundamage += 15;
    }
    public override void OnCycleAfterCompleted()
    {
        if (GameController.Instance.Food - FoodUse > 0 && GameController.Instance.Energy - Energyuse > 0)
        {
            GameController.Instance.Food -= FoodUse;
            GameController.Instance.Energy -= Energyuse;
            IsActive = true;
        }
        else
        {
            IsActive = false;
        }
    }

    void Update()
    {
        if (!IsActive) return;
        timer += GameSystem.DeltaTime;
        if (timer > 1)
        {
            timer = 0;
            DamageEnemy();
        }
    }
    void DamageEnemy()
    {
        int damage = Gundamage + GameController.Instance.Units.OfType<FTrainingcamp>().Count((x) => x.IsActive) * 5;
        // shoot first enemy in lane
    }
}