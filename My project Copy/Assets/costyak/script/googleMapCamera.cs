using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class CameraPointsWithGestures : MonoBehaviour
{
    [Header("Точки навигации")]
    [SerializeField] private Transform[] points;
    [SerializeField] private float moveDuration = 0.5f;
    [SerializeField] private bool loop = true;

    [Header("Вращение (горизонтальный drag)")]
    [SerializeField] private float rotationSpeed = 180f;
    [SerializeField] private float damping = 8f;

    [Header("Зум")]
    [SerializeField] private float zoomSensitivity = 0.1f;

    [Header("Свайп между точками (вертикальный)")]
    [Tooltip("Сколько процентов экрана нужно провести пальцем по вертикали для переключения точки. 0.08 = 8%")]
    [Range(0.02f, 0.30f)]
    [SerializeField] private float swipePercentScreen = 0.08f;

    [Tooltip("Скорость затухания накопленного вертикального смещения при горизонтальном движении (доля экрана в секунду)")]
    [Range(0f, 2f)]
    [SerializeField] private float swipeDecaySpeed = 0.3f;

    [Header("Ограничения")]
    [SerializeField] private float minFOV = 20f;
    [SerializeField] private float maxFOV = 120f;

    private enum GestureState { Idle, Active, Done, Canceled }
    private GestureState state = GestureState.Idle;

    private int activeTouchId = -1;
    private Vector2 lastTouchPos;
    private float accumulatedVertical;
    private float lastPinchDist;
    private bool isPinching;
    private bool wasMultiTouch;

    private int currentIndex = 0;
    private bool isMoving = false;

    private float currentYaw, currentPitch;
    private float velocityYaw;
    private Camera cam;
    private EventSystem eventSystem;

    private int screenW, screenH;
    private float screenRef;

    private PointerEventData uiPointerData;
    private readonly List<RaycastResult> uiRaycastResults = new List<RaycastResult>(8);

    void Start()
    {
        cam = GetComponent<Camera>();
        eventSystem = EventSystem.current;
        if (eventSystem != null) uiPointerData = new PointerEventData(eventSystem);

        Quaternion initRot = transform.rotation;
        if (points.Length > 0)
        {
            transform.position = points[0].position;
            transform.rotation = points[0].rotation;
            initRot = points[0].rotation;
        }
        Vector3 euler = initRot.eulerAngles;
        currentYaw = euler.y;
        currentPitch = euler.x > 180 ? euler.x - 360 : euler.x;

        Application.targetFrameRate = 120;
    }

    void Update()
    {
        if (isMoving) return;

        screenW = Screen.width;
        screenH = Screen.height;
        screenRef = Mathf.Min(screenW, screenH);

        int tc = Input.touchCount;

        if (tc == 0)
        {
            ApplyInertia();
            state = GestureState.Idle;
            activeTouchId = -1;
            isPinching = false;
            wasMultiTouch = false;
            return;
        }

        if (eventSystem == null) eventSystem = EventSystem.current;

        if (tc == 1) HandleSingleTouch(Input.GetTouch(0));
        else if (tc == 2)
        {
            if (!wasMultiTouch)
            {
                wasMultiTouch = true;
                state = GestureState.Idle;
                activeTouchId = -1;
            }
            HandlePinch(Input.GetTouch(0), Input.GetTouch(1));
        }
    }

    /// <summary>Проверка: касание началось именно над UI (GraphicRaycaster), а не над 3D-объектом.</summary>
    private bool IsPointerOverUI(Vector2 screenPos, int fingerId)
    {
        if (eventSystem == null || uiPointerData == null) return false;
        uiPointerData.position = screenPos;
        uiPointerData.pointerId = fingerId;
        uiRaycastResults.Clear();
        eventSystem.RaycastAll(uiPointerData, uiRaycastResults);
        for (int i = 0; i < uiRaycastResults.Count; i++)
            if (uiRaycastResults[i].module is GraphicRaycaster) return true;
        return false;
    }

    private void ApplyInertia()
    {
        if (Mathf.Abs(velocityYaw) < 0.01f) { velocityYaw = 0f; return; }
        float dt = Mathf.Min(Time.deltaTime, 0.05f);
        currentYaw += velocityYaw * dt;
        ApplyRotation();
        float damp = Mathf.Clamp01(damping * dt);
        velocityYaw *= (1f - damp);
        if (Mathf.Abs(velocityYaw) < 0.01f) velocityYaw = 0f;
    }

    private void HandleSingleTouch(Touch t)
    {
        if (wasMultiTouch)
        {
            wasMultiTouch = false;
            isPinching = false;
            if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
            {
                state = GestureState.Idle;
                activeTouchId = -1;
                return;
            }
            activeTouchId = t.fingerId;
            lastTouchPos = t.position;
            accumulatedVertical = 0f;
            velocityYaw = 0f;
            state = GestureState.Active;
            return;
        }

        switch (state)
        {
            case GestureState.Idle:
                if (t.phase != TouchPhase.Began) return;
                if (IsPointerOverUI(t.position, t.fingerId))
                {
                    state = GestureState.Canceled;
                    activeTouchId = t.fingerId;
                    return;
                }
                activeTouchId = t.fingerId;
                lastTouchPos = t.position;
                accumulatedVertical = 0f;
                velocityYaw = 0f;
                state = GestureState.Active;
                break;

            case GestureState.Canceled:
            case GestureState.Done:
                if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                {
                    state = GestureState.Idle;
                    activeTouchId = -1;
                }
                break;

            case GestureState.Active:
                if (t.fingerId != activeTouchId) return;

                if (t.phase == TouchPhase.Moved)
                {
                    Vector2 frameDelta = t.position - lastTouchPos;
                    lastTouchPos = t.position;

                    float dt = Mathf.Min(Time.deltaTime, 0.05f);

                    if (Mathf.Abs(frameDelta.y) > Mathf.Abs(frameDelta.x))
                    {
                        // Кадр вертикальный — накапливаем
                        accumulatedVertical += frameDelta.y;
                    }
                    else
                    {
                        // Кадр горизонтальный — осмотр + затухание накопленного
                        ApplyYawDelta(frameDelta.x);
                        accumulatedVertical = Mathf.MoveTowards(
                            accumulatedVertical, 0f,
                            dt * screenRef * swipeDecaySpeed);
                    }

                    // Процентный порог свайпа
                    float threshold = screenRef * swipePercentScreen;
                    if (Mathf.Abs(accumulatedVertical) >= threshold)
                    {
                        if (accumulatedVertical > 0f) NextPoint();   // свайп вверх → следующая точка
                        else PreviousPoint();                        // свайп вниз → предыдущая точка
                        accumulatedVertical = 0f;
                        velocityYaw = 0f;
                        state = GestureState.Done;
                        return;
                    }
                }
                else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                {
                    state = GestureState.Idle;
                    activeTouchId = -1;
                }
                break;
        }
    }

    private void ApplyYawDelta(float dx)
    {
        float yawDelta = (dx / screenW) * rotationSpeed;
        currentYaw += yawDelta;
        ApplyRotation();
        float dt = Mathf.Max(Time.deltaTime, 0.0001f);
        velocityYaw = yawDelta / dt;
    }

    private void HandlePinch(Touch t0, Touch t1)
    {
        Vector2 d = t1.position - t0.position;
        float curDistSqr = d.sqrMagnitude;
        if (!isPinching)
        {
            lastPinchDist = Mathf.Sqrt(curDistSqr);
            isPinching = true;
            return;
        }
        float curDist = Mathf.Sqrt(curDistSqr);
        float delta = curDist - lastPinchDist;
        if (delta == 0f) return;
        float dt = Mathf.Min(Time.deltaTime, 0.05f);
        cam.fieldOfView = Mathf.Clamp(
            cam.fieldOfView - delta * zoomSensitivity * 60f * dt,
            minFOV, maxFOV);
        lastPinchDist = curDist;
    }

    public void NextPoint()
    {
        if (points.Length == 0 || isMoving) return;
        if (!loop && currentIndex >= points.Length - 1) return;
        currentIndex = loop ? (currentIndex + 1) % points.Length : currentIndex + 1;
        StartCoroutine(MoveToPoint(points[currentIndex]));
    }

    public void PreviousPoint()
    {
        if (points.Length == 0 || isMoving) return;
        if (!loop && currentIndex <= 0) return;
        currentIndex = loop ? (currentIndex - 1 + points.Length) % points.Length : currentIndex - 1;
        StartCoroutine(MoveToPoint(points[currentIndex]));
    }

    IEnumerator MoveToPoint(Transform target)
    {
        isMoving = true;
        state = GestureState.Idle;
        activeTouchId = -1;
        velocityYaw = 0f;
        accumulatedVertical = 0f;

        Vector3 startPos = transform.position;
        Quaternion startRot = transform.rotation;
        float elapsed = 0f;
        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            float k = Mathf.Clamp01(elapsed / moveDuration);
            transform.position = Vector3.Lerp(startPos, target.position, k);
            transform.rotation = Quaternion.Slerp(startRot, target.rotation, k);
            yield return null;
        }
        transform.position = target.position;
        transform.rotation = target.rotation;
        Vector3 euler = target.rotation.eulerAngles;
        currentYaw = euler.y;
        currentPitch = euler.x > 180 ? euler.x - 360 : euler.x;
        isMoving = false;
    }

    private void ApplyRotation() => transform.rotation = Quaternion.Euler(currentPitch, currentYaw, 0);
}