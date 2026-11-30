using System.Collections.Generic;
using UnityEngine;

public static class CrossSceneObjects
{
    private static Dictionary<string, GameObject> registry = new Dictionary<string, GameObject>();

    public static void Register(string id, GameObject obj)
    {
        if (string.IsNullOrEmpty(id) || obj == null) return;
        registry[id] = obj;
    }

    public static void Unregister(string id)
    {
        registry.Remove(id);
    }

    public static bool TryActivate(string id)
    {
        if (registry.TryGetValue(id, out GameObject obj))
        {
            obj.SetActive(true);
            return true;
        }

        // Отладка: выводим все зарегистрированные ключи
        string registeredKeys = registry.Count > 0 ? string.Join(", ", registry.Keys) : "пусто";
        Debug.LogWarning($"Объект с ID '{id}' не найден. Зарегистрированные ключи: {registeredKeys}");
        return false;
    }
}