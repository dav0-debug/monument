using UnityEngine;

public class SaveActiveState : MonoBehaviour
{
    public string saveKey;
    private static GameObject instance; // чтобы не плодить копии

    private void Awake()
    {
        // Не даём создать второй такой же объект
        if (instance != null && instance != this.gameObject)
        {
            Destroy(gameObject);
            return;
        }
        instance = gameObject;
        DontDestroyOnLoad(gameObject);

        if (string.IsNullOrEmpty(saveKey))
            saveKey = gameObject.name;

        // Загружаем состояние (1 = включено по умолчанию)
        bool savedState = PlayerPrefs.GetInt(saveKey, 1) == 1;
        gameObject.SetActive(savedState);
    }

    private void OnDisable()
    {
        PlayerPrefs.SetInt(saveKey, gameObject.activeSelf ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void OnApplicationQuit()
    {
        PlayerPrefs.SetInt(saveKey, gameObject.activeSelf ? 1 : 0);
        PlayerPrefs.Save();
    }
}