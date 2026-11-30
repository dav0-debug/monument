using UnityEngine;

public class ScaleLimit : MonoBehaviour
{
    public float minScale = 0.2f;   // Минимальный размер (200 грамм)
    public float maxScale = 0.76273f;   // МАКСИМАЛЬНЫЙ РАЗМЕР (например, 2 метра условных)
    public float scaleSpeed = 0.01f;

    private Vector3 initialScale;
    private float currentScaleFactor = 1.0f;

    void Start()
    {
        initialScale = transform.localScale;
    }

    void Update()
    {
        // Стандартный код для Pinch (приближение двумя пальцами)
        if (Input.touchCount == 2)
        {
            Touch touch1 = Input.GetTouch(0);
            Touch touch2 = Input.GetTouch(1);

            Vector2 prevPos1 = touch1.position - touch1.deltaPosition;
            Vector2 prevPos2 = touch2.position - touch2.deltaPosition;

            float prevDelta = (prevPos1 - prevPos2).magnitude;
            float currDelta = (touch1.position - touch2.position).magnitude;

            float delta = currDelta - prevDelta;

            // Изменяем коэффициент масштаба
            currentScaleFactor += delta * scaleSpeed;

            // Ограничиваем максимальное и минимальное значение (ВАШ MAX SIZE)
            currentScaleFactor = Mathf.Clamp(currentScaleFactor, minScale, maxScale);

            // Применяем масштаб к объекту
            transform.localScale = initialScale * currentScaleFactor;
        }
    }
}