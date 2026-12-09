public class FTrainingcamp : Facility
{
    public bool IsActive = false;
    int Fooduse = 1;
    int Energyuse = 1;

    public override string GetName() => "Training Camp";
    void Start()
    {
        HP = 75;
        Initialize();
        SetupFriendly();
    }
    public override void OnCycleAfterCompleted()
    {
        if (GameController.Instance.Food - Fooduse > 0 && GameController.Instance.Energy - Energyuse > 0)
        {
            GameController.Instance.Food -= Fooduse;
            GameController.Instance.Energy -= Energyuse;
            IsActive = true;
        }
        else
        {
            IsActive = false;
        }
    }
}