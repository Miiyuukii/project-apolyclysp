using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AiController : BaseBehaviour
{
    public static AiController Instance { get; private set; }

    void Awake()
    {
        if (Instance != this && Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        if (Instance == null) Instance = this;
    }

    [Header("Creep Prefabs & Active Tracking")]
    [SerializeField] private Creep[] AllCreeps;
    public List<Creep> SpawnList = new List<Creep>();

    [Header("6-Lane Setup")]
    [SerializeField] private Transform[] laneSpawnPoints;
    [SerializeField] private float tileSize = 1f;

    [Header("Regular Wave (Every 6s, Prolonged)")]
    public int Difficulty = 1;
    [SerializeField] private float waveInterval = 6f;
    [SerializeField] private int baseWaveSize = 1;
    [SerializeField] private int maxProlongBonus = 5;
    [SerializeField] private int maxActiveCreeps = 40;

    [Header("Big Wave (1:30 - 3:00)")]
    [SerializeField] private float bigWaveWindowStart = 90f;     // 1:30
    [SerializeField] private float bigWaveForceTime = 180f;      // 3:00
    [SerializeField] private float bigWaveDefeatThreshold = 0.80f; // 80% defeated
    [SerializeField] private int bigWaveSize = 8;

    [Header("Big Wave Supply Rewards")]
    [SerializeField] private int bigWaveWood = 25;
    [SerializeField] private int bigWaveFood = 25;
    [SerializeField] private int bigWaveEnergy = 15;

    [Header("Score Values")]
    [SerializeField] private int normalKillScore = 10;
    [SerializeField] private int eliteKillScore = 50;
    [SerializeField] private int bossKillScore = 100;
    [SerializeField] private int waveClearScore = 50;

    private float elapsedMatchTime;
    private float waveTimer;
    private int waveNumber;

    private int currentWaveSpawnedCount;
    private int currentWaveDefeatedCount;
    private bool bigWaveTriggered;
    private bool waveActive;
    private bool currentWaveIsBigWave;

    public int LaneCount => laneSpawnPoints != null ? laneSpawnPoints.Length : 6;

    void Start()
    {
        elapsedMatchTime = 0f;
        waveTimer = 0f;
        waveNumber = 0;
        currentWaveSpawnedCount = 0;
        currentWaveDefeatedCount = 0;
        bigWaveTriggered = false;
        waveActive = false;
        currentWaveIsBigWave = false;
    }

    void Update()
    {
        float dt = GameSystem.DeltaTime;
        if (dt <= 0f) return;

        elapsedMatchTime += dt;
        waveTimer += dt;

        if (!bigWaveTriggered && elapsedMatchTime >= bigWaveWindowStart)
        {
            float defeatRatio = currentWaveSpawnedCount > 0
                ? (float)currentWaveDefeatedCount / currentWaveSpawnedCount
                : 1f;

            bool reachedEightyPercent = defeatRatio >= bigWaveDefeatThreshold;
            bool forcedAtThreeMinutes = elapsedMatchTime >= bigWaveForceTime;

            if (reachedEightyPercent || forcedAtThreeMinutes)
            {
                TriggerBigWave();
            }
        }

        if (waveTimer >= waveInterval)
        {
            waveTimer -= waveInterval;
            SpawnRegularWave();
        }
    }

    private void SpawnRegularWave()
    {
        waveNumber++;
        waveActive = true;
        currentWaveIsBigWave = false;

        int prolongBonus = Mathf.Min((waveNumber - 1) / 3, maxProlongBonus);
        int countToSpawn = baseWaveSize + prolongBonus;

        currentWaveSpawnedCount = 0;
        currentWaveDefeatedCount = 0;

        SpawnCreepsAcrossLanes(countToSpawn, forceBossOrElite: false);
    }

    private void TriggerBigWave()
    {
        bigWaveTriggered = true;
        waveNumber++;
        waveActive = true;
        currentWaveIsBigWave = true;

        GiveBigWaveSupplies();

        currentWaveSpawnedCount = 0;
        currentWaveDefeatedCount = 0;

        SpawnCreepsAcrossLanes(bigWaveSize, forceBossOrElite: true);
    }

    public void OnCreepDied(Creep creep)
    {
        if (creep == null) return;

        SpawnList.Remove(creep);
        currentWaveDefeatedCount++;

        int killPoints = creep.Tier switch
        {
            EnemyTier.Normal => normalKillScore,
            EnemyTier.Elite => eliteKillScore,
            EnemyTier.Boss => bossKillScore,
            _ => normalKillScore
        };

        AddScore(killPoints);
        GameController.Instance.EnemySlain++;
        CheckWaveCleared();
    }

    private void CheckWaveCleared()
    {
        if (!waveActive) return;

        if (currentWaveSpawnedCount > 0 && currentWaveDefeatedCount >= currentWaveSpawnedCount && SpawnList.Count == 0)
        {
            waveActive = false;

            if (GameController.Instance != null)
            {
                GameController.Instance.CurrentWave++;
            }

            AddScore(waveClearScore);
        }
    }

    private void GiveBigWaveSupplies()
    {
        if (GameController.Instance == null) return;

        GameController.Instance.Wood += bigWaveWood;
        GameController.Instance.Food += bigWaveFood;
        GameController.Instance.Energy += bigWaveEnergy;
    }

    private void SpawnCreepsAcrossLanes(int count, bool forceBossOrElite)
    {
        if (AllCreeps == null || AllCreeps.Length == 0) return;
        if (laneSpawnPoints == null || laneSpawnPoints.Length == 0) return;

        int laneCursor = UnityEngine.Random.Range(0, laneSpawnPoints.Length);

        for (int i = 0; i < count; i++)
        {
            if (SpawnList.Count >= maxActiveCreeps) break;

            int lane = (laneCursor + i) % laneSpawnPoints.Length;
            Creep prefab = PickCreep(i == count - 1 && forceBossOrElite);
            if (prefab == null) continue;

            Creep spawned = Instantiate(prefab, laneSpawnPoints[lane].position, Quaternion.identity);
            spawned.Initialize(lane, tileSize);
            SpawnList.Add(spawned);
            currentWaveSpawnedCount++;
        }
    }

    private Creep PickCreep(bool includeHeavy)
    {
        int unlockedCount = Mathf.Clamp(2 + Difficulty + (waveNumber / 4), 1, AllCreeps.Length);
        if (includeHeavy)
        {
            unlockedCount = AllCreeps.Length;
        }

        int idx = UnityEngine.Random.Range(0, unlockedCount);
        return AllCreeps[idx];
    }

    private void AddScore(int points)
    {
        if (GameController.Instance == null || points == 0) return;
        GameController.Instance.Score += points;
    }
}