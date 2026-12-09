using UnityEngine;
using UnityEngine.UI;

public class MoveTool : BaseBehaviour
{
    [SerializeField] Button moveButton;
    public float MoveTimer;
    public bool IsActive;
    public ITileUnit CurrentUnit;


    float timer;
    bool isAvailable;
    Tile hoverTile;
    Tile pickedTile;

    void Start()
    {
        SetupButton();
    }

    void SetupButton()
    {
        moveButton.onClick.RemoveAllListeners();

        moveButton.onClick.AddListener(() =>
        {
            MoveButtonEvent();
        });
    }

    void Update()
    {
        if (!isAvailable) timer += GameSystem.DeltaTime;
        if (timer > MoveTimer && !isAvailable)
        {
            EnableMove();
            timer = 0;
        }
        if (IsActive) hoverTile = GameSystem.GetTileAtMouse();
        else hoverTile = null;
        if (IsActive && GameSystem.IsLeftClicked) MouseClickEvent();
    }

    void MoveButtonEvent()
    {
        if (IsActive)
        {
            pickedTile = null;
            hoverTile = null;
            IsActive = false;
            CurrentUnit = null;
        }
        else
        {
            IsActive = true;
        }
    }

    void MouseClickEvent()
    {
        if (!IsActive) return;
        if (hoverTile != null)
        {
            if (CurrentUnit != null)
            {
                if (hoverTile.CurrentUnit == null)
                {
                    IsActive = false;

                    pickedTile.CurrentUnit.MoveUnit(hoverTile);
                    pickedTile.CurrentUnit = null;

                    CurrentUnit = null;

                    DisableMove();
                }
                else { LogInfo("Tile is occupied."); } // show message box (tile is occupied)
            }
            else
            {
                if (hoverTile.CurrentUnit != null)
                {
                    CurrentUnit = hoverTile.CurrentUnit;
                    pickedTile = hoverTile;
                }
                else { LogInfo("Tile is empty or null."); } // show message box (tile is empty)
            }
        }
    }

    void EnableMove()
    {
        isAvailable = true;
        moveButton.interactable = true;
    }

    void DisableMove()
    {
        isAvailable = false;
        moveButton.interactable = false;
    }
}
