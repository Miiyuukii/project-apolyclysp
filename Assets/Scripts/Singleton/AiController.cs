using System.Collections.Generic;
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

    [SerializeField] Creep[] AllCreeps;
    public List<Creep> SpawnList;

    public int Difficulty = 1;

    float spawnTimer;

    void Start()
    {

    }
}
