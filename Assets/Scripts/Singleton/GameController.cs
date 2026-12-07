using System;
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

    public int CurrentWave = 0;
    public int Score = 0;

    public int Wood;
    public int Energy;
    public int Food;

    public int PlayerHP;

    public List<ITileUnit> Units;
    public int UnitCount => Units.Count;
    public int UnitCountMax;

    public float GameSpeed;
    public bool IsPaused;
}