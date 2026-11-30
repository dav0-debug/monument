using UnityEngine;

public class SceneObjectRegistrar : MonoBehaviour
{
    [SerializeField] private string objectId;

    private void Awake()
    {
        if (!string.IsNullOrEmpty(objectId))
        {
            CrossSceneObjects.Register(objectId, gameObject);
            Debug.Log($"Зарегистрирован объект с ID: {objectId}, имя: {gameObject.name}, активен: {gameObject.activeSelf}");
        }
    }

    private void OnDestroy()
    {
        if (!string.IsNullOrEmpty(objectId))
            CrossSceneObjects.Unregister(objectId);
    }
}