using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance { get; private set; }

    public event Action<float> OnTimeChanged;
    public event Action OnTimerCompleted;

    [SerializeField] private float _duration = 5.0f;
    [SerializeField] private KeyCode _keyCode = KeyCode.F;

    private bool _hasStarted = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Update()
    {
        if (!_hasStarted && Input.GetKeyDown(_keyCode))
        {
            _hasStarted = true;
            StartCoroutine(TimerRoutine());
        }
    }

    private IEnumerator TimerRoutine()
    {
        float timer = 0f;

        while (timer < _duration)
        {
            timer += Time.deltaTime;
            OnTimeChanged?.Invoke(timer);
            yield return null;
        }

        OnTimeChanged?.Invoke(_duration);
        OnTimerCompleted?.Invoke();
        _hasStarted = false;
    }
}
