using UnityEngine;
using TMPro;
using System;

public class GameStartCountdownUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI countdownText;
    [SerializeField] private float popDuration = 0.3f;
    [SerializeField] private float startTextDuration = 0.65f;

    private KitchenGameManager gameManager;
    private Vector3 restingScale;
    private Color restingColor;
    private float restingFontSize;
    private int lastNumber = -1;
    private float animationTime;
    private bool showingStart;

    private void Start()
    {
        gameManager = KitchenGameManager.Instance;
        restingScale = countdownText.rectTransform.localScale;
        restingColor = countdownText.color;
        restingFontSize = countdownText.fontSize;
        gameManager.OnStateChanged += KitchenGameManager_OnStateChanged;
        KitchenGameManager_OnStateChanged(this, EventArgs.Empty);
    }

    private void OnDestroy()
    {
        if (gameManager != null)
        {
            gameManager.OnStateChanged -= KitchenGameManager_OnStateChanged;
        }
    }

    private void KitchenGameManager_OnStateChanged(object sender, EventArgs e)
    {
        if (gameManager.IsCountdownToStartActive())
        {
            showingStart = false;
            lastNumber = -1;
            UpdateNumber();
        }
        else if (gameManager.IsGamePlaying() && lastNumber > 0)
        {
            showingStart = true;
            countdownText.fontSize = restingFontSize * 0.64f;
            countdownText.text = "开始！";
            StartPop();
        }
        else
        {
            Hide();
        }
    }

    private void Update()
    {
        if (gameManager.IsCountdownToStartActive())
        {
            UpdateNumber();
        }

        if (!countdownText.gameObject.activeSelf) return;

        animationTime += Time.deltaTime;
        ApplyPop();
        if (showingStart && animationTime >= startTextDuration)
        {
            Hide();
        }
    }

    private void UpdateNumber()
    {
        int number = Mathf.Max(1, Mathf.CeilToInt(gameManager.GetCountdownToStartTimer()));
        if (number == lastNumber) return;

        lastNumber = number;
        countdownText.fontSize = restingFontSize;
        countdownText.text = number.ToString();
        StartPop();
    }

    private void StartPop()
    {
        animationTime = 0f;
        countdownText.gameObject.SetActive(true);
        ApplyPop();
    }

    private void ApplyPop()
    {
        float progress = Mathf.Clamp01(animationTime / Mathf.Max(0.01f, popDuration));
        float overshoot = 1f + 2.6f * Mathf.Pow(progress - 1f, 3f) + 1.6f * Mathf.Pow(progress - 1f, 2f);
        countdownText.rectTransform.localScale = restingScale * Mathf.LerpUnclamped(0.55f, 1f, overshoot);

        Color color = restingColor;
        float fade = showingStart ? Mathf.Clamp01((startTextDuration - animationTime) / 0.22f) : 1f;
        color.a *= Mathf.Lerp(0.65f, 1f, Mathf.Clamp01(progress * 4f)) * fade;
        countdownText.color = color;
    }

    private void Hide()
    {
        showingStart = false;
        lastNumber = -1;
        countdownText.gameObject.SetActive(false);
        countdownText.rectTransform.localScale = restingScale;
        countdownText.color = restingColor;
        countdownText.fontSize = restingFontSize;
    }

}
