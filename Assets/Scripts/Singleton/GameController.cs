using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : BaseBehaviour
{
    public static GameController Instance { get; private set; }

    void Awake()
    {
        if (Instance != this && Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        if (Instance == null) Instance = this;
    }
    void Start()
    {

    }
    void Update()
    {
        UpdateCycleTimer();
    }

    public int CurrentWave = 0;
    public int Score = 0;

    public int Wood = 0;
    public int Energy = 0;
    public int Food = 0;
    public float RefundRate = 0.5f;

    public List<ITileUnit> Units;
    public int UnitCount => Units.Count;
    public int UnitCountMax = 8;

    public float GameSpeed = 1;
    public bool IsPaused = false;

    public Camera Camara;

    /// <summary>
    /// Action that do before cycle completed (gain food, wood, energy)
    /// </summary>
    public static Action OnCycleBeforeCompleted;
    /// <summary>
    /// Action that do when cycle completed (update cycle event)
    /// </summary>
    public static Action OnCycleCompleted;
    /// <summary>
    /// Action that do after cycle completed
    /// </summary>
    public static Action OnCycleAfterCompleted;
    float cycleTimer;
    void UpdateCycleTimer()
    {
        if (cycleTimer > 6.67f)
        {
            StartCoroutine(nameof(CycleUpdate));
            cycleTimer = 0f;
        }
        cycleTimer += GameSystem.DeltaTime;
    }
    IEnumerator CycleUpdate()
    {
        foreach (var u in Units) u.OnCycleBeforeCompleted();
        yield return new WaitForEndOfFrame();
        foreach (var u in Units) u.OnCycleCompleted();
        yield return new WaitForEndOfFrame();
        foreach (var u in Units) u.OnCycleAfterCompleted();
    }

    public static Action<string> OnUpgradeSelected;
    public readonly List<string> Upgrade = new List<string>();
    public void AddUpgrade(string upgradeKey)
    {
        Upgrade.Add(upgradeKey);
        OnUpgradeSelected?.Invoke(upgradeKey);
    }
}