using UnityEngine;

public class PlayerTray : MonoBehaviour
{
    // Spawns draggable icons at bottom of screen
    public float trayY = -2f; // world y position for tray
    public float iconSpacing = 1.2f;

    void Start()
    {
        CreateTray();
    }

    void CreateTray()
    {
        PieceType[] types = { PieceType.Pawn, PieceType.Knight, PieceType.Bishop, PieceType.Rook, PieceType.Queen };
        float startX = -((types.Length - 1) * iconSpacing) / 2f;

        for (int i = 0; i < types.Length; i++)
        {
            GameObject icon = new GameObject($"Icon_{types[i]}");
            icon.transform.parent = transform;
            icon.transform.position = new Vector3(startX + i * iconSpacing, trayY, 0);

            // visual
            var sr = icon.AddComponent<SpriteRenderer>();
            sr.sprite = GenerateCircleSprite(24);
            sr.sortingOrder = 5;

            // color per type
            sr.color = GetColorForType(types[i]);

            // collider to catch mouse events
            var col = icon.AddComponent<CircleCollider2D>();
            col.radius = 0.5f;

            // draggable behaviour
            var drag = icon.AddComponent<DraggableIcon>();
            drag.type = types[i];
        }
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

    Sprite GenerateCircleSprite(int size)
    {
        Texture2D tex = new Texture2D(size, size);
        Vector2 center = new Vector2(size / 2f - 0.5f, size / 2f - 0.5f);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), center);
                tex.SetPixel(x, y, d <= size / 2f - 1 ? Color.white : Color.clear);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100);
    }
}
