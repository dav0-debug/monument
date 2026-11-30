using UnityEngine;
using UnityEngine.EventSystems;

public class PlaceOnSurfaceTap : MonoBehaviour
{
    [SerializeField] private GameObject modelPrefab;      // префаб модели
    [SerializeField] private LayerMask surfaceLayer;      // слой, на котором находятся коллайдеры поверхностей

    private Camera arCamera;
    private GameObject currentModel;

    void Start()
    {
        arCamera = Camera.main;
        if (arCamera == null) arCamera = FindObjectOfType<Camera>();
    }

    void Update()
    {
        // Ждём касания одним пальцем
        if (Input.touchCount == 0 || Input.GetTouch(0).phase != TouchPhase.Began)
            return;

        Touch touch = Input.GetTouch(0);

        // Игнорируем касания, которые пришлись на UI (кнопки)
        if (EventSystem.current && EventSystem.current.IsPointerOverGameObject(touch.fingerId))
            return;

        Ray ray = arCamera.ScreenPointToRay(touch.position);
        RaycastHit hit;

        // Бросаем луч и проверяем попадание в слой поверхности
        if (Physics.Raycast(ray, out hit, 100f, surfaceLayer))
        {
            // Если уже есть модель – удаляем (или можно переместить)
            if (currentModel != null)
                Destroy(currentModel);

            // Создаём новую модель в точке касания
            currentModel = Instantiate(modelPrefab, hit.point, Quaternion.identity);
            // Привязываем к SurfaceTracker, чтобы следовала за AR-сессией
            currentModel.transform.SetParent(transform);
        }
    }
}