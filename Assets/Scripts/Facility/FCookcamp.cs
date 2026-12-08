using System.Linq;
using UnityEngine;
public class FCookcamp : Facility
{
    public override void OnCycleBeforeCompleted()
    {
        GameController.Instance.Food += GameController.Instance.Units.OfType<FFarmland>().Count();
    }
}