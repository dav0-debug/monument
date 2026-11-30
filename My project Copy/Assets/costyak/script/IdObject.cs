using UnityEngine;

public class ItemPrefab : MonoBehaviour
{
    [SerializeField] private string itemID;
    public string ItemID => itemID;

    private void OnValidate()
    {
        if (string.IsNullOrEmpty(itemID))
            itemID = gameObject.name; // имя объекта в сцене или префаба
    }
}