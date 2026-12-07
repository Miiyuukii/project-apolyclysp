using UnityEngine;

public class Tile : BaseBehaviour
{
    [SerializeField] int TileID;
    [SerializeField] Vector2 TilePos;

    public ITileUnit CurrentUnit { get; set; }

    public int GetTileID() => TileID;
    public Vector2 GetTilePosition() => TilePos;
}
