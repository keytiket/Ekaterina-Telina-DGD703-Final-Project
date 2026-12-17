using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class PauseMenu : MonoBehaviour
{
    public CanvasGroup panel;
    public RectTransform window;
    public Button pauseButton, resumeButton, muteButton;
    public TMP_Text muteLabel;

    void Start()
    {
        panel.gameObject.SetActive(false);
        pauseButton.onClick.AddListener(Open);
        resumeButton.onClick.AddListener(Close);
        muteButton.onClick.AddListener(ToggleMute);
        UpdateMuteLabel();
    }

    void ToggleMute()
    {
        if (MusicPlayer.Source) MusicPlayer.Source.mute = !MusicPlayer.Source.mute;
        UpdateMuteLabel();
    }

    void UpdateMuteLabel() => muteLabel.text = MusicPlayer.Source && MusicPlayer.Source.mute ? "Unmute" : "Mute";

    void Open()
    {
        panel.DOKill(); window.DOKill();
        panel.gameObject.SetActive(true);
        panel.alpha = 0;
        window.localScale = Vector3.one * 0.8f;
        panel.DOFade(1, 0.3f);
        window.DOScale(1, 0.3f).SetEase(Ease.OutBack);
    }

    void Close()
    {
        panel.DOKill(); window.DOKill();
        panel.DOFade(0, 0.15f);
        window.DOScale(0.8f, 0.15f).SetEase(Ease.InBack)
            .OnComplete(() => panel.gameObject.SetActive(false));
    }
}
