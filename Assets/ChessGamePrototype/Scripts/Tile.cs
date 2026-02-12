using UnityEngine;

public class Tile : MonoBehaviour
{
    public int row;
    public int col;
    public bool isCovered = false;

    private SpriteRenderer sr;


    public bool hasPiece = false;   // <-- ADD THIS BACK

    

    Color whiteZone = new Color(0.9f, 0.9f, 0.9f);
    Color blueZone = new Color(0.3f, 0.5f, 1f);
    Color blackZone = new Color(0.15f, 0.15f, 0.15f);

    Color defaultColor;
    Color coveredColor = Color.white;

    void Start()
    {
        sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = CreateSquareSprite();
        sr.sortingOrder = 0;
        sr.drawMode = SpriteDrawMode.Simple;
        sr.transform.localScale = new Vector3(1, 1, 1);

        AssignZoneColor();
        AddBorder();
    }

    // ---------------- ZONE COLOR ----------------------
    void AssignZoneColor()
    {
        if (row <= 1)
            defaultColor = whiteZone;
        else if (row >= 6)
            defaultColor = blackZone;
        else
            defaultColor = blueZone;

        sr.color = defaultColor;
    }

    // ---------------- COVER WHITE ----------------------
    public void SetCovered()
    {
        if (!isCovered)
        {
            isCovered = true;
            sr.color = coveredColor;
        }
    }

    // ---------------- PERFECT TILE SPRITE ----------------------
    Sprite CreateSquareSprite()
    {
        Texture2D tex = new Texture2D(2, 2);
        tex.SetPixel(0, 0, Color.white);
        tex.SetPixel(1, 0, Color.white);
        tex.SetPixel(0, 1, Color.white);
        tex.SetPixel(1, 1, Color.white);
        tex.filterMode = FilterMode.Point;
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, 2, 2), 
                             new Vector2(0.5f, 0.5f), 1);
    }

    // ---------------- BORDER --------------------------
    void AddBorder()
    {
        LineRenderer lr = gameObject.AddComponent<LineRenderer>();

        lr.positionCount = 5;
        lr.loop = true;
        lr.widthMultiplier = 0.05f;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = lr.endColor = Color.black;
        lr.sortingOrder = 1;
        lr.useWorldSpace = false;

        lr.SetPositions(new Vector3[]
        {
            new Vector3(-0.5f, -0.5f, 0),
            new Vector3( 0.5f, -0.5f, 0),
            new Vector3( 0.5f,  0.5f, 0),
            new Vector3(-0.5f,  0.5f, 0),
            new Vector3(-0.5f, -0.5f, 0)
        });
    }
}
