using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class SwipeHandler : MonoBehaviour
{
    [Header("Swipe Settings")]
    public float swipeThreshold = 0.2f;
    public float swipeTimeThreshold = 1.0f;
    public bool requireTriggerHold = true;

    [Header("Swipe Events")]
    public UnityEvent OnSwipeLeft;
    public UnityEvent OnSwipeRight;
    public UnityEvent OnSwipeUp;
    public UnityEvent OnSwipeDown;

    [Header("Debug")]
    public bool enableDebug = true;
    public LineRenderer debugLineRenderer;

    private NearFarInteractor nearFarInteractor;
    private bool isInteracting = false;
    private Vector3 startPosition;
    private Vector3 currentPosition;
    private float startTime;

    void Start()
    {
        // Получаем NearFarInteractor
        nearFarInteractor = GetComponent<NearFarInteractor>();
        if (nearFarInteractor == null)
        {
            nearFarInteractor = GetComponentInParent<NearFarInteractor>();
        }

        if (nearFarInteractor == null)
        {
            Debug.LogError("NearFarSwipeHandler: NearFarInteractor not found!");
            return;
        }

        // Настраиваем LineRenderer для дебага
        if (debugLineRenderer != null)
        {
            debugLineRenderer.positionCount = 0;
            debugLineRenderer.startWidth = 0.01f;
            debugLineRenderer.endWidth = 0.01f;
        }

        // Подписываемся на события NearFarInteractor
        nearFarInteractor.selectEntered.AddListener(OnSelectEntered);
        nearFarInteractor.selectExited.AddListener(OnSelectExited);
    }

    void Update()
    {
        if (isInteracting)
        {
            UpdateSwipeDetection();
        }
    }

    void OnSelectEntered(SelectEnterEventArgs args)
    {
        if (!enabled) return;

        StartSwipeDetection();
    }

    void OnSelectExited(SelectExitEventArgs args)
    {
        if (!enabled) return;

        EndSwipeDetection();
    }

    void StartSwipeDetection()
    {
        isInteracting = true;
        startPosition = GetInteractorPosition();
        currentPosition = startPosition;
        startTime = Time.time;

        // Визуализация для дебага
        if (enableDebug && debugLineRenderer != null)
        {
            debugLineRenderer.positionCount = 2;
            debugLineRenderer.SetPosition(0, startPosition);
            debugLineRenderer.SetPosition(1, startPosition);
        }

        if (enableDebug)
        {
            Debug.Log("NearFar Swipe: Started detection");
        }
    }

    void UpdateSwipeDetection()
    {
        currentPosition = GetInteractorPosition();

        // Проверяем условие триггера если требуется
        if (requireTriggerHold)
        {
            if (!IsTriggerPressed())
            {
                EndSwipeDetection();
                return;
            }
        }

        // Обновляем визуализацию для дебага
        if (enableDebug && debugLineRenderer != null && debugLineRenderer.positionCount > 1)
        {
            debugLineRenderer.SetPosition(1, currentPosition);
        }
    }

    void EndSwipeDetection()
    {
        if (!isInteracting) return;

        float swipeTime = Time.time - startTime;
        Vector3 swipeDelta = currentPosition - startPosition;
        float swipeDistance = swipeDelta.magnitude;

        // Проверяем условия свайпа
        if (swipeTime <= swipeTimeThreshold && swipeDistance >= swipeThreshold)
        {
            DetectSwipeDirection(swipeDelta, swipeDistance);
        }

        // Сбрасываем состояние
        isInteracting = false;

        // Очищаем визуализацию
        if (debugLineRenderer != null)
        {
            debugLineRenderer.positionCount = 0;
        }

        if (enableDebug)
        {
            Debug.Log($"NearFar Swipe: Ended - Delta: {swipeDelta}, Distance: {swipeDistance:F3}, Time: {swipeTime:F2}");
        }
    }

    void DetectSwipeDirection(Vector3 swipeDelta, float swipeDistance)
    {
        Vector3 normalizedDelta = swipeDelta / swipeDistance;

        float absX = Mathf.Abs(normalizedDelta.x);
        float absY = Mathf.Abs(normalizedDelta.y);
        float absZ = Mathf.Abs(normalizedDelta.z);

        if (absX > absY && absX > absZ)
        {
            if (normalizedDelta.x > 0)
            {
                OnSwipeRight.Invoke();
                if (enableDebug) Debug.Log("NearFar Swipe: Right");
            }
            else
            {
                OnSwipeLeft.Invoke();
                if (enableDebug) Debug.Log("NearFar Swipe: Left");
            }
        }
        else if (absY > absX && absY > absZ)
        {
            if (normalizedDelta.y > 0)
            {
                OnSwipeUp.Invoke();
                if (enableDebug) Debug.Log("NearFar Swipe: Up");
            }
            else
            {
                OnSwipeDown.Invoke();
                if (enableDebug) Debug.Log("NearFar Swipe: Down");
            }
        }
    }

    Vector3 GetInteractorPosition()
    {
        // Получаем позицию из NearFarInteractor
        if (nearFarInteractor != null)
        {
            return nearFarInteractor.transform.position;
        }
        return transform.position;
    }

    bool IsTriggerPressed()
    {
        // Для NearFarInteractor проверяем через Input
        if (nearFarInteractor != null)
        {
            // Проверяем активацию через Input System
            return Input.GetAxis("XRI_Right_Trigger") > 0.1f ||
                   Input.GetAxis("XRI_Left_Trigger") > 0.1f;
        }

        return false;
    }

    // Публичные методы
    public void ForceStartSwipe()
    {
        StartSwipeDetection();
    }

    public void ForceEndSwipe()
    {
        EndSwipeDetection();
    }

    public void SetSwipeEnabled(bool enabled)
    {
        this.enabled = enabled;
        if (!enabled && isInteracting)
        {
            EndSwipeDetection();
        }
    }

    void OnDestroy()
    {
        if (nearFarInteractor != null)
        {
            nearFarInteractor.selectEntered.RemoveListener(OnSelectEntered);
            nearFarInteractor.selectExited.RemoveListener(OnSelectExited);
        }
    }
}