using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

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
        ffAction.performed += OnFF;
        pauseAction.performed += OnPause;
        Tile.OnFacilityChanged += OnFacilityChanged;
    }
    void Update()
    {
        UpdateCycleTimer();
    }

    public int CurrentWave = 0;
    public int Score = 0;
    public int EnemySlain = 0;

    public int Wood = 0;
    public int Energy = 0;
    public int Food = 0;
    public int ResearchPoint = 0;
    public float RefundRate = 0.5f;

    public List<ITileUnit> Units = new List<ITileUnit>();
    public int UnitCount => Units.Count;
    public int UnitCountMax = 8;
    public static Action<Facility, Facility> OnUnitUpdated;
    void OnFacilityChanged(string tileId, Facility oldFacility, Facility newFacility)
    {
        if (oldFacility != null)
        {
            var oldId = oldFacility.GetID();
            Units.RemoveAll(x => x != null && x.GetID() == oldId);
        }

        if (newFacility != null)
        {
            Units.Add(newFacility);
        }

        OnUnitUpdated?.Invoke(oldFacility, newFacility);
    }

    public float GameSpeed = 1;
    InputAction ffAction = new InputAction(binding: "<Keyboard>/e");
    void OnFF(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        HandleFF();
    }
    public void HandleFF()
    {
        switch (GameSpeed)
        {
            case 1:
                {
                    GameSpeed = 1.5f;
                    break;
                }
            case 1.5f:
                {
                    GameSpeed = 0.75f;
                    break;
                }
            case 0.75f:
                {
                    GameSpeed = 1f;
                    break;
                }
            default:
                {
                    GameSpeed = 1f;
                    break;
                }
        }
    }

    public bool IsPaused = false;
    InputAction pauseAction = new InputAction(binding: "<Keyboard>/space");
    void OnPause(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        HandlePause();
    }
    public void HandlePause()
    {
        if (IsPaused) IsPaused = false;
        else IsPaused = true;
    }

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
        foreach (var u in Units)
        {
            u.OnCycleBeforeCompleted();
        }
        yield return new WaitForEndOfFrame();
        foreach (var u in Units)
        {
            u.OnCycleCompleted();
        }
        yield return new WaitForEndOfFrame();
        foreach (var u in Units)
        {
            u.OnCycleAfterCompleted();
        }
    }

    public static Action<string> OnUpgradeSelected;
    public readonly List<string> Upgrade = new List<string>();
    public void AddUpgrade(string upgradeKey)
    {
        Upgrade.Add(upgradeKey);
        UpgradeSelected(upgradeKey);
        OnUpgradeSelected?.Invoke(upgradeKey);
    }
    void UpgradeSelected(string upgradeKey)
    {

    }

    public static Action OnGameOver;
    public void HandleGameOver()
    {
        IsPaused = true;
        OnGameOver?.Invoke();
    }
}