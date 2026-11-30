using UnityEngine;
using UnityEngine.EventSystems;

public class CameraSwipeAndPinch : MonoBehaviour
{
    [Header("Чувствительность")]
    [SerializeField] private float rotationSpeed = 180f;    // градусов в секунду при полном свайпе (настраиваемая)
    [SerializeField] private float zoomSensitivity = 0.1f;  // скорость зума

    [Header("Инерция")]
    [SerializeField] private float damping = 8f;            // затухание (чем больше, тем быстрее остановка)

    [Header("Ограничения")]
    [SerializeField] private float minFOV = 20f;
    [SerializeField] private float maxFOV = 120f;
    [SerializeField] private float minPitch = -89f;
    [SerializeField] private float maxPitch = 89f;

    private Vector2 lastTouchPos;
    private float lastPinchDist;
    private bool isPinching;

    private float currentYaw;
    private float currentPitch;
    private float velocityYaw;
    private float velocityPitch;
    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
        Vector3 euler = transform.eulerAngles;
        currentYaw = euler.y;
        currentPitch = euler.x > 180 ? euler.x - 360 : euler.x;

        // Обеспечиваем целевую частоту кадров, если возможно
        Application.targetFrameRate = 120;
    }

    void Update()
    {
        float dt = Mathf.Min(Time.deltaTime, 0.05f); // ограничиваем dt, чтобы избежать скачков при фризах

        // Применяем инерцию вращения
        currentYaw += velocityYaw * dt;
        currentPitch += velocityPitch * dt;
        currentPitch = Mathf.Clamp(currentPitch, minPitch, maxPitch);
        ApplyRotation();

        // Затухание скорости
        float damp = Mathf.Clamp01(damping * dt);
        velocityYaw *= (1f - damp);
        velocityPitch *= (1f - damp);
        if (Mathf.Abs(velocityYaw) < 0.01f) velocityYaw = 0f;
        if (Mathf.Abs(velocityPitch) < 0.01f) velocityPitch = 0f;

        // Обработка касаний
        if (Input.touchCount == 0)
        {
            isPinching = false;
            return;
        }

        foreach (Touch t in Input.touches)
            if (EventSystem.current.IsPointerOverGameObject(t.fingerId)) return;

        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);
            switch (touch.phase)
            {
                case TouchPhase.Began:
                    lastTouchPos = touch.position;
                    velocityYaw = 0f;
                    velocityPitch = 0f;
                    break;
                case TouchPhase.Moved:
                    float deltaX = touch.position.x - lastTouchPos.x;
                    float deltaY = touch.position.y - lastTouchPos.y;
                    if (dt > 0.0001f)
                    {
                        // Переводим смещение пальца в угловую скорость
                        velocityYaw = (deltaX / Screen.width) * rotationSpeed / dt;
                        velocityPitch = (-deltaY / Screen.height) * rotationSpeed / dt;
                    }
                    lastTouchPos = touch.position;
                    break;
            }
        }
        else if (Input.touchCount == 2)
        {
            Touch t0 = Input.GetTouch(0);
            Touch t1 = Input.GetTouch(1);
            float curDist = Vector2.Distance(t0.position, t1.position);

            if (!isPinching)
            {
                lastPinchDist = curDist;
                isPinching = true;
            }
            else
            {
                float delta = curDist - lastPinchDist;
                cam.fieldOfView = Mathf.Clamp(cam.fieldOfView - delta * zoomSensitivity * 60f * dt, minFOV, maxFOV);
                lastPinchDist = curDist;
            }
        }
        else
        {
            isPinching = false;
        }
    }

    private void ApplyRotation() => transform.rotation = Quaternion.Euler(currentPitch, currentYaw, 0);
}