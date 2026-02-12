using UnityEngine;

public class GridManager : MonoBehaviour
{
    public int rows = 3;
    public int colomns = 10;
    public float cellSpacing = 1f;

    void Start()
    {
        GenerateGrid();
    }

    public void GenerateGrid()
    {   Camera cam = Camera.main;
        float topY = cam.ViewportToWorldPoint(new Vector3(0, 1, 0)).y;
        if (CellPooler.instance == null)
        {
            return;
        }

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < colomns; j++)
            {
                var cellObj = CellPooler.instance.GetCell();
                var cell = cellObj.GetComponent<Cell>();
                CellColor randomColor = (CellColor)Random.Range(0, 3);
                cell.setColor(randomColor);
              Vector2 pos = new Vector2( j * cellSpacing - (colomns - 1) * cellSpacing * 0.5f,  topY - i * cellSpacing - cellSpacing * 0.5f   );
                cellObj.transform.position = pos;
            }
        }
    }
}
