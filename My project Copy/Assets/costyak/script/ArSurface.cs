using UnityEngine;

public class ArSurface : MonoBehaviour
{
    [Header("Настройки")]
    [Tooltip("Объект плоскости, к которой привязан (родительский Surface или другая плоскость)")]
    public Transform surfaceTransform;  // задай в инспекторе или через код

    [Tooltip("Скорость вращения (градусы на пиксель пальца)")]
    public float rotationSpeed = 0.5f;

    [Tooltip("Чувствительность зума")]
    public float scaleSensitivity = 0.01f;

    [Tooltip("Минимальный/максимальный масштаб")]
    public Vector2 scaleLimits = new Vector2(0.5f, 3f);

    private bool isDragging = false;
    private bool isRotating = false;
    private Vector3 offsetFromTouch;
    private Plane dragPlane;
    private Camera arCamera;

    private float initialRotationAngle;
    private float previousTwoFingerAngle;

    private float initialPinchDistance;
    private Vector3 initialScale;

    void Start()
    {
        arCamera = Camera.main;
        if (arCamera == null)
            Debug.LogError("Главная камера не найдена!");

        // Если поверхность не задана, попробуем взять родительский объект
        if (surfaceTransform == null && transform.parent != null)
        {
            surfaceTransform = transform.parent;
        }
        // Можно также оставить surfaceTransform = null, тогда будет использоваться мировая плоскость Y
    }

    void Update()
    {
        if (Input.touchCount == 0)
        {
            isDragging = false;
            isRotating = false;
            return;
        }

        // -------------------- ОДИН ПАЛЕЦ – ПЕРЕМЕЩЕНИЕ --------------------
        if (Input.touchCount == 1 && !isRotating)
        {
            Touch touch = Input.GetTouch(0);
            Ray ray = arCamera.ScreenPointToRay(touch.position);
            RaycastHit hit;

            if (touch.phase == TouchPhase.Began)
            {
                if (Physics.Raycast(ray, out hit, Mathf.Infinity) &&
                    (hit.transform == transform || hit.transform.IsChildOf(transform)))
                {
                    isDragging = true;
                    CreateDragPlane(hit.point);
                    float enter;
                    if (dragPlane.Raycast(ray, out enter))
                    {
                        Vector3 hitPointOnPlane = ray.GetPoint(enter);
                        offsetFromTouch = transform.position - hitPointOnPlane;
                    }
                }
            }
            else if (touch.phase == TouchPhase.Moved && isDragging)
            {
                float enter;
                if (dragPlane.Raycast(ray, out enter))
                {
                    Vector3 hitPointOnPlane = ray.GetPoint(enter);
                    transform.position = hitPointOnPlane + offsetFromTouch;
                }
            }
            else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
            {
                isDragging = false;
            }
        }

        // -------------------- ДВА ПАЛЬЦА – ПОВОРОТ И МАСШТАБ --------------------
        if (Input.touchCount == 2)
        {
            Touch t0 = Input.GetTouch(0);
            Touch t1 = Input.GetTouch(1);

            if (t0.phase == TouchPhase.Began || t1.phase == TouchPhase.Began)
            {
                initialRotationAngle = Vector2.SignedAngle(t0.position - t1.position, Vector2.right);
                previousTwoFingerAngle = initialRotationAngle;
                initialPinchDistance = Vector2.Distance(t0.position, t1.position);
                initialScale = transform.localScale;
                isRotating = true;
                isDragging = false;
            }
            else if (t0.phase == TouchPhase.Moved || t1.phase == TouchPhase.Moved)
            {
                // Поворот
                Vector2 currentDir = t0.position - t1.position;
                float currentAngle = Vector2.SignedAngle(currentDir, Vector2.right);
                float angleDelta = Mathf.DeltaAngle(previousTwoFingerAngle, currentAngle);
                previousTwoFingerAngle = currentAngle;

                Vector3 rotationAxis = GetPlaneNormal();
                transform.Rotate(rotationAxis, angleDelta * rotationSpeed, Space.World);

                // Масштаб
                float currentPinchDist = Vector2.Distance(t0.position, t1.position);
                if (Mathf.Approximately(initialPinchDistance, 0)) initialPinchDistance = currentPinchDist;
                float scaleFactor = currentPinchDist / initialPinchDistance;
                Vector3 newScale = initialScale * scaleFactor;
                newScale = new Vector3(
                    Mathf.Clamp(newScale.x, scaleLimits.x, scaleLimits.y),
                    Mathf.Clamp(newScale.y, scaleLimits.x, scaleLimits.y),
                    Mathf.Clamp(newScale.z, scaleLimits.x, scaleLimits.y)
                );
                transform.localScale = newScale;
            }
            else if (t0.phase == TouchPhase.Ended || t1.phase == TouchPhase.Ended)
            {
                isRotating = false;
            }
        }
    }

    private void CreateDragPlane(Vector3 pointOnSurface)
    {
        Vector3 normal = GetPlaneNormal();
        dragPlane = new Plane(normal, pointOnSurface);
    }

    private Vector3 GetPlaneNormal()
    {
        if (surfaceTransform != null)
            return surfaceTransform.up; // предполагаем, что up = нормаль плоскости
        else
            return Vector3.up; // мировая горизонталь
    }
}