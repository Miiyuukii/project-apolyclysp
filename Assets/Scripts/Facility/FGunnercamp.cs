using System.Linq;
using UnityEngine;

public class FGunnercamp : Facility
{
    int FoodUse = 1;
    int Energyuse = 1;
    int Gundamage = 10;

    bool IsActive = false;
    float timer;

    [SerializeField] GameObject prefabProjectile;

    public override string GetName() => "Gunner Camp";

    void Start()
    {
        HP = 75;
        Initialize();
        SetupFriendly();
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

    public override void Update()
    {
        base.Update();
        if (!IsActive) return;
        timer += GameSystem.DeltaTime;
        if (timer > 1f)
        {
            timer = 0f;
            DamageEnemy();
        }
    }
    void DamageEnemy()
    {
        int damage = Gundamage + GameController.Instance.Units.OfType<FTrainingcamp>().Count((x) => x.IsActive) * 5;
        var p = Instantiate(prefabProjectile);
        p.transform.position = transform.position;
        p.GetComponent<FacilityProjectile>().Damage = Gundamage;
    }
}