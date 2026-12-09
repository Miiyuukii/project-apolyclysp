using System;
using UnityEngine;
using UnityEngine.InputSystem;

public static class GameSystem
{
    /// 
    /// Game system
    /// 
    public static float DeltaTime => GameController.Instance.IsPaused ? 0 : GameController.Instance.GameSpeed * Time.deltaTime;
    public static float FixedTime => GameController.Instance.IsPaused ? 0 : GameController.Instance.GameSpeed * Time.fixedDeltaTime;
    private static readonly Collider2D[] _hitResults = new Collider2D[1];
    public static Tile GetTileAtMouse()
    {
        // 1. Convert mouse screen position to actual 2D world coordinates
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(MousePosition);

        // 2. Configure filter to hit triggers on layer 6
        ContactFilter2D filter = new ContactFilter2D();
        filter.SetLayerMask(1 << 6);
        filter.useTriggers = true;

        // 3. Check the single point under the mouse
        if (Physics2D.OverlapPoint(worldPos, filter, _hitResults) > 0)
        {
            if (_hitResults[0].TryGetComponent<Tile>(out var tile))
            {
                return tile;
            }
        }

        return null;
    }
    public static int MaxUnitCount(Facility facility)
    {
        if (facility.GetType() == typeof(FGenerator) && GameController.Instance.Upgrade.Contains(UpgradeID.SOLAR_POWER)) return 4;
        return 3;
    }
    private const string Glyphs = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    public static string GenerateRandomString(int length)
    {
        char[] chars = new char[length];
        for (int i = 0; i < length; i++)
        {
            chars[i] = Glyphs[UnityEngine.Random.Range(0, Glyphs.Length)];
        }
        return new string(chars);
    }

    /// 
    /// Calculation
    /// 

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
    public static bool HaveEnoughFund(FacilityInfo facilityInfo)
    {
        if (facilityInfo.Wood > GameController.Instance.Wood) return false;
        if (facilityInfo.Energy > GameController.Instance.Energy) return false;
        if (facilityInfo.Food > GameController.Instance.Food) return false;
        return true;
    }

    ///
    /// Mouse Section
    /// 

    public static Vector2 MousePosition =>
        Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;

    public static Vector2 MousePositionInWorld =>
        Camera.main != null ? (Vector2)Camera.main.ScreenToWorldPoint(MousePosition) : Vector2.zero;

    public static bool IsLeftClicked => Mouse.current.leftButton.wasPressedThisFrame;
    public static bool IsRightClicked => Mouse.current.rightButton.wasPressedThisFrame;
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
