using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    public static UIController Instance;

    Slider progressBar;
    int totalBufferTiles = 32; // 4 rows * 8 cols

    void Awake()
    {
        Instance = this;
    }

    async void Start()
{
    // Wait until BoardController.Instance exists
    while (BoardController.Instance == null ||  BoardController.Instance.tiles == null || BoardController.Instance.tiles[0, 0] == null)
    {
        await System.Threading.Tasks.Task.Yield();
    }

    CreateProgressBar();
    UpdateProgressBar();
}


    void CreateProgressBar()
    {
        GameObject cgo = new GameObject("UI_Canvas");
        var canvas = cgo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        cgo.AddComponent<CanvasScaler>();
        cgo.AddComponent<GraphicRaycaster>();
        GameObject sgo = new GameObject("ProgressBar");
        sgo.transform.parent = cgo.transform;
        progressBar = sgo.AddComponent<Slider>();
        RectTransform rt = sgo.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.25f, 0.02f);
        rt.anchorMax = new Vector2(0.75f, 0.08f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        progressBar.minValue = 0;
        progressBar.maxValue = totalBufferTiles;
        progressBar.value = 0;
        GameObject background = new GameObject("Background");
        background.transform.parent = sgo.transform;
        var imgBg = background.AddComponent<Image>();
        imgBg.color = Color.gray;
        RectTransform bgRt = background.GetComponent<RectTransform>();
        bgRt.anchorMin = new Vector2(0, 0);
        bgRt.anchorMax = new Vector2(1, 1);
        bgRt.offsetMin = Vector2.zero;
        bgRt.offsetMax = Vector2.zero;
        GameObject fill = new GameObject("Fill");
        fill.transform.parent = sgo.transform;
        var imgFill = fill.AddComponent<Image>();
        imgFill.color = Color.green;
        RectTransform fRt = fill.GetComponent<RectTransform>();
        fRt.anchorMin = new Vector2(0, 0);
        fRt.anchorMax = new Vector2(1, 1);
        fRt.offsetMin = Vector2.zero;
        fRt.offsetMax = Vector2.zero;

        // assign references (fillRect expects RectTransform)
        progressBar.fillRect = imgFill.GetComponent<RectTransform>();
        progressBar.targetGraphic = imgFill;
    }

    public void UpdateProgressBar()
    {
        int count = CountCoveredBufferTiles();
        if (progressBar != null) progressBar.value = count;
    }

    int CountCoveredBufferTiles()
    {
        int cnt = 0;
        if (BoardController.Instance == null) return 0;
        for (int r = 2; r <= 5; r++)
            for (int c = 0; c < 8; c++)
                if (BoardController.Instance.tiles[r, c].isCovered)
                    cnt++;
        return cnt;
    }
}
