using System;
using System.Collections;
using System.Linq;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
public abstract class Facility : BaseBehaviour, ITileUnit
{
    protected int HP { get => _hp; set => _hp = value; }
    [SerializeField] int _hp;
    public bool AllowMove { get => _allowMove; private set => _allowMove = value; }
    [SerializeField] bool _allowMove;
    public bool AllowDestroy { get => _allowDestroy; private set => _allowDestroy = value; }
    [SerializeField] bool _allowDestroy;
    public bool AllowRepair { get => _allowRepair; private set => _allowRepair = value; }
    [SerializeField] bool _allowRepair;
    public int Wood { get => _wood; private set => _wood = value; }
    [SerializeField] int _wood;
    public int Food { get => _food; private set => _food = value; }
    [SerializeField] int _food;
    public int Energy { get => _energy; private set => _energy = value; }
    [SerializeField] int _energy;

    public Sprite GetSprite;
    SpriteRenderer spriteRenderer;
    BoxCollider2D col;

    public Tile tile = null;
    public string ID { get; private set; }

    int MaxHP;

    AudioSource a;
    [SerializeField] AudioClip hurt;

    public virtual void Initialize()
    {
        MaxHP = HP;
        GameController.OnUpgradeSelected += OnUpgradeSelected;

        spriteRenderer = GetComponent<SpriteRenderer>();
        col = GetComponent<BoxCollider2D>();

        spriteRenderer.sprite = GetSprite;
        col.isTrigger = true;
        col.size = new Vector2(0.667f, 0.667f);

        ID = GameSystem.GenerateRandomString(8);

        a = GetComponent<AudioSource>();
        a.volume = 0.2f;
    }

    public virtual void Update()
    {
        if (tile == null) tile = GetComponentInParent<Tile>();
    }

    public virtual void OnDestroy()
    {
        GameController.OnUpgradeSelected -= OnUpgradeSelected;
    }

    public virtual void MoveUnit(Tile targetTile)
    {
        targetTile.CurrentUnit = this;
    }
    public virtual void DestroyUnit()
    {
        var returnPrice = GameSystem.CalculateRefund((Wood, Food, Energy), GameController.Instance.RefundRate);
        GameController.Instance.Wood += returnPrice.Wood;
        GameController.Instance.Food += returnPrice.Food;
        GameController.Instance.Energy += returnPrice.Energy;
        tile.CurrentUnit = null;
    }
    public virtual void RepairUnit()
    {
        var hpMissing = (float)MaxHP / (float)HP;
        var price = GameSystem.CalculateRepair((Wood, Food, Energy), hpMissing);
        GameController.Instance.Wood -= price.Wood;
        GameController.Instance.Food -= price.Food;
        GameController.Instance.Energy -= price.Energy;
    }

    public abstract string GetName();
    public string GetID() => ID;
    public virtual void CalculateDamage(int amount)
    {
        HP -= amount;
        StartCoroutine(nameof(Fade));
        a.PlayOneShot(hurt);
        if (HP <= 0)
        {
            HP = 0;
            tile.CurrentUnit = null;
        }
    }

    IEnumerator Fade()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.13f);
        spriteRenderer.color = Color.white;
    }

    public virtual void OnUpgradeSelected(string upgradeKey) { }
    public virtual void OnCycleBeforeCompleted() { }
    public virtual void OnCycleCompleted() { }
    public virtual void OnCycleAfterCompleted() { }

    protected void SetupFriendly()
    {
        AllowMove = true;
        AllowRepair = true;
        AllowDestroy = true;
    }
    protected void SetupEnemy()
    {
        AllowMove = false;
        AllowRepair = false;
        AllowDestroy = false;
    }
}