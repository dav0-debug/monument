using UnityEngine;
using UnityEngine.UI;
using TMPro; // Добавлено для TextMeshPro

public class PhotoGallery : MonoBehaviour
{
    [System.Serializable]
    public class PhotoEntry
    {
        public Sprite photo;
        [TextArea] public string description; // Сюда вписывается текст в инспекторе
    }

    [Header("UI элементы (внутри GalleryRoot)")]
    [SerializeField] private Image photoDisplay;
    [Tooltip("TextMeshPro для счетчика (например, '1 / 5')")]
    [SerializeField] private TMP_Text counterText;
    [Tooltip("TextMeshPro для описания фотографии")]
    [SerializeField] private TMP_Text descriptionText;

    [Header("Галерея")]
    [SerializeField] private PhotoEntry[] gallery;

    [Header("Свайп")]
    [SerializeField] private float swipeThreshold = 50f;
    [SerializeField] private float tapMaxMove = 30f;

    [Header("Зум")]
    [SerializeField] private bool enableZoom = true;
    [SerializeField] private float minZoom = 1f;
    [SerializeField] private float maxZoom = 4f;

    private int currentIndex = 0;
    private float currentZoom = 1f;
    private float targetZoom = 1f;
    private bool pinching;
    private float lastPinchDist;
    private bool dragging;
    private Vector2 lastTouchPos;
    private Vector2 dragStartPos;
    private float lastTapTime = -10f;

    private RectTransform rt;
    private Canvas canvas;

    private void Start()
    {
        if (photoDisplay != null)
        {
            photoDisplay.type = Image.Type.Simple;
            photoDisplay.preserveAspect = true;
            rt = photoDisplay.rectTransform;

            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            rt.localScale = Vector3.one;
            rt.anchoredPosition = Vector2.zero;
        }

        canvas = GetComponentInParent<Canvas>();
        UpdateView();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow)) PreviousPhoto();
        else if (Input.GetKeyDown(KeyCode.RightArrow)) NextPhoto();
        if (Input.GetKeyDown(KeyCode.R)) ResetZoom();

        HandleInput();
        ApplyZoom();
        ClampPan();
    }

    public void SetEntries(PhotoEntry[] entries, int startIndex = 0)
    {
        gallery = entries;
        currentIndex = Mathf.Clamp(startIndex, 0, (entries?.Length ?? 1) - 1);
        ResetZoom();
        UpdateView();
    }

    private void HandleInput()
    {
        int tc = Input.touchCount;
        if (enableZoom && tc >= 2)
        {
            Touch t0 = Input.GetTouch(0), t1 = Input.GetTouch(1);
            float dist = Vector2.Distance(t0.position, t1.position);
            if (!pinching) { pinching = true; lastPinchDist = dist; }
            else if (lastPinchDist > 0.001f)
            {
                float ratio = dist / lastPinchDist;
                targetZoom = Mathf.Clamp(targetZoom * ratio, minZoom, maxZoom);
                lastPinchDist = dist;
            }
            dragging = false;
            return;
        }
        pinching = false;

        if (tc == 1)
        {
            Touch t = Input.GetTouch(0);
            ProcessDrag(t.position, t.phase);
        }
        else if (tc == 0 && Input.mousePresent)
        {
            if (Input.GetMouseButtonDown(0)) ProcessDrag(Input.mousePosition, TouchPhase.Began);
            else if (Input.GetMouseButton(0)) ProcessDrag(Input.mousePosition, TouchPhase.Moved);
            else if (Input.GetMouseButtonUp(0)) ProcessDrag(Input.mousePosition, TouchPhase.Ended);
        }
    }

    private void ProcessDrag(Vector2 pos, TouchPhase phase)
    {
        switch (phase)
        {
            case TouchPhase.Began:
                lastTouchPos = pos;
                dragStartPos = pos;
                dragging = true;
                break;
            case TouchPhase.Moved:
                if (!dragging) return;
                Vector2 delta = pos - lastTouchPos;
                lastTouchPos = pos;
                if (enableZoom && currentZoom > 1.01f && rt != null)
                {
                    float sf = canvas != null ? canvas.scaleFactor : 1f;
                    if (sf < 0.001f) sf = 1f;
                    rt.anchoredPosition += delta / sf;
                }
                break;
            case TouchPhase.Ended:
                if (!dragging) return;
                dragging = false;
                float moveDist = (pos - dragStartPos).magnitude;
                if (enableZoom && moveDist < tapMaxMove)
                {
                    if (Time.time - lastTapTime < 0.3f)
                    {
                        if (currentZoom > 1.01f) ResetZoom();
                        else targetZoom = Mathf.Min(maxZoom, 2.5f);
                        lastTapTime = -10f;
                    }
                    else lastTapTime = Time.time;
                    return;
                }
                if (!enableZoom || currentZoom <= 1.01f)
                {
                    Vector2 d = pos - dragStartPos;
                    if (Mathf.Abs(d.x) > swipeThreshold)
                    {
                        if (d.x < 0) NextPhoto();
                        else PreviousPhoto();
                    }
                }
                break;
        }
    }

    private void ApplyZoom()
    {
        if (!enableZoom) { currentZoom = 1f; targetZoom = 1f; }
        currentZoom = Mathf.Lerp(currentZoom, targetZoom, Time.deltaTime * 20f);
        if (Mathf.Abs(currentZoom - targetZoom) < 0.001f) currentZoom = targetZoom;
        if (rt != null) rt.localScale = new Vector3(currentZoom, currentZoom, 1f);
    }

    private void ClampPan()
    {
        if (rt == null || photoDisplay == null || photoDisplay.sprite == null) return;
        if (currentZoom <= 1.001f) { rt.anchoredPosition = Vector2.zero; return; }

        RectTransform parentRect = rt.parent as RectTransform;
        if (parentRect == null && canvas != null) parentRect = canvas.rootCanvas.transform as RectTransform;
        if (parentRect == null) return;

        Vector2 parentSize = parentRect.rect.size;
        if (parentSize.x < 1f || parentSize.y < 1f) return;

        float spriteAspect = photoDisplay.sprite.rect.width / Mathf.Max(1f, photoDisplay.sprite.rect.height);
        float areaW = parentSize.x * currentZoom;
        float areaH = parentSize.y * currentZoom;

        float spriteW, spriteH;
        float areaAspect = areaW / areaH;
        if (areaAspect > spriteAspect) { spriteH = areaH; spriteW = areaH * spriteAspect; }
        else { spriteW = areaW; spriteH = areaW / spriteAspect; }

        float maxX = Mathf.Max(0f, (spriteW - parentSize.x) * 0.5f);
        float maxY = Mathf.Max(0f, (spriteH - parentSize.y) * 0.5f);

        Vector2 p = rt.anchoredPosition;
        p.x = Mathf.Clamp(p.x, -maxX, maxX);
        p.y = Mathf.Clamp(p.y, -maxY, maxY);
        rt.anchoredPosition = p;
    }

    public void ResetZoom()
    {
        targetZoom = minZoom;
        currentZoom = minZoom;
        if (rt != null)
        {
            rt.anchoredPosition = Vector2.zero;
            rt.localScale = new Vector3(currentZoom, currentZoom, 1f);
        }
    }

    public void NextPhoto()
    {
        if (gallery == null || gallery.Length == 0) return;
        currentIndex = (currentIndex + 1) % gallery.Length;
        ResetZoom();
        UpdateView();
    }

    public void PreviousPhoto()
    {
        if (gallery == null || gallery.Length == 0) return;
        currentIndex = (currentIndex - 1 + gallery.Length) % gallery.Length;
        ResetZoom();
        UpdateView();
    }

    // --- ВОТ ЗДЕСЬ ПРОИСХОДИТ ПОДСТАНОВКА ДАННЫХ ---
    private void UpdateView()
    {
        if (gallery == null || gallery.Length == 0)
        {
            if (photoDisplay) photoDisplay.sprite = null;
            if (counterText) counterText.text = "0 / 0";
            if (descriptionText) descriptionText.text = "";
            return;
        }

        PhotoEntry e = gallery[currentIndex];

        // Подставляем картинку
        if (photoDisplay) photoDisplay.sprite = e.photo;

        // Подставляем счетчик
        if (counterText) counterText.text = $"{currentIndex + 1} / {gallery.Length}";

        // Подставляем описание (текст)
        if (descriptionText) descriptionText.text = e.description;
    }
}