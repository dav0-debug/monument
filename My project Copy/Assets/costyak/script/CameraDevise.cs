using System.Collections;
using UnityEngine;

public class WebCam : MonoBehaviour
{
    private WebCamTexture webCamTexture;

    void Start()
    {
        StartCoroutine(AskForPermissionIfRequired());
    }

    private IEnumerator AskForPermissionIfRequired()
    {
        // Если разрешение ещё не запрашивалось
        if (!Application.HasUserAuthorization(UserAuthorization.WebCam))
        {
            yield return Application.RequestUserAuthorization(UserAuthorization.WebCam);
        }

        // После запроса (или если разрешение уже было) проверяем результат
        if (Application.HasUserAuthorization(UserAuthorization.WebCam))
        {
            InitializeCamera();
        }
        else
        {
            Debug.LogError("Доступ к камере запрещён");
        }
    }

    private void InitializeCamera()
    {
        webCamTexture = new WebCamTexture();
        Renderer renderer = GetComponent<Renderer>();
        renderer.material.mainTexture = webCamTexture;
        webCamTexture.Play();
    }
}