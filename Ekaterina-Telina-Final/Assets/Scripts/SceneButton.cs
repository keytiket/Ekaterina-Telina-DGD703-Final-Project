using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class SceneButton : MonoBehaviour
{
    public string scene = "GameScene";

    void Start() => GetComponent<Button>().onClick.AddListener(() =>
        DOVirtual.DelayedCall(0.3f, () => SceneManager.LoadScene(scene)));
}
