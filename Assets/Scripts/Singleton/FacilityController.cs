using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class FacilityController : BaseBehaviour
{
    public static FacilityController Instance { get; private set; }
    public FacilityInfo CurrentFacility { get => selectedFacility; }
    void Awake()
    {
        if (Instance != this && Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        if (Instance == null) Instance = this;
    }

    Color EMPTYCOLOR = new Color(0, 0, 0, 0);
    Color TRANSPARENTCOLOR = new Color(1, 1, 1, 0.7f);
    FacilityInfo selectedFacility;
    SpriteRenderer spriteAtMouse;
    Tile hoverTile;

    void Start()
    {
        spriteAtMouse = GetComponentInChildren<SpriteRenderer>();
        if (spriteAtMouse == null)
        {
            var g = new GameObject();
            g.transform.parent = transform;
            spriteAtMouse = g.AddComponent<SpriteRenderer>();
            g.transform.localScale = new Vector3(2, 2, 2);
            spriteAtMouse.sortingOrder = 999;
        }
    }

    void Update()
    {
        if (selectedFacility != null)
        {
            if (!GameSystem.HaveEnoughFund(selectedFacility)) selectedFacility = null;
        }
        hoverTile = GameSystem.GetTileAtMouse();
        spriteAtMouse.gameObject.transform.position = GameSystem.MousePositionInWorld;

        if (selectedFacility == null)
        {
            spriteAtMouse.color = EMPTYCOLOR;
            return;
        }

        spriteAtMouse.sprite = selectedFacility.FacilityIcon;
        spriteAtMouse.color = TRANSPARENTCOLOR;

        if (hoverTile == null)
        {
            return;
        }

        if (hoverTile.CurrentUnit == null)
        {
            spriteAtMouse.gameObject.transform.position = hoverTile.GetTilePosition();
        }

        int currentCount = GameController.Instance.Units.Count(x =>
         x != null && selectedFacility.facility != null &&
         selectedFacility.facility.GetType().IsInstanceOfType(x));

        int maxCount = GameSystem.MaxUnitCount(selectedFacility.facility);
        bool underUnitCap = maxCount <= GameController.Instance.UnitCountMax || currentCount < maxCount;

        bool canPlace =
            underUnitCap &&
            hoverTile.CurrentUnit == null &&
            GameController.Instance.Wood >= selectedFacility.Wood &&
            GameController.Instance.Food >= selectedFacility.Food &&
            GameController.Instance.Energy >= selectedFacility.Energy;

        if (GameSystem.IsLeftClicked && canPlace)
        {
            GameController.Instance.Wood -= selectedFacility.Wood;
            GameController.Instance.Food -= selectedFacility.Food;
            GameController.Instance.Energy -= selectedFacility.Energy;

            var placedFacility = Instantiate(selectedFacility.facility, hoverTile.transform);
            selectedFacility = null;
            spriteAtMouse.color = EMPTYCOLOR;

            hoverTile.CurrentUnit = placedFacility;
        }
        else
        {
            // message box (Not enough materials.)
        }
    }

    public void SetFacility(FacilityInfo f) => selectedFacility = f;
}
