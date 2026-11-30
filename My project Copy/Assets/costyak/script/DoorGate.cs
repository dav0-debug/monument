using UnityEngine;
using System.Collections;

public class DoorGate : MonoBehaviour
{
    [Header("Створки ворот")]
    [Tooltip("Левая створка (поворот вокруг оси Y вверх)")]
    public Transform leftDoor;
    [Tooltip("Правая створка (поворот вокруг оси Y вверх)")]
    public Transform rightDoor;

    [Header("Настройки открытия")]
    [Tooltip("Угол, на который створка повернётся при открытии")]
    public float openAngle = 90f;
    [Tooltip("Скорость открытия/закрытия (градусов в секунду)")]
    public float speed = 90f;
    [Tooltip("Задержка перед автоматическим закрытием (0 = без авто-закрытия)")]
    public float autoCloseDelay = 3f;

    [Header("Отладка")]
    [SerializeField] private bool isOpen = false;

    private Quaternion leftClosedRot;
    private Quaternion rightClosedRot;
    private Quaternion leftOpenRot;
    private Quaternion rightOpenRot;
    private Coroutine moveCoroutine;
    private Coroutine autoCloseCoroutine;

    void Start()
    {
        if (leftDoor == null || rightDoor == null)
        {
            Debug.LogError("DoorGate: Не назначены ссылки на створки leftDoor/rightDoor!");
            return;
        }

        // Сохраняем исходные повороты створок как "закрыто"
        leftClosedRot = leftDoor.localRotation;
        rightClosedRot = rightDoor.localRotation;

        // Открытый поворот — относительно закрытого положения вокруг оси Y
        leftOpenRot = leftClosedRot * Quaternion.Euler(0f, -openAngle, 0f);
        rightOpenRot = rightClosedRot * Quaternion.Euler(0f, openAngle, 0f);
    }

    /// <summary>
    /// Переключает состояние ворот (открыть/закрыть).
    /// Можно повесить на UI Button (OnClick) или вызвать из кода.
    /// </summary>
    public void ToggleDoors()
    {
        // Если в процессе движения — не стартуем новое
        if (moveCoroutine != null)
            return;

        isOpen = !isOpen;

        // Останавливаем планируемое авто-закрытие
        if (autoCloseCoroutine != null)
        {
            StopCoroutine(autoCloseCoroutine);
            autoCloseCoroutine = null;
        }

        moveCoroutine = StartCoroutine(MoveDoors(isOpen ? leftOpenRot : leftClosedRot,
                                                 isOpen ? rightOpenRot : rightClosedRot));

        // Если только что открыли и задана задержка авто-закрытия
        if (isOpen && autoCloseDelay > 0f)
            autoCloseCoroutine = StartCoroutine(AutoCloseRoutine());
    }

    /// <summary>
    /// Принудительно закрыть ворота (если открыты).
    /// </summary>
    public void CloseDoors()
    {
        if (!isOpen) return;
        ToggleDoors();
    }

    /// <summary>
    /// Принудительно открыть ворота (если закрыты).
    /// </summary>
    public void OpenDoors()
    {
        if (isOpen) return;
        ToggleDoors();
    }

    private IEnumerator MoveDoors(Quaternion targetLeftRot, Quaternion targetRightRot)
    {
        // Двигаем, пока разница между текущим и целевым поворотами > 0.1 градуса
        while (Quaternion.Angle(leftDoor.localRotation, targetLeftRot) > 0.1f ||
               Quaternion.Angle(rightDoor.localRotation, targetRightRot) > 0.1f)
        {
            float step = speed * Time.deltaTime;
            leftDoor.localRotation = Quaternion.RotateTowards(leftDoor.localRotation, targetLeftRot, step);
            rightDoor.localRotation = Quaternion.RotateTowards(rightDoor.localRotation, targetRightRot, step);
            yield return null;
        }

        // Точно фиксируем целевое положение
        leftDoor.localRotation = targetLeftRot;
        rightDoor.localRotation = targetRightRot;
        moveCoroutine = null;
    }

    private IEnumerator AutoCloseRoutine()
    {
        yield return new WaitForSeconds(autoCloseDelay);
        if (isOpen)
            ToggleDoors();
    }

    // ---------- Дополнительно: активация кнопкой-триггером ----------
    // Если хотите использовать физическую кнопку с коллайдером (игрок наступает/нажимает E)
    // прикрепите этот скрипт к объекту-кнопке и вызовите ToggleDoors() по событию.
    // Пример для OnTriggerEnter (если кнопка IsTrigger) или OnMouseDown.

    void OnMouseDown()
    {
        // Для теста — клик по самому объекту с этим скриптом в редакторе
        ToggleDoors();
    }
}