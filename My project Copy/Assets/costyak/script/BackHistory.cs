using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneHistoryManager
{
    private static Stack<string> sceneHistory = new Stack<string>();

    public static event System.Action OnHistoryChanged;
    public static bool CanGoBack => sceneHistory.Count > 0;

    /// <summary>
    /// Загружает сцену и автоматически сохраняет текущую в историю.
    /// </summary>
    public static void LoadScene(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError("SceneHistoryManager: Имя сцены не может быть пустым.");
            return;
        }

        if (!SceneExistsInBuild(sceneName))
        {
            Debug.LogError($"SceneHistoryManager: Сцена '{sceneName}' не добавлена в Build Settings!");
            return;
        }

        string currentScene = SceneManager.GetActiveScene().name;
        if (currentScene == sceneName)
        {
            Debug.LogWarning($"SceneHistoryManager: Уже находимся в сцене '{sceneName}'.");
            return;
        }

        // Всегда сохраняем текущую сцену перед переходом
        sceneHistory.Push(currentScene);
        SceneManager.LoadScene(sceneName);
        OnHistoryChanged?.Invoke();
    }

    /// <summary>
    /// Загружает предыдущую сцену из истории.
    /// </summary>
    public static void GoBack()
    {
        if (!CanGoBack)
        {
            Debug.LogWarning("SceneHistoryManager: История пуста, некуда возвращаться.");
            return;
        }

        string previousScene = sceneHistory.Pop();
        SceneManager.LoadScene(previousScene);
        OnHistoryChanged?.Invoke();
    }

    /// <summary>
    /// Очищает историю (например, при переходе в главное меню).
    /// </summary>
    public static void ClearHistory()
    {
        sceneHistory.Clear();
        OnHistoryChanged?.Invoke();
    }

    private static bool SceneExistsInBuild(string sceneName)
    {
        int sceneCount = SceneManager.sceneCountInBuildSettings;
        for (int i = 0; i < sceneCount; i++)
        {
            string scenePath = SceneUtility.GetScenePathByBuildIndex(i);
            string currentSceneName = System.IO.Path.GetFileNameWithoutExtension(scenePath);
            if (currentSceneName == sceneName)
                return true;
        }
        return false;
    }
}