using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class NearFarSwipeZone : MonoBehaviour
{
    [Header("Swipe Zone Settings")]
    public float swipeThreshold = 0.3f;
    public float swipeTimeThreshold = 1.5f;
    public bool requireTrigger = true;

    [Header("Visual Feedback")]
    public Renderer zoneRenderer;
    public Material normalMaterial;
    public Material activeMaterial;

    [Header("Swipe Events")]
    public UnityEvent OnSwipeLeft;
    public UnityEvent OnSwipeRight;
    public UnityEvent OnSwipeUp;
    public UnityEvent OnSwipeDown;

    [Header("Debug")]
    public bool enableDebug = true;

    private XRSimpleInteractable interactable;
    private bool isInteracting = false;
    private Vector3 interactionStartPoint;
    private float interactionStartTime;
    private IXRInteractor interactingInteractor;

    void Start()
    {
        // Создаем или получаем компонент взаимодействия
        interactable = GetComponent<XRSimpleInteractable>();
        if (interactable == null)
        {
            interactable = gameObject.AddComponent<XRSimpleInteractable>();
        }

        // Настраиваем коллайдер если его нет
        if (GetComponent<Collider>() == null)
        {
            BoxCollider collider = gameObject.AddComponent<BoxCollider>();
            collider.isTrigger = true;
            collider.size = new Vector3(1f, 1f, 0.1f);
        }

        // Подписываемся на события
        interactable.selectEntered.AddListener(OnInteractionStarted);
        interactable.selectExited.AddListener(OnInteractionEnded);

        UpdateVisualFeedback(false);
    }

    void OnInteractionStarted(SelectEnterEventArgs args)
    {
        if (!enabled) return;

        // Проверяем, что это NearFarInteractor
        if (!IsNearFarInteractor(args.interactorObject))
            return;

        isInteracting = true;
        interactingInteractor = args.interactorObject;
        interactionStartPoint = GetInteractionPoint(args.interactorObject);
        interactionStartTime = Time.time;

        UpdateVisualFeedback(true);

        if (enableDebug) Debug.Log("NearFar Swipe Zone: Interaction started");
    }

    void OnInteractionEnded(SelectExitEventArgs args)
    {
        if (!isInteracting) return;

        Vector3 interactionEndPoint = GetInteractionPoint(args.interactorObject);
        ProcessSwipe(interactionStartPoint, interactionEndPoint);

        isInteracting = false;
        interactingInteractor = null;

        UpdateVisualFeedback(false);

        if (enableDebug) Debug.Log("NearFar Swipe Zone: Interaction ended");
    }

    void Update()
    {
        if (isInteracting && requireTrigger)
        {
            if (!IsTriggerPressed(interactingInteractor))
            {
                if (interactingInteractor != null)
                {
                    Vector3 currentPoint = GetInteractionPoint(interactingInteractor);
                    ProcessSwipe(interactionStartPoint, currentPoint);
                }

                isInteracting = false;
                interactingInteractor = null;
                UpdateVisualFeedback(false);
            }
        }
    }

    Vector3 GetInteractionPoint(IXRInteractor interactor)
    {
        // Получаем точку взаимодействия в локальных координатах зоны
        return transform.InverseTransformPoint(interactor.transform.position);
    }

    void ProcessSwipe(Vector3 startPoint, Vector3 endPoint)
    {
        float swipeTime = Time.time - interactionStartTime;
        Vector3 swipeDelta = endPoint - startPoint;
        float swipeDistance = swipeDelta.magnitude;

        if (swipeTime <= swipeTimeThreshold && swipeDistance >= swipeThreshold)
        {
            Vector3 localDelta = transform.InverseTransformVector(swipeDelta);
            DetectSwipeDirection(localDelta.normalized);
        }
    }

    void DetectSwipeDirection(Vector3 localDirection)
    {
        float absX = Mathf.Abs(localDirection.x);
        float absY = Mathf.Abs(localDirection.y);

        if (absX > absY)
        {
            if (localDirection.x > 0)
            {
                OnSwipeRight.Invoke();
                if (enableDebug) Debug.Log("NearFar Swipe Zone: Swipe Right");
            }
            else
            {
                OnSwipeLeft.Invoke();
                if (enableDebug) Debug.Log("NearFar Swipe Zone: Swipe Left");
            }
        }
        else
        {
            if (localDirection.y > 0)
            {
                OnSwipeUp.Invoke();
                if (enableDebug) Debug.Log("NearFar Swipe Zone: Swipe Up");
            }
            else
            {
                OnSwipeDown.Invoke();
                if (enableDebug) Debug.Log("NearFar Swipe Zone: Swipe Down");
            }
        }
    }

    bool IsNearFarInteractor(IXRInteractor interactor)
    {
        // Проверяем, является ли интерфейс NearFarInteractor
        return interactor.transform.GetComponent<NearFarInteractor>() != null;
    }

    bool IsTriggerPressed(IXRInteractor interactor)
    {
        // Проверяем нажатие триггера через Input System
        return Input.GetAxis("XRI_Right_Trigger") > 0.1f ||
               Input.GetAxis("XRI_Left_Trigger") > 0.1f;
    }

    void UpdateVisualFeedback(bool active)
    {
        if (zoneRenderer != null && normalMaterial != null && activeMaterial != null)
        {
            zoneRenderer.material = active ? activeMaterial : normalMaterial;
        }
    }

    public void SetZoneActive(bool active)
    {
        enabled = active;
        if (!active && isInteracting)
        {
            isInteracting = false;
            UpdateVisualFeedback(false);
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = isInteracting ? Color.green : Color.blue;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(Vector3.zero, Vector3.one);

        // Показываем направление свайпа
        if (isInteracting && interactingInteractor != null)
        {
            Vector3 currentPoint = GetInteractionPoint(interactingInteractor);
            Gizmos.color = Color.red;
            Gizmos.DrawLine(interactionStartPoint, currentPoint);
        }
    }

    void OnDestroy()
    {
        if (interactable != null)
        {
            interactable.selectEntered.RemoveListener(OnInteractionStarted);
            interactable.selectExited.RemoveListener(OnInteractionEnded);
        }
    }
}