using UnityEngine;

public class ToggleObject : MonoBehaviour
{
    [SerializeField] private GameObject targetObject; // перетащите сюда нужный объект в инспекторе

    // Этот метод будем вызывать по клику кнопки
    public void Toggle()
    {
        if (targetObject != null)
        {
            // Переключаем: если был выключен – включится, и наоборот
            targetObject.SetActive(!targetObject.activeSelf);
        }
    }
}