using UnityEngine;
using UnityEngine.SceneManagement;

public class BuckButton : MonoBehaviour
{
    private static string sceneToReturn;

    // Вызовите этот метод перед переходом
    public static void SetReturnScene(string sceneName)
    {
        sceneToReturn = sceneName;
    }

    // Или автоматически сохранять текущую сцену
    public static void SaveCurrentAsReturn()
    {
        sceneToReturn = SceneManager.GetActiveScene().name;
    }

    public void GoBack()
    {
        if (!string.IsNullOrEmpty(sceneToReturn))
        {
            Debug.Log($"Возврат на сцену: {sceneToReturn}");
            SceneManager.LoadScene(sceneToReturn);
        }
        else
        {
            Debug.Log("Нет сцены для возврата");
        }
    }
}