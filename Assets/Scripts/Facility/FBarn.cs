public class FBarn : Facility
{
    int Fooduse = 2;
    int Energyuse = 1;

    int Foodgain = 3;
    bool IsActive = false;

    public override string GetName() => "Barn";
    void Start()
    {
        HP = 50;
        Initialize();
        SetupFriendly();
    }
    public override void OnCycleBeforeCompleted()
    {
        if (IsActive) GameController.Instance.Food += Foodgain;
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