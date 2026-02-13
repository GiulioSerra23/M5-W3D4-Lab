using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameRunner : MonoBehaviour
{
    public static GameRunner Instance { get; private set; }

    public event Action<float> OnProgressChanged;
    public event Action OnActionCompleted;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void RunTimedAction(float duration, Action onComplete)
    {
        StartCoroutine(TimedRoutine(duration, onComplete));
    }

    private IEnumerator TimedRoutine(float duration, Action onComplete)
    {
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            OnProgressChanged?.Invoke(timer / duration);
            yield return null;
        }

        OnActionCompleted += onComplete;
        OnActionCompleted?.Invoke();
    }
}
