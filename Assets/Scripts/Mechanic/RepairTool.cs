using UnityEngine.UI;
using UnityEngine;

public class RepairTool : BaseBehaviour
{
    [SerializeField] Button repairButton;
    public bool IsActive;

    Tile hoverTile;

    void Start()
    {
        SetupButton();
    }

    void SetupButton()
    {
        repairButton.onClick.RemoveAllListeners();

        repairButton.onClick.AddListener(() =>
        {
            RepairButtonEvent();
        });
    }

    void Update()
    {
        if (IsActive) hoverTile = GameSystem.GetTileAtMouse();
        if (IsActive && GameSystem.IsLeftClicked) MouseClickEvent();
    }

    void MouseClickEvent()
    {
        if (IsActive && hoverTile != null)
        {
            if (hoverTile.CurrentUnit != null)
            {
                hoverTile.CurrentUnit.RepairUnit();
            }
            else { LogInfo("Tile is empty"); } // show message box (tile is empty)
        }
    }

    void RepairButtonEvent()
    {
        if (IsActive)
        {
            hoverTile = null;
            IsActive = false;
        }
        else
        {
            IsActive = true;
        }
    }
}
