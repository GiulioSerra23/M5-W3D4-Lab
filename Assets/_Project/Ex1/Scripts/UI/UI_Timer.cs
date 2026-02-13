using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI_Timer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;

    private void Start()
    {
        TimeManager.Instance.OnTimeChanged += UpdateTimer;
    }

    private void UpdateTimer(float timer)
    {
        _text.SetText(timer.ToString("F2"));
    }

    private void OnDestroy()
    {
        TimeManager.Instance.OnTimeChanged -= UpdateTimer;
    }
}
