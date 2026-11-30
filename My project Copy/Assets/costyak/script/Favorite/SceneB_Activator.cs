using UnityEngine;

public class SceneB_Activator : MonoBehaviour
{
    [SerializeField] private string objectKey;        // ТОТ ЖЕ ключ, что у кнопки
    [SerializeField] private GameObject targetObject; // что включать/выключать

    private bool subscribed;

    void Awake()
    {
        if (targetObject == null)
            targetObject = gameObject;

        if (targetObject == gameObject)
        {
            Debug.LogError(
                $"[SceneB_Activator] '{name}': скрипт висит на самом targetObject. " +
                "Вынесите его на отдельный всегда активный GameObject.", this);
        }
        else if (transform.IsChildOf(targetObject.transform))
        {
            Debug.LogError(
                $"[SceneB_Activator] '{name}': скрипт находится внутри targetObject. " +
                "Вынесите его на отдельный всегда активный GameObject.", this);
        }

        Subscribe();
        ApplyState();
    }

    void OnEnable()
    {
        Subscribe();
        ApplyState();
    }

    // Намеренно НЕ отписываемся здесь — иначе случайное SetActive(false)
    // соседнего объекта ломает подписку. Отписка только в OnDestroy.
    void OnDisable() { }

    void OnDestroy()
    {
        Unsubscribe();
    }

    private void Subscribe()
    {
        if (subscribed) return;
        MultiToggleState.OnStateChanged += HandleStateChanged;
        subscribed = true;
    }

    private void Unsubscribe()
    {
        if (!subscribed) return;
        MultiToggleState.OnStateChanged -= HandleStateChanged;
        subscribed = false;
    }

    private void HandleStateChanged(string key, bool value)
    {
        if (key == objectKey) ApplyState();
    }

    private void ApplyState()
    {
        if (targetObject == null) return;
        bool active = MultiToggleState.GetState(objectKey);
        if (targetObject.activeSelf != active)
            targetObject.SetActive(active);
    }
}