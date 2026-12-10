public class FFacilityWall : Facility
{
    public override string GetName() => "Facility Wall";

    void Start()
    {
        HP = 250;
        Initialize();
    }
}