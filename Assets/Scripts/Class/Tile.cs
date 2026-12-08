using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Tile : BaseBehaviour
{
    public Facility CurrentUnit { get; set; }

    public string GetTileID() => transform.parent.name + gameObject.name;
    public Vector2 GetTilePosition() => transform.position;

    BoxCollider2D col;

    void Start()
    {
        col = GetComponent<BoxCollider2D>();
        col.isTrigger = true;
    }
}
