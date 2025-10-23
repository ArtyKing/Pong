using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScoreUIBootstrap : MonoBehaviour
{
    [Header("Look")]
    public Vector2 referenceResolution = new Vector2(1920, 1080);
    public int fontSize = 72;
    public Vector2 leftOffset  = new Vector2(-120f, -40f);
    public Vector2 rightOffset = new Vector2( 120f, -40f);
    public Color textColor = Color.white;
    public Color outlineColor = Color.black;
    public float outlineWidth = 0.25f;

    void Awake()
    {
        // Always create our own overlay canvas so it’s visible
        GameObject c = new GameObject("ScoreCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = c.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = c.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = referenceResolution;
        scaler.matchWidthOrHeight = 0.5f;

        // Create the two texts
        var left  = CreateTMP(c.transform, "LeftScore",  leftOffset);
        var right = CreateTMP(c.transform, "RightScore", rightOffset);

        // Wire to GameManager
        var gm = FindFirstObjectByType<GameManager>();
        if (!gm) { Debug.LogWarning("GameManager not found to wire scoreboard."); return; }
        gm.leftScoreText = left;
        gm.rightScoreText = right;
    }

    TextMeshProUGUI CreateTMP(Transform parent, string name, Vector2 anchoredOffset)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);

        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot     = new Vector2(0.5f, 1f);
        rt.anchoredPosition = anchoredOffset;
        rt.sizeDelta = new Vector2(320f, 140f);

        var tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = "0";
        tmp.fontSize = fontSize;
        tmp.enableAutoSizing = false;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = textColor;
        tmp.raycastTarget = false;
        tmp.enableWordWrapping = false;

        // Outline (requires TMP Essentials)
        var mat = new Material(tmp.fontSharedMaterial);
        mat.SetFloat(ShaderUtilities.ID_OutlineWidth, outlineWidth);
        mat.SetColor(ShaderUtilities.ID_OutlineColor, outlineColor);
        tmp.fontMaterial = mat;

        return tmp;
    }
}
