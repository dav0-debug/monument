using UnityEngine;

/// <summary>
/// Скрипт размещает модель однократно по касанию экрана.
/// Модель остаётся в реальном мире, камера автоматически настраивается для EasyAR Sense.
/// </summary>
public class TapToPlaceAR : MonoBehaviour
{
    [Header("Префаб модели")]
    [Tooltip("Объект, который появится в точке касания и останется в сцене.")]
    public GameObject modelPrefab;

    [Header("Настройки размещения")]
    [Tooltip("Слой, по которому можно нажать (например, AR-плоскости или любой коллайдер).")]
    public LayerMask targetLayers = ~0;

    [Tooltip("Максимальная дальность луча.")]
    public float maxDistance = 100f;

    private bool placed = false;
    private Camera arCamera;

    void Awake()
    {
        // 1. Превращаем MainCamera в AR-камеру
        SetupARCamera();
    }

    void Update()
    {
        if (placed || arCamera == null)
            return;

        // Касания на мобильных устройствах
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            TryPlace(Input.GetTouch(0).position);
        }

        // Клик мыши в редакторе
#if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0))
        {
            TryPlace(Input.mousePosition);
        }
#endif
    }

    void TryPlace(Vector2 screenPosition)
    {
        Ray ray = arCamera.ScreenPointToRay(screenPosition);
        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, targetLayers))
        {
            // Создаём модель в точке пересечения, смотрит вверх по нормали
            Quaternion rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);
            Instantiate(modelPrefab, hit.point, rotation);

            placed = true;
            Debug.Log($"[TapToPlaceAR] Модель установлена в {hit.point}. AR-режим активен.");
        }
        else
        {
            Debug.Log("[TapToPlaceAR] Луч не попал в коллайдер. Убедитесь, что в сцене есть объекты для нажатия.");
        }
    }

    /// <summary>
    /// Настраивает главную камеру для работы с EasyAR Sense (добавляет VideoCameraDevice).
    /// </summary>
    void SetupARCamera()
    {
        arCamera = Camera.main;
        if (arCamera == null)
        {
            GameObject camObj = new GameObject("ARCamera");
            camObj.tag = "MainCamera";
            arCamera = camObj.AddComponent<Camera>();
            Debug.Log("[TapToPlaceAR] MainCamera не найдена, создана новая.");
        }

        // Добавляем VideoCameraDevice из EasyAR, если ещё не висит
        if (arCamera.GetComponent("VideoCameraDevice") == null)
        {
            System.Type type = System.Type.GetType("EasyAR.VideoCameraDevice, EasyAR.Sense");
            if (type != null)
            {
                arCamera.gameObject.AddComponent(type);
                Debug.Log("[TapToPlaceAR] VideoCameraDevice добавлен.");
            }
            else
            {
                Debug.LogError("[TapToPlaceAR] EasyAR.VideoCameraDevice не найден! Проверьте импорт EasyAR Sense.");
            }
        }
    }
}