using UnityEngine;

public class ImageSplitter : MonoBehaviour
{
    public Texture2D[] sourceTextures; 
    public int rows = 3;
    public int cols = 3;

    void Start()
    {
        SplitAllImages();
    }

    void SplitAllImages()
    {

        for (int i = 0; i < sourceTextures.Length; i++)
        {
            Texture2D tex = sourceTextures[i];
            if (tex == null) continue;
            SplitImage(tex, i);
        }
    }

    void SplitImage(Texture2D tex, int imageIndex)
    {
        int cellWidth = tex.width / cols;
        int cellHeight = tex.height / rows;

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < cols; x++)
            {
                Rect rect = new Rect(x * cellWidth, y * cellHeight, cellWidth, cellHeight);
                Sprite newSprite = Sprite.Create( tex, rect,  new Vector2(0.5f, 0.5f), 100f );    
                GameObject cellObj = new GameObject("Image");
                cellObj.transform.position = new Vector3( x + (cols + 1) * imageIndex,-y,  0 );
                SpriteRenderer sr = cellObj.AddComponent<SpriteRenderer>();
                sr.sprite = newSprite;
            }
        }
    }
}
