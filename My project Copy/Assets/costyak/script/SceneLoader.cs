using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "favorite"; // имя твоей игровой сцены

    private void Start()
    {
        // Загружаем игровую сцену аддитивно (не выгружая UI)
        SceneManager.LoadSceneAsync(gameSceneName, LoadSceneMode.Additive);
    }
}