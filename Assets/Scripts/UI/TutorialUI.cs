using System;
using TMPro;
using UnityEngine;

public class TutorialUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI moveUpText;
    [SerializeField] private TextMeshProUGUI moveDownText;
    [SerializeField] private TextMeshProUGUI moveLeftText;
    [SerializeField] private TextMeshProUGUI moveRightText;
    [SerializeField] private TextMeshProUGUI interactText;
    [SerializeField] private TextMeshProUGUI interactAlternateText;
    [SerializeField] private TextMeshProUGUI pauseText;
    [SerializeField] private TextMeshProUGUI gamepadInteractText;
    [SerializeField] private TextMeshProUGUI gamepadInteractAlternateText;
    [SerializeField] private TextMeshProUGUI gamepadPauseText;

    private KitchenGameManager gameManager;

    private void Start()
    {
        gameManager = KitchenGameManager.Instance;
        gameManager.OnStateChanged += GameManager_OnStateChanged;
        gameManager.OnGamePaused += GameManager_OnStateChanged;
        gameManager.OnGameUnpaused += GameManager_OnStateChanged;

        Refresh();
    }

    private void OnDestroy()
    {
        if (gameManager == null) return;

        gameManager.OnStateChanged -= GameManager_OnStateChanged;
        gameManager.OnGamePaused -= GameManager_OnStateChanged;
        gameManager.OnGameUnpaused -= GameManager_OnStateChanged;
    }

    private void GameManager_OnStateChanged(object sender, EventArgs e)
    {
        Refresh();
    }

    private void Refresh()
    {
        bool shouldShow = gameManager.IsWaitingToStart() && !gameManager.IsGamePaused();
        gameObject.SetActive(shouldShow);
        if (!shouldShow) return;

        GameInput input = GameInput.Instance;
        moveUpText.text = input.GetBindingText(GameInput.Binding.Move_Up);
        moveDownText.text = input.GetBindingText(GameInput.Binding.Move_Down);
        moveLeftText.text = input.GetBindingText(GameInput.Binding.Move_Left);
        moveRightText.text = input.GetBindingText(GameInput.Binding.Move_Right);
        interactText.text = input.GetBindingText(GameInput.Binding.Interact);
        interactAlternateText.text = input.GetBindingText(GameInput.Binding.InteractAlternate);
        pauseText.text = input.GetBindingText(GameInput.Binding.Pause);
        gamepadInteractText.text = input.GetBindingText(GameInput.Binding.Gamepad_Interact);
        gamepadInteractAlternateText.text = input.GetBindingText(GameInput.Binding.Gamepad_InteractAlternate);
        gamepadPauseText.text = input.GetBindingText(GameInput.Binding.Gamepad_Pause);
    }
}
