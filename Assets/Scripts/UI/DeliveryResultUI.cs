using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeliveryResultUI : MonoBehaviour
{
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private Image background;
    [SerializeField] private Image resultIcon;
    [SerializeField] private TextMeshProUGUI resultText;
    [SerializeField] private Sprite successSprite;
    [SerializeField] private Sprite failureSprite;
    [SerializeField] private float displayDuration = 1.7f;
    [SerializeField] private float popDuration = 0.25f;
    [SerializeField] private float fadeDuration = 0.35f;
    [SerializeField] private float viewportPadding = 20f;

    private DeliveryManager deliveryManager;
    private RectTransform panelRect;
    private CanvasGroup panelGroup;
    private Vector3 anchorLocalPosition;
    private Vector2 panelRestPosition;
    private readonly Vector3[] panelCorners = new Vector3[4];
    private float elapsedTime;
    private bool isSuccess;

    private void Awake()
    {
        panelRect = resultPanel.GetComponent<RectTransform>();
        panelGroup = resultPanel.GetComponent<CanvasGroup>();
        anchorLocalPosition = transform.localPosition;
        panelRestPosition = panelRect.anchoredPosition;
    }

    private void Start()
    {
        deliveryManager = DeliveryManager.Instance;
        deliveryManager.OnRecipeSuccess += DeliveryManager_OnRecipeSuccess;
        deliveryManager.OnRecipeFailed += DeliveryManager_OnRecipeFailed;
        resultPanel.SetActive(false);
    }

    private void OnDestroy()
    {
        if (deliveryManager == null) return;

        deliveryManager.OnRecipeSuccess -= DeliveryManager_OnRecipeSuccess;
        deliveryManager.OnRecipeFailed -= DeliveryManager_OnRecipeFailed;
    }

    private void DeliveryManager_OnRecipeSuccess(object sender, EventArgs e)
    {
        ShowResult(true);
    }

    private void DeliveryManager_OnRecipeFailed(object sender, EventArgs e)
    {
        ShowResult(false);
    }

    private void ShowResult(bool success)
    {
        isSuccess = success;
        background.color = success ? new Color(0.08f, 0.48f, 0.23f, 0.98f) : new Color(0.70f, 0.12f, 0.10f, 0.98f);
        resultIcon.sprite = success ? successSprite : failureSprite;
        resultText.text = success ? "出餐成功" : "出餐失败";
        elapsedTime = 0f;
        resultPanel.SetActive(true);
        ApplyAnimation();
    }

    private void Update()
    {
        if (!resultPanel.activeSelf) return;

        elapsedTime += Time.deltaTime;
        if (elapsedTime >= displayDuration)
        {
            resultPanel.SetActive(false);
            return;
        }

        ApplyAnimation();
    }

    private void ApplyAnimation()
    {
        float pop = Mathf.Clamp01(elapsedTime / Mathf.Max(0.01f, popDuration));
        float overshoot = 1f + 2.4f * Mathf.Pow(pop - 1f, 3f) + 1.4f * Mathf.Pow(pop - 1f, 2f);
        float fade = Mathf.Clamp01((displayDuration - elapsedTime) / Mathf.Max(0.01f, fadeDuration));
        panelRect.localScale = Vector3.one * Mathf.LerpUnclamped(0.65f, 1f, overshoot);
        panelGroup.alpha = Mathf.Clamp01(pop * 4f) * fade;

        float rise = Mathf.SmoothStep(0f, 16f, Mathf.Clamp01(elapsedTime / displayDuration));
        float shake = isSuccess ? 0f : Mathf.Sin(elapsedTime * 55f) * 6f * (1f - pop);
        panelRect.anchoredPosition = panelRestPosition + new Vector2(shake, rise);
    }

    private void LateUpdate()
    {
        if (!resultPanel.activeSelf) return;

        Camera camera = Camera.main;
        if (camera == null) return;

        transform.localPosition = anchorLocalPosition;
        transform.rotation = camera.transform.rotation;
        panelRect.GetWorldCorners(panelCorners);

        Vector2 minimum = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
        Vector2 maximum = new Vector2(float.NegativeInfinity, float.NegativeInfinity);
        foreach (Vector3 corner in panelCorners)
        {
            Vector3 screen = camera.WorldToScreenPoint(corner);
            minimum = Vector2.Min(minimum, screen);
            maximum = Vector2.Max(maximum, screen);
        }

        Rect viewport = camera.pixelRect;
        float offsetX = Mathf.Max(0f, viewport.xMin + viewportPadding - minimum.x)
            - Mathf.Max(0f, maximum.x - viewport.xMax + viewportPadding);
        float offsetY = Mathf.Max(0f, viewport.yMin + viewportPadding - minimum.y)
            - Mathf.Max(0f, maximum.y - viewport.yMax + viewportPadding);

        Vector3 anchorScreen = camera.WorldToScreenPoint(transform.position);
        if (anchorScreen.z > 0f)
        {
            anchorScreen.x += offsetX;
            anchorScreen.y += offsetY;
            transform.position = camera.ScreenToWorldPoint(anchorScreen);
        }
    }
}
