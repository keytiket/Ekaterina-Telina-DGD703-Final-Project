using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class QuitButton : MonoBehaviour
{
    void Start() => GetComponent<Button>().onClick.AddListener(() => DOVirtual.DelayedCall(0.3f, Quit));

    void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
