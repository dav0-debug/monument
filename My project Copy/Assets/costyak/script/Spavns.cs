using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private Transform spawnPoint;   // точка, где появится префаб (можешь не задавать)

    private void Start()
    {
        string prefabName = SpawnRequest.ConsumeRequest();
        if (string.IsNullOrEmpty(prefabName))
            return;

        // Загружаем префаб из Resources
        GameObject prefab = Resources.Load<GameObject>(prefabName);
        if (prefab == null)
        {
            Debug.LogError($"Префаб '{prefabName}' не найден в Resources!");
            return;
        }

        Vector3 position = spawnPoint != null ? spawnPoint.position : Vector3.zero;
        Quaternion rotation = spawnPoint != null ? spawnPoint.rotation : Quaternion.identity;
        Instantiate(prefab, position, rotation);
    }
}