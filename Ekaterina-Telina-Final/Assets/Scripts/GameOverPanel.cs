using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class GameOverPanel : MonoBehaviour
{
    public CanvasGroup panel;
    public RectTransform window;
    public Button retryButton, menuButton;

    void Start()
    {
        panel.gameObject.SetActive(false);
        retryButton.onClick.AddListener(() => Load(SceneManager.GetActiveScene().name));
        menuButton.onClick.AddListener(() => Load("MainMenuScene"));
    }

    public void Show()
    {
        panel.gameObject.SetActive(true);
        panel.alpha = 0;
        window.localScale = Vector3.one * 0.8f;
        panel.DOFade(1, 0.3f);
        window.DOScale(1, 0.3f).SetEase(Ease.OutBack);
    }

    void Load(string scene)
    {
        panel.interactable = false;
        DOVirtual.DelayedCall(0.3f, () => SceneManager.LoadScene(scene));
    }
}
