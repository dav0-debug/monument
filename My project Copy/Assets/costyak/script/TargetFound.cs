using UnityEngine;
using UnityEngine.SceneManagement;
using easyar; // Обязательное пространство имен EasyAR

public class ImageTargetSceneLoader : MonoBehaviour
{
    [SerializeField] private string sceneToLoad = "TargetScene";
    private ImageTargetController imageTargetController;

    private void Awake()
    {
        // Получаем доступ к контроллеру цели
        imageTargetController = GetComponent<ImageTargetController>();
        if (imageTargetController == null)
        {
            Debug.LogError("ImageTargetController not found on this GameObject!");
            return;
        }
    }

    private void OnEnable()
    {
        // Подписываемся на событие обнаружения цели
        if (imageTargetController != null)
        {
            imageTargetController.TargetFound += OnTargetFound;
        }
    }

    private void OnDisable()
    {
        // Отписываемся от события
        if (imageTargetController != null)
        {
            imageTargetController.TargetFound -= OnTargetFound;
        }
    }

    private void OnTargetFound()
    {
        Debug.Log($"Image target found! Loading scene: {sceneToLoad}");
        SceneManager.LoadScene(sceneToLoad);
    }
}