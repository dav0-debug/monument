using UnityEngine;
using UnityEngine.EventSystems;

public class SwipeRotateHorizontal : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private float rotationSensitivity = 180f;   // градусы в секунду при свайпе через весь экран
    [SerializeField] private float inertiaDamping = 10f;         // затухание инерции (чем больше, тем быстрее остановка)

    private Vector2 lastTouchPos;
    private float angularVelocity;   // угловая скорость (градусы/сек)
    private bool isDragging;

    void Update()
    {
        float dt = Mathf.Min(Time.deltaTime, 0.05f);

        // Применяем инерцию
        transform.Rotate(Vector3.up, angularVelocity * dt, Space.World);

        // Затухание
        float damp = Mathf.Clamp01(inertiaDamping * dt);
        angularVelocity *= (1f - damp);
        if (Mathf.Abs(angularVelocity) < 0.01f) angularVelocity = 0f;

        // Обработка касаний
        if (Input.touchCount == 0)
        {
            isDragging = false;
            return;
        }

        // Игнорируем касания по UI
        foreach (Touch t in Input.touches)
            if (EventSystem.current && EventSystem.current.IsPointerOverGameObject(t.fingerId))
                return;

        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            switch (touch.phase)
            {
                case TouchPhase.Began:
                    lastTouchPos = touch.position;
                    angularVelocity = 0f;
                    isDragging = true;
                    break;

                case TouchPhase.Moved:
                    if (!isDragging) break;
                    float deltaX = touch.position.x - lastTouchPos.x;
                    if (dt > 0.0001f)
                    {
                        // Переводим смещение по X в угловую скорость
                        angularVelocity = -(deltaX / Screen.width) * rotationSensitivity / dt;
                    }
                    lastTouchPos = touch.position;
                    break;

                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    isDragging = false;
                    break;
            }
        }
    }
}