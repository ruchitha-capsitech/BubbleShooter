using UnityEngine;
using System.Collections;
using System.Collections.Generic; 


public class Shooter : MonoBehaviour
{
    
    public Transform shootPoint;
    public LayerMask CellLayer;
        public float rotateLimit = 90f;
    public float shootSpeed = 10f;

    private GameObject currentCell;
    private Collider2D currentCellCollider;
    private LineRenderer lineRenderer;
    private bool isShooting = false;
public LayerMask WallLayer;
public LayerMask TopWallLayer;

    void Start()
    {
      
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.useWorldSpace = true;
        lineRenderer.positionCount = 2;
        lineRenderer.startWidth = 0.05f;
        lineRenderer.endWidth = 0.05f;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = Color.red;
        lineRenderer.endColor = Color.red;
        lineRenderer.sortingOrder = 10;
        SpawnNewCell();
    }

    void Update()
    {
        if (isShooting) return;
  AimAtMouse();
        DrawAimingLine(); 
        if (Input.GetMouseButtonDown(0))
        {
            StartCoroutine(ShootCellAlongRay());
        }
    }

    void SpawnNewCell()
    {
        currentCell = CellPooler.instance.GetCell(); //take the cell from the cellpooler instance which has GetCell() method.
        var cell = currentCell.GetComponent<Cell>();//store the cell component of the currentcell with the help of GetComponent<Cell> method.
        cell.setColor((CellColor)Random.Range(0, 3));//randomly assign color to the cell in the colors present in CellColor enum.
        currentCell.transform.position = shootPoint.position;//spawns the cell at the shootpoint location.
        currentCell.SetActive(true);//makes the cell active for visiblity
        currentCellCollider = currentCell.GetComponent<Collider2D>();//stores the collider component of the cell.
    }

    void AimAtMouse()//helps the shooter to rotate in 180 degrees(-90 to +90)
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);//converting screen coordinates into world coordinates
        mousePos.z = 0;//making the z axis =0 because it is 2d game.
        Vector2 direction = (mousePos - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        angle = Mathf.Clamp(angle, -rotateLimit, rotateLimit);
        transform.rotation = Quaternion.Euler(0, 0, angle); 
    }

 void DrawAimingLine()
{
    Vector2 origin = shootPoint.position;//takes the location of the shooter as origin
    Vector2 dir = shootPoint.up;//the direction is set to upward
    lineRenderer.positionCount = 1;
    lineRenderer.SetPosition(0, origin);//sets the starting point of ray to origin.   
    int maxBounces = 2;//max no of reflections.
    float remaining = 50f;//max distance the ray can travel.
    int oldLayer = currentCell.layer;//stores the current layer into oldlayer
    currentCell.layer = LayerMask.NameToLayer("Ignore Raycast");//sets the cell layer to Ignore Raycast layer
    for (int i = 0; i <= maxBounces; i++)
    {
        RaycastHit2D hit = Physics2D.Raycast(
            origin, dir, remaining,
            CellLayer | WallLayer | TopWallLayer
        );

        if (hit.collider == null)//this works if the ray doesnot collide with any object.
        {
            lineRenderer.positionCount++;
            lineRenderer.SetPosition(lineRenderer.positionCount - 1, origin + dir * remaining);
            break;
        }

        lineRenderer.positionCount++;
        lineRenderer.SetPosition(lineRenderer.positionCount - 1, hit.point);//stop the ray if it collide with cell layer or topwalllayer.
        if (((1 << hit.collider.gameObject.layer) & CellLayer) != 0)
            break;
        if (((1 << hit.collider.gameObject.layer) & TopWallLayer) != 0)
            break;
        dir = Vector2.Reflect(dir, hit.normal);
        origin = hit.point + dir * 0.001f;
    }
    currentCell.layer = oldLayer;
}

   IEnumerator ShootCellAlongRay()
{
    isShooting = true;//activates the shooting mode
    lineRenderer.enabled = false;//makes the line renderer off
    Vector2 origin = shootPoint.position;//sets the starting point as shooter position.
    Vector2 dir = shootPoint.up;//sets the direction into upward.
    int oldLayer = currentCell.layer;
    currentCell.layer = LayerMask.NameToLayer("Ignore Raycast");
    Vector3 finalPos = Vector3.zero;
    Cell hitCell = null;
    bool hitTopWall = false;
    int maxBounces = 2;
    float remaining = 50f;
    for (int i = 0; i <= maxBounces; i++)
    {
        RaycastHit2D hit = Physics2D.Raycast(
            origin, dir, remaining,
            CellLayer | WallLayer | TopWallLayer
        );

        if (hit.collider == null)//if the ray didnot hit anything
        {
            finalPos = origin + dir * remaining;
            break;
        }
        if (((1 << hit.collider.gameObject.layer) & CellLayer) != 0)//if the ray hit with the cell
        {
            hitCell = hit.collider.GetComponent<Cell>();
            finalPos = hit.point - (Vector2)(dir * 0.05f);
            break;
        }
        if (((1 << hit.collider.gameObject.layer) & TopWallLayer) != 0)//if the ray hit with the top layer.
        {
            hitTopWall = true;
            finalPos = hit.point - (Vector2)(dir * 0.05f);
            break;
        }
        dir = Vector2.Reflect(dir, hit.normal);//else if it hits with side walls reflect it.
        origin = hit.point + dir * 0.001f;
    }
    while (Vector3.Distance(currentCell.transform.position, finalPos) > 0.05f) //moving the cell till it reaches the final position depending upon the cases
    {
        currentCell.transform.position =
            Vector3.MoveTowards(currentCell.transform.position, finalPos, shootSpeed * Time.deltaTime);

        yield return null;
    }

    currentCell.layer = oldLayer;
    if (hitCell != null)
    {
        AttachCell(currentCell, hitCell);
    }
    else if (hitTopWall)
    {  
        Vector3 p = finalPos;
        p.y -= 0.4f; 
        currentCell.transform.position = p;
        currentCell.transform.SetParent(null);
    }

    yield return new WaitForSeconds(0.05f);

    SpawnNewCell();
    lineRenderer.enabled = true;
    isShooting = false;
}


   void AttachCell(GameObject shot, Cell hitCell)
{
    CircleCollider2D hitCol = hitCell.GetComponent<CircleCollider2D>();
    CircleCollider2D shotCol = shot.GetComponent<CircleCollider2D>();
    Vector3 dir = (shot.transform.position - hitCell.transform.position).normalized;
    float snapDistance = hitCol.radius * hitCell.transform.localScale.x +  shotCol.radius * shot.transform.localScale.x;
    Vector3 snapPos = hitCell.transform.position + dir * snapDistance;
    shot.transform.position = snapPos;
    shot.transform.SetParent(hitCell.transform.parent);
    Cell shotCell = shot.GetComponent<Cell>();
    if (hitCell.color == shotCell.color)//logic to destroy cells
    {
        List<Cell> cluster = shotCell.GetConnectedSameColorCells();     
        if (cluster.Count >= 4)
        {
            foreach (Cell c in cluster)
            {
                CellPooler.instance.ReturnCell(c.gameObject);//inplace of destroy we are returning cell
            }

            CellPooler.instance.ReturnCell(shot);
        }
        else
        {
           
            shot.transform.SetParent(hitCell.transform.parent);
        }
    }
    else
    {
        shot.transform.SetParent(hitCell.transform.parent);
    }
}
}
