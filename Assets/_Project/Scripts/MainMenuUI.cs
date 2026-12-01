using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MainMenuUI : MonoBehaviour
{
    [Header("Butonlar")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button howToPlayButton;
    [SerializeField] private Button closeHowToPlayButton;
    [SerializeField] private Button muteButton;

    [Header("Paneller ve Metinler")]
    [SerializeField] private GameObject howToPlayPanel;
    [SerializeField] private TMP_Text muteButtonText;

    private void Start()
    {
        if (howToPlayPanel != null)
        {
            howToPlayPanel.SetActive(false);
        }

        if (playButton != null)
        {
            playButton.onClick.AddListener(OnPlayClicked);
        }

        if (howToPlayButton != null)
        {
            howToPlayButton.onClick.AddListener(OnHowToPlayClicked);
        }

        if (closeHowToPlayButton != null)
        {
            closeHowToPlayButton.onClick.AddListener(OnCloseHowToPlayClicked);
        }

        if (muteButton != null)
        {
            muteButton.onClick.AddListener(OnMuteClicked);
        }

        UpdateMuteText();
    }

    private void OnPlayClicked()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
        if (GameManager.Instance != null) GameManager.Instance.LoadLevelSelect();
    }

    private void OnHowToPlayClicked()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
        if (howToPlayPanel != null) howToPlayPanel.SetActive(true);
    }

    private void OnCloseHowToPlayClicked()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
        if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
    }

    private void OnMuteClicked()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ToggleMute();
            AudioManager.Instance.PlayButtonClick();
        }
        UpdateMuteText();
    }

    private void UpdateMuteText()
    {
        if (muteButtonText == null) return;
        bool isMuted = AudioManager.Instance != null && AudioManager.Instance.IsMuted;
        muteButtonText.text = isMuted ? "SES: KAPALI" : "SES: AÇIK";
    }
}