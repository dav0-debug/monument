using UnityEngine;

public class ObjectInSceneB : MonoBehaviour
{
    private void OnEnable()
    {
        if (CrossSceneEvents.Instance != null)
            CrossSceneEvents.Instance.OnActivateObjectRequested += ActivateMe;
    }

    private void OnDisable()
    {
        if (CrossSceneEvents.Instance != null)
            CrossSceneEvents.Instance.OnActivateObjectRequested -= ActivateMe;
    }

    private void ActivateMe()
    {
        gameObject.SetActive(true);
    }
}