using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PhotoGridCatalog : MonoBehaviour
{
    [Header("Данные")]
    [SerializeField] private PhotoGallery.PhotoEntry[] entries;

    [Header("Каталог")]
    [SerializeField] private GameObject catalogRoot;
    [SerializeField] private Transform gridContainer;
    [SerializeField] private Button thumbnailPrefab;

    [Header("Галерея")]
    [SerializeField] private GameObject galleryRoot;
    [SerializeField] private PhotoGallery galleryScript;
    [SerializeField] private Button closeGalleryButton;

    private readonly List<Button> spawned = new List<Button>();

    private void Start()
    {
        // Если скрипт галереи не перетащен вручную, ищем его на объекте Gallery Root
        if (galleryScript == null && galleryRoot != null)
        {
            galleryScript = galleryRoot.GetComponent<PhotoGallery>();
            if (galleryScript == null) galleryScript = galleryRoot.GetComponentInChildren<PhotoGallery>(true);
        }

        BuildGrid();

        if (galleryRoot != null) galleryRoot.SetActive(false);

        if (catalogRoot == null) catalogRoot = gameObject;
        catalogRoot.SetActive(true);

        if (closeGalleryButton != null)
        {
            closeGalleryButton.onClick.RemoveAllListeners();
            closeGalleryButton.onClick.AddListener(CloseGallery);
        }
    }

    private void BuildGrid()
    {
        if (gridContainer == null || thumbnailPrefab == null || entries == null) return;

        for (int i = gridContainer.childCount - 1; i >= 0; i--)
            Destroy(gridContainer.GetChild(i).gameObject);
        spawned.Clear();

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i] == null || entries[i].photo == null) continue;

            int index = i;
            Button btn = Instantiate(thumbnailPrefab, gridContainer);
            btn.name = $"Thumb_{index:00}";

            var img = btn.GetComponent<Image>();
            if (img == null) img = btn.GetComponentInChildren<Image>();
            if (img != null)
            {
                img.sprite = entries[index].photo;
                img.type = Image.Type.Simple;
                img.preserveAspect = true;
                img.raycastTarget = true;
            }

            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => OpenPhoto(index));
            spawned.Add(btn);
        }
    }

    private void OpenPhoto(int index)
    {
        Debug.Log($"Открываем фото {index}");

        if (galleryScript == null)
        {
            Debug.LogError("ОШИБКА: galleryScript не найден!");
            return;
        }

        // Передаем данные в галерею (фото, описание, индекс)
        galleryScript.SetEntries(entries, index);

        // Переключаем панели
        if (catalogRoot != null) catalogRoot.SetActive(false);
        if (galleryRoot != null) galleryRoot.SetActive(true);
    }

    public void CloseGallery()
    {
        if (galleryRoot != null) galleryRoot.SetActive(false);
        if (catalogRoot != null) catalogRoot.SetActive(true);
    }
}