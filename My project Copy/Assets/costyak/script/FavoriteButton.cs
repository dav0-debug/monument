using UnityEngine;

public class SelfActivator : MonoBehaviour
{
    private string saveKey = "ObjectActive";  // тот же ключ!

    void Start()
    {
        bool shouldBeActive = PlayerPrefs.GetInt(saveKey, 0) == 1;
        gameObject.SetActive(shouldBeActive);
    }
}