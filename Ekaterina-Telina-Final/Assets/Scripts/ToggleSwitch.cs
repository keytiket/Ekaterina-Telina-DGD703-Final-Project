using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class ToggleSwitch : MonoBehaviour
{
    public RectTransform knob;

    void Start()
    {
        var toggle = GetComponent<Toggle>();
        float x = Mathf.Abs(knob.anchoredPosition.x);
        knob.anchoredPosition = new Vector2(toggle.isOn ? x : -x, 0);
        toggle.onValueChanged.AddListener(on => knob.DOAnchorPosX(on ? x : -x, 0.2f).SetEase(Ease.OutBack));
    }
}
