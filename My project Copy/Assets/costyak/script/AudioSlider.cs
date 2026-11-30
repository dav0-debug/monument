using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class AudioSeekSlider : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("UI")]
    [SerializeField] private Slider seekSlider;       // ссылка на UI Slider

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource; // источник звука

    private bool isDragging = false;                  // флаг, что пользователь тянет ползунок

    void Update()
    {
        // Если идёт перетаскивание, не трогаем слайдер автоматически
        if (isDragging) return;

        // Если нет клипа или он нулевой длины — выходим
        if (audioSource == null || audioSource.clip == null) return;

        float clipLength = audioSource.clip.length;
        if (clipLength <= 0f) return;

        // Обновляем позицию слайдера, не вызывая событие onValueChanged
        seekSlider.SetValueWithoutNotify(audioSource.time / clipLength);
    }

    // Вызывается, когда пользователь нажал на слайдер (начало перетаскивания)
    public void OnPointerDown(PointerEventData eventData)
    {
        isDragging = true;
    }

    // Вызывается, когда пользователь отпустил слайдер (конец перетаскивания)
    public void OnPointerUp(PointerEventData eventData)
    {
        isDragging = false;
        ApplySeek();
    }

    // Этот метод нужно привязать к событию Slider.onValueChanged
    public void OnSeekSliderChanged(float value)
    {
        // Если пользователь тянет ползунок, сразу меняем позицию в AudioSource
        if (isDragging)
        {
            ApplySeek();
        }
    }

    // Применяем текущее значение слайдера к AudioSource.time
    private void ApplySeek()
    {
        if (audioSource == null || audioSource.clip == null) return;

        float clipLength = audioSource.clip.length;
        if (clipLength <= 0f) return;

        audioSource.time = seekSlider.value * clipLength;
    }
}