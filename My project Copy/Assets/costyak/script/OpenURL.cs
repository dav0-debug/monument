using UnityEngine;

public class OpenLink : MonoBehaviour
{
    // Метод, который нужно назначить на кнопку в инспекторе
    public void OpenWebsite(string url)
    {
        // Открывает ссылку в стандартном браузере
        Application.OpenURL(url);
    }
}