using UnityEngine;
using UnityEngine.UI;

public class ToggleSprite : MonoBehaviour
{
    [SerializeField] private Sprite _spriteA; // Начальная картинка (обычно уже стоит)
    [SerializeField] private Sprite _spriteB; // Альтернативная картинка

    private Image _image;
    private bool _isSpriteA = true; // Флаг текущего состояния

    private void Awake()
    {
        _image = GetComponent<Image>();
        if (_image != null && _spriteA != null)
            _image.sprite = _spriteA; // На всякий случай ставим начальную
    }

    public void Switch()
    {
        if (_image == null) return;

        _isSpriteA = !_isSpriteA; // Переключаем флаг
        _image.sprite = _isSpriteA ? _spriteA : _spriteB;
    }
}