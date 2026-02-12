using UnityEngine;

public class GameManager2 : MonoBehaviour
{
    void Awake()
    {
        // Ensure main systems are present (they create everything in Start)
        if (BoardController.Instance == null)
        {
            var bc = new GameObject("BoardController");
            bc.AddComponent<BoardController>();
        }

        if (FindObjectOfType<PlayerTray>() == null)
        {
            var pt = new GameObject("PlayerTray");
            pt.AddComponent<PlayerTray>();
        }

        if (FindObjectOfType<UIController>() == null)
        {
            var ui = new GameObject("UIController");
            ui.AddComponent<UIController>();
        }
    }

    void Start()
    {
        // Position camera to view board and tray
        Camera.main.transform.position = new Vector3(0, 3.5f, -10);
        Camera.main.orthographic = true;
        Camera.main.orthographicSize = 5f;

        // Adjust Board origin so board sits centered
        if (BoardController.Instance != null) BoardController.Instance.origin = new Vector2(-3.5f, -1f);
    }
}
