using UnityEngine;
using UnityEngine.UI;

public class Scroll : MonoBehaviour
{
    public ScrollRect scrollRect;
    private RectTransform contentRect;
    private Vector2 originalSizeDelta;

    void Start()
    {
        if (scrollRect == null)
        {
            Debug.LogError("ScrollRect не назначен в инспекторе!");
            return;
        }

        // Получаем RectTransform контента
        contentRect = scrollRect.content;
        if (contentRect == null)
        {
            Debug.LogError("Content не найден в ScrollRect!");
            return;
        }

        // Сохраняем исходный размер контента
        originalSizeDelta = contentRect.sizeDelta;

        // Устанавливаем тип движения с ограничениями
        scrollRect.movementType = ScrollRect.MovementType.Clamped;
    }

    void LateUpdate()
    {
        // Проверяем, что ссылки назначены
        if (scrollRect == null || contentRect == null) return;

        // Ограничиваем позицию по горизонтали (ось X)
        Vector2 normalizedPos = scrollRect.normalizedPosition;

        // Нормализованная позиция: 1 — начало, 0 — конец
        // Ограничиваем, чтобы контент не уходил за границы
        normalizedPos.x = Mathf.Clamp01(normalizedPos.x);

        scrollRect.normalizedPosition = normalizedPos;
    }
}
