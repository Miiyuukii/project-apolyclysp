using System;
using UnityEngine;
using UnityEngine.InputSystem;

public static class GameSystem
{
    public static float DeltaTime => GameController.Instance.IsPaused ? 0 : GameController.Instance.GameSpeed * Time.deltaTime;
    public static float FixedTime => GameController.Instance.IsPaused ? 0 : GameController.Instance.GameSpeed * Time.fixedDeltaTime;
    public static Tile GetTileAtMouse()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePos);

        RaycastHit2D hit = Physics2D.GetRayIntersection(ray);
        var col = hit.collider;
        var tile = col.gameObject.GetComponent<Tile>();

        if (col != null && tile != null) return tile;
        return null;
    }

    public static (int Wood, int Food, int Energy) CalculateRepair((int Wood, int Food, int Energy) Price, float hpMising)
    {
        var mult = hpMising * 0.75f;
        return ((int)Math.Ceiling(Price.Wood * mult), (int)Math.Ceiling(Price.Food * mult), (int)Math.Ceiling(Price.Energy * mult));
    }
    public static (int Wood, int Food, int Energy) CalculateRefund((int Wood, int Food, int Energy) Price, float ReturnRate)
    {
        var mult = ReturnRate;
        return ((int)Math.Ceiling(Price.Wood * mult), (int)Math.Ceiling(Price.Food * mult), (int)Math.Ceiling(Price.Energy * mult));
    }
}

public static class UpgradeID
{
    /// <summary>
    /// Unlock Barn Facility
    /// </summary>
    public const string BARN = "barn";
    /// <summary>
    /// Unlock Training Camp Facility
    /// </summary>
    public const string TRAINING_CAMP = "trainingcamp";
    /// <summary>
    /// Unlock Trap
    /// </summary>
    public const string TRAP = "trap";
    /// <summary>
    /// Unlock Barrier
    /// </summary>
    public const string BARRIER = "barrier";
    /// <summary>
    /// Increase return cost from demolish a facility by 25%
    /// </summary>
    public const string IMP_DEMOLITION = "improveddemolition";
    /// <summary>
    /// Increase gun damage by 15
    /// </summary>
    public const string IMP_AMMUNITION = "improvedammunition";
    /// <summary>
    /// Reduce research time by 10%
    /// </summary>
    public const string WORKFLOWS_OVERHAUL = "workflowsoverhaul";
    /// <summary>
    /// Increase output from Farmland, Treeyard by 1
    /// </summary>
    public const string CHEMICAL_FARM = "chemfarm";
    /// <summary>
    /// Increase energy gain from Generator by 1
    /// </summary>
    public const string ENERGY_EFF = "energyefficiency";
    /// <summary>
    /// Reduce move tool cooldown by 0.5s
    /// </summary>
    public const string RELOC_PLAN = "relocationplan";
    /// <summary>
    /// Increase facility count by 1
    /// </summary>
    public const string STRONGHOLD_MAPPING = "strongholdmapping";
    /// <summary>
    /// Improve Barrier durability by 25 hp
    /// </summary>
    public const string DURABLE_BARRIER = "durablebarrier";
    /// <summary>
    /// Improve Trap ability by 25 damages
    /// </summary>
    public const string STRONGER_TRAP = "strongertrap";
    /// <summary>
    /// Improve Cook Camp output by 1
    /// </summary>
    public const string BETTER_APPLIANCE = "betterappliance";
    /// <summary>
    /// Can repair a facility
    /// </summary>
    public const string ENGI_TRAINING = "engineertraining";
    /// <summary>
    /// Unlock Watchtower
    /// </summary>
    public const string WATCHTOWER = "watchtower";
    /// <summary>
    /// Unlock Facility Wall
    /// </summary>
    public const string PROTECTOR = "protector";
    /// <summary>
    /// Increase Generator limit by 1
    /// </summary>
    public const string SOLAR_POWER = "solarpower";
    /// <summary>
    /// Unlock Wind Turbine
    /// </summary>
    public const string WIND_POWER = "windpower";
}
