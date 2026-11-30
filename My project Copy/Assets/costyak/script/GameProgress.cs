using UnityEngine;
using System;

public class CrossSceneEvents : MonoBehaviour
{
    public static CrossSceneEvents Instance;

    // Событие, на которое могут подписаться любые объекты
    public event Action OnActivateObjectRequested;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Метод, который вызовет кнопка
    public void RequestActivateObject()
    {
        OnActivateObjectRequested?.Invoke();
    }
}