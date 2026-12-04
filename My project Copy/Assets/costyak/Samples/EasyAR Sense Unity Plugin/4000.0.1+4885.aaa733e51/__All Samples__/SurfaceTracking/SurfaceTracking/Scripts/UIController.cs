using easyar;
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sample
{
    public class UIController : MonoBehaviour
    {
        public ARSession Session;
        public GameObject[] models;               // массив выключенных моделей в сцене
        public LayerMask surfaceLayer = -1;

        private SurfaceTrackerFrameFilter tracker;
        private TouchController touchControl;
        private int currentModelIndex = 0;
        private bool placed = false;
        private GameObject currentActiveModel;    // текущая активная модель

        private void Awake()
        {
            AdaptInputSystem();

            foreach (var m in models)
                if (m != null) m.SetActive(false);

            Session.StateChanged += (state) =>
            {
                if (state == ARSession.SessionState.Ready)
                {
                    tracker = Session.Assembly.FrameFilters
                        .Where(f => f is SurfaceTrackerFrameFilter)
                        .FirstOrDefault() as SurfaceTrackerFrameFilter;
                }
            };
        }

        private void Update()
        {
            Vector2? touchForPlacement = null;

#if ENABLE_LEGACY_INPUT_MANAGER
            var touches = Input.touches.ToDictionary(t => t.fingerId, t => t.position);
            touchControl?.Update(touches);

            if (!placed && Input.touchCount == 1 && !EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId))
            {
                if (Input.touches[0].phase == UnityEngine.TouchPhase.Began)
                    touchForPlacement = Input.touches[0].position;
            }
#elif INPUTSYSTEM_PACKAGE_INSTALLED
            if (UnityEngine.InputSystem.Touchscreen.current != null)
            {
                var activeTouches = UnityEngine.InputSystem.Touchscreen.current.touches
                    .Where(t => t.isInProgress).ToList();
                var touchDict = activeTouches.ToDictionary(t => t.touchId.ReadValue(), t => t.position.ReadValue());
                touchControl?.Update(touchDict);

                if (!placed && activeTouches.Count == 1 &&
                    activeTouches[0].phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Began &&
                    !EventSystem.current.IsPointerOverGameObject(activeTouches[0].touchId.ReadValue()))
                {
                    touchForPlacement = activeTouches[0].position.ReadValue();
                }
            }
#endif
            if (touchForPlacement.HasValue)
            {
                PlaceCurrentModel(touchForPlacement.Value);
            }
        }

        private void PlaceCurrentModel(Vector2 screenPoint)
        {
            if (!tracker || !tracker.Target) return;
            if (models == null || models.Length == 0) return;
            if (currentModelIndex < 0 || currentModelIndex >= models.Length) return;

            GameObject selected = models[currentModelIndex];
            if (selected == null) return;

            selected.SetActive(true);
            selected.transform.SetParent(tracker.transform);

            if (selected.GetComponentInChildren<Collider>() == null)
                Debug.LogWarning("На модели нет коллайдера – жесты не будут работать");

            touchControl = new TouchController(selected.transform, Session.Assembly.Camera, true, true, true);

            var viewPoint = new Vector2(screenPoint.x / Screen.width, screenPoint.y / Screen.height);
            tracker.Target.AlignTo(viewPoint);

            placed = true;
            currentActiveModel = selected;
        }

        // --- Переключение моделей (работает и до, и после размещения) ---
        public void NextModel()
        {
            if (models == null || models.Length == 0) return;
            int newIndex = (currentModelIndex + 1) % models.Length;
            SwitchToModel(newIndex);
        }

        public void PreviousModel()
        {
            if (models == null || models.Length == 0) return;
            int newIndex = (currentModelIndex - 1 + models.Length) % models.Length;
            SwitchToModel(newIndex);
        }

        private void SwitchToModel(int newIndex)
        {
            if (newIndex == currentModelIndex) return;
            if (!placed)
            {
                // Просто меняем выбор до размещения
                currentModelIndex = newIndex;
                Debug.Log("Выбрана модель #" + (newIndex + 1));
                return;
            }

            // Сохраняем позицию и поворот текущей модели
            Vector3 lastPos = currentActiveModel.transform.position;
            Quaternion lastRot = currentActiveModel.transform.rotation;

            // Выключаем старую
            currentActiveModel.SetActive(false);

            // Включаем новую
            GameObject nextModel = models[newIndex];
            if (nextModel == null) return;
            nextModel.SetActive(true);

            // Привязываем к трекеру, если ещё не привязана
            if (nextModel.transform.parent != tracker.transform)
                nextModel.transform.SetParent(tracker.transform);

            // Перемещаем на место старой
            nextModel.transform.position = lastPos;
            nextModel.transform.rotation = lastRot;

            // Обновляем контроллер жестов для новой модели
            touchControl = new TouchController(nextModel.transform, Session.Assembly.Camera, true, true, true);

            // Обновляем состояние
            currentActiveModel = nextModel;
            currentModelIndex = newIndex;

            Debug.Log("Переключено на модель #" + (newIndex + 1) + " (" + nextModel.name + ")");
        }

        public void SelectModel(int index)
        {
            if (models == null || models.Length == 0) return;
            index = Mathf.Clamp(index, 0, models.Length - 1);
            if (index != currentModelIndex)
                SwitchToModel(index);
        }

        public void SwitchCenterMode()
        {
            if (Session.AvailableCenterMode.Count == 0) return;
            while (true)
            {
                Session.CenterMode = (ARSession.ARCenterMode)(((int)Session.CenterMode + 1) % Enum.GetValues(typeof(ARSession.ARCenterMode)).Length);
                if (Session.AvailableCenterMode.Contains(Session.CenterMode)) break;
            }
        }

        private void AdaptInputSystem()
        {
            if (!EventSystem.current) return;
#if ENABLE_INPUT_SYSTEM && INPUTSYSTEM_PACKAGE_INSTALLED
#if ENABLE_LEGACY_INPUT_MANAGER
            var inputMD = typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule);
            var inputM = typeof(UnityEngine.EventSystems.StandaloneInputModule);
#else
            var inputMD = typeof(UnityEngine.EventSystems.StandaloneInputModule);
            var inputM = typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule);
#endif
            if (EventSystem.current.GetComponent(inputMD)) Destroy(EventSystem.current.GetComponent(inputMD));
            if (!EventSystem.current.GetComponent(inputM)) EventSystem.current.gameObject.AddComponent(inputM);
#endif
        }
    }
}
