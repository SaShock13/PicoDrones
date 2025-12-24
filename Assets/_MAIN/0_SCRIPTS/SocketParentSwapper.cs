using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class SocketParentSwapper : MonoBehaviour
{
    [Header("Socket Reference")]
    [SerializeField] private XRSocketInteractor socketInteractor;

    [Header("Settings")]
    [SerializeField] private bool swapOnAttach = true;
    [SerializeField] private bool restoreOnDetach = true;
    [SerializeField] private bool maintainWorldPosition = true;

    private Transform originalParent;
    private Transform currentlyAttachedObject;
    private bool isParentSwapped = false;

    // Компоненты для временного отключения
    private Rigidbody rb;
    private bool wasKinematic;
    private bool useGravity;

    private void Awake()
    {
        if (socketInteractor == null)
        {
            Debug.LogError("Socket Interactor is not assigned! Please assign in inspector.", this);
            return;
        }

        // Сохраняем оригинального родителя этого объекта
        originalParent = transform.parent;

        // Получаем Rigidbody если есть
        rb = GetComponent<Rigidbody>();

        // Подписываемся на события сокета
        //Debug.Log($"Socket Parent Swapper initialized on {gameObject.name}");
    }

    private void OnEnable()
    {
        
        socketInteractor.selectEntered.AddListener(OnSocketAttached);
        socketInteractor.selectExited.AddListener(OnSocketDetached);
    }

    private void OnSocketAttached(SelectEnterEventArgs args)
    {
        if (!swapOnAttach) return;

        currentlyAttachedObject = args.interactableObject.transform;

        //Debug.Log($"Object {currentlyAttachedObject.name} attached to socket. Making it parent of {gameObject.name}");

        // Временно отключаем физику
        DisablePhysics();

        // Сохраняем текущие мировые трансформы этого объекта
        Vector3 worldPosition = transform.position;
        Quaternion worldRotation = transform.rotation;
        var attachedPosition = currentlyAttachedObject.position;
        var attachedRotation = currentlyAttachedObject.rotation;
        currentlyAttachedObject.parent = null;

        // Делаем присоединенный объект родителем этого объекта
        transform.SetParent(currentlyAttachedObject, true); // worldPositionStays = true

        // Восстанавливаем мировые позиции если нужно
        if (maintainWorldPosition)
        {
            transform.position = worldPosition;
            transform.rotation = worldRotation;
        }

        socketInteractor.enabled = false;
        //isParentSwapped = true;

        //Debug.Log($"{gameObject.name} is now child of {currentlyAttachedObject.name}");
    }



    private void OnSocketDetached(SelectExitEventArgs args)
    {
        if (!restoreOnDetach || !isParentSwapped) return;

        //Debug.Log($"Object {currentlyAttachedObject.name} detached from socket. Restoring original parent for {gameObject.name}");

        // Сохраняем текущие мировые трансформы этого объекта
        Vector3 worldPosition = transform.position;
        Quaternion worldRotation = transform.rotation;

        // Возвращаем этот объект к оригинальному родителю
        transform.SetParent(originalParent, true); // worldPositionStays = true

        // Восстанавливаем мировые позиции если нужно
        if (maintainWorldPosition)
        {
            transform.position = worldPosition;
            transform.rotation = worldRotation;
        }

        // Включаем физику обратно
        EnablePhysics();

        currentlyAttachedObject = null;
        isParentSwapped = false;

        //Debug.Log($"{gameObject.name} returned to original parent {originalParent?.name ?? "None"}");
    }

    private void DisablePhysics()
    {
        if (rb != null)
        {
            wasKinematic = rb.isKinematic;
            useGravity = rb.useGravity;

            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }

    private void EnablePhysics()
    {
        if (rb != null)
        {
            rb.isKinematic = wasKinematic;
            rb.useGravity = useGravity;
        }
    }

    // Альтернативный вариант: использовать привязку позиции вместо смены родителя
    private void Update()
    {
        // Если нужно перемещать объект без смены родителя
        if (isParentSwapped && currentlyAttachedObject != null && !maintainWorldPosition)
        {
            // Дополнительная логика для плавного следования
            // transform.position = currentlyAttachedObject.position;
            // transform.rotation = currentlyAttachedObject.rotation;
        }
    }

    // Публичные методы для ручного управления
    public void ForceSwapToAttached()
    {
        if (socketInteractor.hasSelection && socketInteractor.firstInteractableSelected != null)
        {
            currentlyAttachedObject = socketInteractor.firstInteractableSelected.transform;

            DisablePhysics();

            Vector3 worldPosition = transform.position;
            Quaternion worldRotation = transform.rotation;

            transform.SetParent(currentlyAttachedObject, true);

            if (maintainWorldPosition)
            {
                transform.position = worldPosition;
                transform.rotation = worldRotation;
            }

            isParentSwapped = true;
        }
    }

    public void ForceRestoreOriginalParent()
    {
        if (isParentSwapped)
        {
            Vector3 worldPosition = transform.position;
            Quaternion worldRotation = transform.rotation;

            transform.SetParent(originalParent, true);

            if (maintainWorldPosition)
            {
                transform.position = worldPosition;
                transform.rotation = worldRotation;
            }

            EnablePhysics();

            currentlyAttachedObject = null;
            isParentSwapped = false;
        }
    }

    // Метод для смены оригинального родителя
    public void SetOriginalParent(Transform newParent)
    {
        originalParent = newParent;
    }

    // Свойства для доступа из других скриптов
    public bool IsParentSwapped => isParentSwapped;
    public Transform CurrentlyAttachedObject => currentlyAttachedObject;
    public Transform OriginalParent => originalParent;

    private void OnDestroy()
    {
        // Отписываемся от событий при уничтожении
        if (socketInteractor != null)
        {
            socketInteractor.selectEntered.RemoveListener(OnSocketAttached);
            socketInteractor.selectExited.RemoveListener(OnSocketDetached);
        }
    }

    // Для отладки в редакторе
    private void OnValidate()
    {
        if (socketInteractor == null)
        {
            //Debug.LogWarning("Please assign Socket Interactor in inspector!", this);
        }
    }
}