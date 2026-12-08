using System;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
public abstract class Facility : BaseBehaviour, ITileUnit
{
    protected int HP { get => _hp; set => _hp = value; }
    [SerializeField] int _hp = 0;
    protected bool AllowMove { get => _allowMove; private set => _allowMove = value; }
    [SerializeField] bool _allowMove;
    protected bool AllowDestroy { get => _allowDestroy; private set => _allowDestroy = value; }
    [SerializeField] bool _allowDestroy;
    protected bool AllowRepair { get => _allowRepair; private set => _allowRepair = value; }
    [SerializeField] bool _allowRepair;
    protected int Wood { get => _wood; private set => _wood = value; }
    [SerializeField] int _wood;
    protected int Food { get => _food; private set => _food = value; }
    [SerializeField] int _food;
    protected int Energy { get => _energy; private set => _energy = value; }
    [SerializeField] int _energy;

    [SerializeField] Sprite sprite;
    SpriteRenderer spriteRenderer;
    BoxCollider2D col;

    int MaxHP;
    public virtual void Start()
    {
        MaxHP = HP;
        GameController.OnUpgradeSelected += OnUpgradeSelected;

        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = sprite;
        col = GetComponent<BoxCollider2D>();
        col.isTrigger = true;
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
        Destroy(gameObject);
    }
    public virtual void RepairUnit()
    {
        var hpMissing = (float)MaxHP / (float)HP;
        var price = GameSystem.CalculateRepair((Wood, Food, Energy), hpMissing);
        GameController.Instance.Wood -= price.Wood;
        GameController.Instance.Food -= price.Food;
        GameController.Instance.Energy -= price.Energy;
    }

    public virtual void OnUpgradeSelected(string upgradeKey) { }
    public virtual void OnCycleBeforeCompleted() { }
    public virtual void OnCycleCompleted() { }
    public virtual void OnCycleAfterCompleted() { }
}