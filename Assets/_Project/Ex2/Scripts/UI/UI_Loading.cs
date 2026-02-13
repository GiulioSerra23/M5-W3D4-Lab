using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_Loading : MonoBehaviour
{
    [SerializeField] private GameObject _root;
    [SerializeField] private Slider _slider;

    private void Start()
    {
        GameRunner.Instance.OnProgressChanged += UpdateSlide;
        GameRunner.Instance.OnActionCompleted += Hide;
    }

    private void UpdateSlide(float value)
    {
        _root.SetActive(true);
        _slider.value = value;
    }

    private void Hide()
    {
        _root.SetActive(false);
    }

    private void OnDestroy()
    {
        GameRunner.Instance.OnProgressChanged -= UpdateSlide;
        GameRunner.Instance.OnActionCompleted -= Hide;
    }
}
