using UnityEngine;

public class BoardController : MonoBehaviour
{
    public static BoardController Instance;
    public Tile[,] tiles = new Tile[8, 8];

    public float tileSize = 1f;
    public Vector2 origin = new Vector2(-3.5f, -3.5f);

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        GenerateBoard();
    }

    void GenerateBoard()
    {
        for (int r = 0; r < 8; r++)
        {
            for (int c = 0; c < 8; c++)
            {
                GameObject go = new GameObject($"Tile_{r}_{c}");
                go.transform.parent = transform;

                // PERFECT GRID POSITION
                go.transform.position = new Vector3(origin.x + c * tileSize,
                                                    origin.y + r * tileSize,
                                                    0);

                // TILE LOGIC
                Tile tile = go.AddComponent<Tile>();
                tile.row = r;
                tile.col = c;

                // COLLIDER
                var col2d = go.AddComponent<BoxCollider2D>();
                col2d.size = Vector2.one;

                tiles[r, c] = tile;
            }
        }
    }

    public Tile GetTile(int r, int c)
    {
        if (r < 0 || r >= 8 || c < 0 || c >= 8) return null;
        return tiles[r, c];
    }
}
