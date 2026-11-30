using UnityEngine;
using UnityEngine.EventSystems;

public class RotateModelWithEventSystem : MonoBehaviour, IBeginDragHandler, IDragHandler
{
    [Header("Настройки вращения")]
    [Tooltip("Объект, который будет вращаться")]
    public Transform target;
    [Tooltip("Чувствительность вращения по осям X и Y")]
    public Vector2 rotationSpeed = new Vector2(0.5f, 0.5f);
    [Tooltip("Инвертировать направление вращения по осям X и Y")]
    public bool invertX, invertY;

    private Vector2 lastMousePosition;

    // Вызывается при начале перетаскивания (касания)
    public void OnBeginDrag(PointerEventData eventData)
    {
        // Запоминаем начальную позицию касания
        lastMousePosition = eventData.position;
    }

    // Вызывается каждый кадр во время перетаскивания
    public void OnDrag(PointerEventData eventData)
    {
        if (target == null) return;

        // Вычисляем смещение касания
        Vector2 offset = eventData.position - lastMousePosition;

        // Рассчитываем углы вращения с учетом инверсии и чувствительности
        float rotX = offset.y * rotationSpeed.x * (invertX ? 1 : -1);
        float rotY = offset.x * rotationSpeed.y * (invertY ? -1 : 1);

        // Применяем вращение к объекту в мировых координатах
        target.Rotate(Vector3.right, rotX, Space.World);
        target.Rotate(Vector3.up, rotY, Space.World);

        // Обновляем последнюю позицию для следующего кадра
        lastMousePosition = eventData.position;
    }
}