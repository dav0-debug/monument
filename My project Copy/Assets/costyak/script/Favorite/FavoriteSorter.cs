using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FavoritesSorter : MonoBehaviour
{
    [Tooltip("Имя дочернего объекта-кнопки 'В избранное'. Пусто = первая найденная Button внутри элемента")]
    [SerializeField] private string favoriteButtonName = "FavoriteButton";

    [Tooltip("Имя дочернего объекта-иконки избранного (сердечко). Пусто = индикатор не используется")]
    [SerializeField] private string indicatorName = "FavoriteIcon";

    private readonly List<Transform> originalOrder = new List<Transform>();
    private readonly List<Transform> favoriteOrder = new List<Transform>();
    private readonly HashSet<Transform> allItems = new HashSet<Transform>();
    private readonly Dictionary<Transform, GameObject> indicators = new Dictionary<Transform, GameObject>();

    void Start() => Refresh();

    /// <summary>Пересобрать список детей и заново привязать кнопки. Вызывай, если добавил/удалил элементы.</summary>
    public void Refresh()
    {
        originalOrder.Clear();
        allItems.Clear();
        indicators.Clear();
        favoriteOrder.RemoveAll(t => t == null);

        foreach (Transform child in transform)
        {
            originalOrder.Add(child);
            allItems.Add(child);

            var btn = FindButton(child);
            if (btn != null)
            {
                var captured = child;
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() => ToggleFavorite(captured));
            }

            if (!string.IsNullOrEmpty(indicatorName))
            {
                var ind = FindByName(child, indicatorName);
                if (ind != null)
                {
                    bool isFav = favoriteOrder.Contains(child);
                    ind.gameObject.SetActive(isFav);
                    indicators[child] = ind.gameObject;
                }
            }
        }
    }

    public void ToggleFavorite(Transform item)
    {
        if (item == null || !allItems.Contains(item)) return;
        if (favoriteOrder.Contains(item)) RemoveFromFavorites(item);
        else AddToFavorites(item);
    }

    public void AddToFavorites(Transform item)
    {
        if (item == null || !allItems.Contains(item) || favoriteOrder.Contains(item)) return;
        favoriteOrder.Add(item); // FIFO — новейший в конец блока избранного
        if (indicators.TryGetValue(item, out var ind) && ind != null) ind.SetActive(true);
        ApplyOrder();
    }

    public void RemoveFromFavorites(Transform item)
    {
        if (item == null || !favoriteOrder.Remove(item)) return;
        if (indicators.TryGetValue(item, out var ind) && ind != null) ind.SetActive(false);
        ApplyOrder();
    }

    private void ApplyOrder()
    {
        int index = 0;
        for (int i = 0; i < favoriteOrder.Count; i++)
            if (favoriteOrder[i] != null) favoriteOrder[i].SetSiblingIndex(index++);
        for (int i = 0; i < originalOrder.Count; i++)
        {
            var item = originalOrder[i];
            if (item == null || favoriteOrder.Contains(item)) continue;
            item.SetSiblingIndex(index++);
        }
    }

    private Button FindButton(Transform root)
    {
        if (!string.IsNullOrEmpty(favoriteButtonName))
        {
            var t = FindByName(root, favoriteButtonName);
            if (t == null) return null;
            var b = t.GetComponent<Button>();
            return b != null ? b : t.GetComponentInChildren<Button>();
        }
        return root.GetComponentInChildren<Button>();
    }

    private Transform FindByName(Transform root, string name)
    {
        if (root.name == name) return root;
        for (int i = 0; i < root.childCount; i++)
        {
            var found = FindByName(root.GetChild(i), name);
            if (found != null) return found;
        }
        return null;
    }
}