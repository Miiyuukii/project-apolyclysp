using UnityEngine;
public class WalkerVariant3 : Creep
{
    [Header("Special Drop")]
    [SerializeField] private int minCurrencyDrop = 5;
    [SerializeField] private int maxCurrencyDrop = 15;

    protected virtual void Reset()
    {
        maxHP = 100;
        moveSpeed = 0.3f;
        damage = 10;
        attackInterval = 2.66f;
        attackRangeTiles = 0.5f;
        priority = AttackPriority.First;
    }

    protected override void Die()
    {
        DropRandomCurrency();
        base.Die();
    }

    private void DropRandomCurrency()
    {
        if (GameController.Instance == null) return;

        int amount = Random.Range(minCurrencyDrop, maxCurrencyDrop + 1);
        int currencyType = Random.Range(0, 3);

        switch (currencyType)
        {
            case 0:
                GameController.Instance.Wood += amount;
                break;
            case 1:
                GameController.Instance.Food += amount;
                break;
            case 2:
                GameController.Instance.Energy += amount;
                break;
        }
    }
}