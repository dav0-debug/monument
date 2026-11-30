using System;
using System.Collections.Generic;
using UnityEngine;

public class SimpleSorter : MonoBehaviour
{
    [Tooltip("Сортировать по убыванию (Z→A)")]
    [SerializeField] private bool descending = false;

    [Tooltip("Сортировать автоматически при запуске")]
    [SerializeField] private bool sortOnStart = true;

    [Tooltip("Учитывать регистр при сравнении (обычно не нужно)")]
    [SerializeField] private bool caseSensitive = false;

    void Start()
    {
        if (sortOnStart) Sort();
    }

    /// <summary>Отсортировать всех детей контейнера по имени.</summary>
    public void Sort()
    {
        var items = new List<Transform>(transform.childCount);
        foreach (Transform child in transform) items.Add(child);

        var comparison = caseSensitive ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
        items.Sort((a, b) => string.Compare(a.name, b.name, comparison));

        if (descending) items.Reverse();

        for (int i = 0; i < items.Count; i++)
            items[i].SetSiblingIndex(i);
    }
}