using System.Linq;
using UnityEngine;
public class FCookcamp : Facility
{
    public override string GetName() => "Cook Camp";
    void Start()
    {
        HP = 75;
        Initialize();
        SetupFriendly();
    }
    public override void OnCycleBeforeCompleted()
    {
        GameController.Instance.Food += GameController.Instance.Units.OfType<FFarmland>().Count();
    }
}