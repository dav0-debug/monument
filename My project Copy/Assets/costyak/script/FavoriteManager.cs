using UnityEngine;

public class InstantiatePrefabButton : MonoBehaviour
{
    [Tooltip("Перетащи сюда префаб из папки Project")]
    public GameObject prefab; // здесь может быть ассет

    private GameObject currentInstance;

    public void TogglePrefab()
    {
        if (currentInstance == null)
        {
            // Создаём экземпляр из префаба
            currentInstance = Instantiate(prefab);
        }
        else
        {
            // Уничтожаем экземпляр
            Destroy(currentInstance);
            currentInstance = null;
        }
    }
}