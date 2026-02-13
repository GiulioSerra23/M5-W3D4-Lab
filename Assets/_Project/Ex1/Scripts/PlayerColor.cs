using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerColor : MonoBehaviour
{
    private Renderer _renderer;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
    }

    private void Start()
    {
        TimeManager.Instance.OnTimerCompleted += ChangeColor;
    }

    private void ChangeColor()
    {
        Color randomColor = new Color(Random.value, Random.value, Random.value);

        _renderer.material.color = randomColor;
    }

    private void OnDestroy()
    {
        TimeManager.Instance.OnTimerCompleted -= ChangeColor;
    }
}
