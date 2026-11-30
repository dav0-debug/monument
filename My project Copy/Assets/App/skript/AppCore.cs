using UnityEngine;
using UnityEngine.SceneManagement; // <-- Вот эта строка

public class AppCore : MonoBehaviour
{
    public static AppCore Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        // Загружаем сцену "Catalog" после инициализации ядра
        SceneManager.LoadScene("Catalog");
    }
}