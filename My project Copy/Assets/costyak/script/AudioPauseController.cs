using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Image))]
public class AudioPlayPauseButton : MonoBehaviour, IPointerClickHandler
{
    [Header("Аудио")]
    [SerializeField] private AudioSource audioSource;

    [Header("Спрайты")]
    [SerializeField] private Sprite playSprite;
    [SerializeField] private Sprite pauseSprite;

    [Header("Переключаемый объект")]
    [Tooltip("Объект, который будет включаться/выключаться при каждом нажатии на кнопку")]
    [SerializeField] private GameObject objectToToggle;

    private Image buttonImage;

    private void Start()
    {
        buttonImage = GetComponent<Image>();
        UpdateSprite();
    }

    // Вызывается при клике (коротком нажатии без перетаскивания)
    public void OnPointerClick(PointerEventData eventData)
    {
        if (audioSource == null)
        {
            Debug.LogWarning("AudioSource не назначен!");
            return;
        }

        // Переключаем состояние объекта (если он назначен)
        if (objectToToggle != null)
        {
            bool isActive = objectToToggle.activeSelf;
            objectToToggle.SetActive(!isActive);
            Debug.Log($"Объект {objectToToggle.name} теперь {(isActive ? "выключен" : "включен")}");
        }

        // Логика управления воспроизведением
        if (audioSource.isPlaying)
        {
            audioSource.Pause();
        }
        else if (audioSource.time > 0f && audioSource.time < audioSource.clip.length)
        {
            audioSource.UnPause();
        }
        else
        {
            audioSource.Play();
        }

        UpdateSprite();
    }

    // Метод для внешнего обновления иконки (например, после перемотки)
    public void UpdateSprite()
    {
        if (buttonImage == null)
            buttonImage = GetComponent<Image>();

        if (audioSource != null && audioSource.isPlaying)
            buttonImage.sprite = pauseSprite;
        else
            buttonImage.sprite = playSprite;
    }
}