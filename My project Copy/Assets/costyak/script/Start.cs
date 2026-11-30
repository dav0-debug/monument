using UnityEngine;
using UnityEngine.SceneManagement; // ← обязательно

public class SceneAdditiveLoader : MonoBehaviour // ← наследую MonoBehaviour, имя класса другое
{
    private void Start()
    {
        SceneManager.LoadScene("favorites", LoadSceneMode.Additive);
    }
}