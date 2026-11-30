using UnityEngine;

public class PlayerPrefsManager : MonoBehaviour   // <-- добавлен класс
{
    public static void SavePlayerChoice(string test)
    {
        PlayerPrefs.SetString(test, "true");
        PlayerPrefs.Save();
    }
}