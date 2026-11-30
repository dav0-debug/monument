using UnityEngine;
using UnityEngine.UI;

public class SceneA_ToggleButton : MonoBehaviour
{
    [SerializeField] private string objectKey;
    [SerializeField] private Sprite onSprite;
    [SerializeField] private Sprite offSprite;

    private Image buttonImage;

    void Awake()
    {
        buttonImage = GetComponent<Image>();
        if (buttonImage == null)
            Debug.LogError("SceneA_ToggleButton: компонент Image не найден!", this);
    }

    void OnEnable()
    {
        UpdateVisuals();
    }

    public void Toggle()
    {
        MultiToggleState.Toggle(objectKey);
        UpdateVisuals();
    }

    void UpdateVisuals()
    {
        if (buttonImage == null || onSprite == null || offSprite == null) return;
        buttonImage.sprite = MultiToggleState.GetState(objectKey) ? onSprite : offSprite;
    }
}