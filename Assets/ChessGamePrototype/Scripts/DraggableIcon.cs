using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class DraggableIcon : MonoBehaviour
{
    public PieceType type;

    bool dragging = false;
    Vector3 offset;
    Vector3 originalPos;

    void OnMouseDown()
    {
        dragging = true;
        originalPos = transform.position;
        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        offset = transform.position - new Vector3(mouseWorld.x, mouseWorld.y, 0);

        // raise sorting order while dragging
        var sr = GetComponent<SpriteRenderer>();
        sr.sortingOrder = 100;
    }

    void OnMouseDrag()
    {
        if (!dragging) return;
        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        transform.position = new Vector3(mouseWorld.x, mouseWorld.y, 0) + offset;
    }

    void OnMouseUp()
    {
        if (!dragging) return;
        dragging = false;

        // raycast at mouse position to find tile
        Vector2 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(mouseWorld, Vector2.zero);

        if (hit.collider != null)
        {
            Tile t = hit.collider.GetComponent<Tile>();
            if (t != null)
            {
                // only allow drop in player zone rows 0-1 and empty tile
                if (t.row <= 1 && !t.hasPiece)
                {
                    // spawn actual moving piece at tile
                    GameObject go = new GameObject(type.ToString());
                    var piece = go.AddComponent<Piece>();
                    piece.type = type;
                    piece.row = t.row;
                    piece.col = t.col;

                    // visual color match
                    var sr = go.GetComponent<SpriteRenderer>();
                    if (sr != null) sr.color = GetColorForType(type);

                    // place exactly on tile
                    go.transform.position = new Vector3(t.col, t.row, 0);

                    t.hasPiece = true;

                    // destroy the draggable icon (consumed)
                    Destroy(gameObject);
                    return;
                }
            }
        }

        // invalid drop → snap back
        transform.position = originalPos;
        var sr2 = GetComponent<SpriteRenderer>();
        sr2.sortingOrder = 5;
    }

    Color GetColorForType(PieceType type)
    {
        switch (type)
        {
            case PieceType.Pawn: return Color.cyan;
            case PieceType.Knight: return Color.yellow;
            case PieceType.Bishop: return Color.magenta;
            case PieceType.Rook: return Color.red;
            case PieceType.Queen: return Color.blue;
            default: return Color.white;
        }
    }
}
