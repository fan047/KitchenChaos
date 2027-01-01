using System;
using UnityEngine;
using UnityEngine.UI;

public class StoveWarningUI : MonoBehaviour
{
    [SerializeField] private StoveCounter stoveCounter;
    [SerializeField] private Image warningIcon;
    [SerializeField, Range(0f, 1f)] private float warningThreshold = 0.5f;
    [SerializeField] private float warningSoundInterval = 0.7f;
    [SerializeField] private Color warningColor = new Color(1f, 0.18f, 0.12f);

    private ProgressBarUI progressBar;
    private StoveCounter.State stoveState;
    private bool warningActive;
    private float warningTimer;
    private float pulseTime;

    private void Start()
    {
        progressBar = stoveCounter.GetComponentInChildren<ProgressBarUI>(true);
        stoveCounter.OnStateChanged += StoveCounter_OnStateChanged;
        stoveCounter.OnProgressChanged += StoveCounter_OnProgressChanged;
        warningIcon.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (stoveCounter == null) return;

        stoveCounter.OnStateChanged -= StoveCounter_OnStateChanged;
        stoveCounter.OnProgressChanged -= StoveCounter_OnProgressChanged;
    }

    private void StoveCounter_OnStateChanged(object sender, StoveCounter.OnStateChangedEventArgs e)
    {
        stoveState = e.state;
        SetWarning(false);
    }

    private void StoveCounter_OnProgressChanged(object sender, IHasProgress.OnProgressChangedEventArgs e)
    {
        SetWarning(stoveState == StoveCounter.State.Fried && e.progressNormalized >= warningThreshold);
    }

    private void SetWarning(bool active)
    {
        if (warningActive == active) return;

        warningActive = active;
        warningIcon.gameObject.SetActive(active);
        warningIcon.rectTransform.localScale = Vector3.one;
        if (active)
        {
            warningTimer = 0f;
            pulseTime = 0f;
            progressBar.SetBarColor(warningColor);
        }
        else
        {
            progressBar.ResetBarColor();
        }
    }

    private void Update()
    {
        if (!warningActive || Time.deltaTime <= 0f) return;

        pulseTime += Time.deltaTime;
        float scale = 1f + 0.12f * Mathf.Sin(pulseTime * Mathf.PI * 4f);
        warningIcon.rectTransform.localScale = Vector3.one * scale;

        warningTimer -= Time.deltaTime;
        if (warningTimer <= 0f)
        {
            SoundManager.Instance.PlayWarningSound(stoveCounter.transform.position);
            warningTimer = warningSoundInterval;
        }
    }
}
