using UnityEngine;

public class LoadingInFavorites : MonoBehaviour
{
    public string GetPlayerChoice()
    {
        return PlayerPrefs.GetString("item", "false"); // Получаем значение или строку по умолчанию "false"
    }

}
