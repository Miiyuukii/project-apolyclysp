using UnityEngine;
using UnityEngine.UI;

public class DemolishTool : BaseBehaviour
{
    [SerializeField] Button demolishButton;
    public bool IsActive;

    Tile hoverTile;

    void Start()
    {
        SetupButton();
    }

    void SetupButton()
    {
        demolishButton.onClick.RemoveAllListeners();

        demolishButton.onClick.AddListener(() =>
        {
            DemolishButtonEvent();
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
                hoverTile.CurrentUnit.DestroyUnit();
                hoverTile.CurrentUnit = null;
                IsActive = false;
            }
            else { LogInfo("Tile is empty"); } // show message box (tile is empty)
        }
    }

    void DemolishButtonEvent()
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
