public class FBarrier : Facility
{
    public override string GetName() => "Barrier";

    void Start()
    {
        if (GameController.Instance.Upgrade.Contains(UpgradeID.DURABLE_BARRIER)) HP = 175;
        else HP = 150;
        Initialize();
    }

    public override void OnUpgradeSelected(string upgradeKey)
    {
        if (GameController.Instance.Upgrade.Contains(UpgradeID.DURABLE_BARRIER)) HP = 175;
    }
}