using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Компонент для UI-кнопки "Назад".
/// Автоматически подписывается на события менеджера сцен и обновляет interactable.
/// </summary>
[RequireComponent(typeof(Button))]
public class BackButton : MonoBehaviour
{
    [SerializeField] private Button button;

    private void Reset()
    {
        // Автозаполнение ссылки при добавлении компонента
        button = GetComponent<Button>();
    }

    private void Awake()
    {
        if (button == null)
            button = GetComponent<Button>();

        button.onClick.AddListener(OnClick);
        SceneHistoryManager.OnHistoryChanged += UpdateButtonState;
    }

    private void Start()
    {
        UpdateButtonState();
    }

    private void OnDestroy()
    {
        if (button != null)
            button.onClick.RemoveListener(OnClick);

        SceneHistoryManager.OnHistoryChanged -= UpdateButtonState;
    }

    private void OnClick()
    {
        SceneHistoryManager.GoBack();
    }

    private void UpdateButtonState()
    {
        if (button != null)
            button.interactable = SceneHistoryManager.CanGoBack;
    }
}