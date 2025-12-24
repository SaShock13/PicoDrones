using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using Zenject;
using System.Collections;

public class UIPart_exp : MonoBehaviour
{
    [Tooltip("Префаб копии, которая будет оставаться на месте")]
    public GameObject clonePrefab;
    public Transform originalParent;
    public bool isClonable = true;
    private int cloneNum = 1;
    private string origName;

    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private Vector3 originalScale;

    private XRGrabInteractable grabInteractable;
    private bool isProcessing = false; // Защита от повторных вызовов

    [Inject] private DiContainer _container;

    private void Awake()
    {
        originalParent = transform.parent;
        grabInteractable = GetComponent<XRGrabInteractable>();
        grabInteractable.selectEntered.AddListener(OnSelectEntered);
        origName = gameObject.name;
        originalPosition = transform.position;
        originalRotation = transform.rotation;
        originalScale = transform.localScale;
    }

    private void OnDestroy()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.RemoveListener(OnSelectEntered);
        }
    }

    private void OnSelectEntered(SelectEnterEventArgs args)
    {
        if (isClonable && !isProcessing)
        {
            StartCoroutine(MakeCloneWithDelay(args.interactorObject, args.manager));
        }
    }

    private IEnumerator MakeCloneWithDelay(IXRSelectInteractor interactor, XRInteractionManager manager)
    {
        if (isProcessing) yield break;

        isProcessing = true;

        // Ждем один кадр чтобы гарантировать что объект уже переместился
        yield return null;

        // Создаем клон на оригинальной позиции
        GameObject clone = _container.InstantiatePrefab(
            clonePrefab,
            originalPosition,
            originalRotation,
            originalParent
        );

        // Настраиваем клон
        clone.name = $"{origName}{cloneNum++}";
        clone.transform.localScale = originalScale;

        // Настраиваем компоненты клона
        SetupClone(clone);

        // Убираем аниматор у оригинала если есть
        var animator = GetComponent<Animator>();
        if (animator != null)
        {
            Destroy(animator);
        }

        isClonable = false;

        // Включаем коллайдеры после небольшой задержки
        yield return new WaitForSeconds(0.1f);
        EnableCloneColliders(clone);

        isProcessing = false;
    }

    private void SetupClone(GameObject clone)
    {
        var cloneUIPart = clone.GetComponent<UIPart>();
        if (cloneUIPart != null)
        {
            cloneUIPart.originalParent = originalParent;
            cloneUIPart.isClonable = true; // Клон тоже может клонироваться
        }

        // Настраиваем grab interactable клона
        var cloneGrab = clone.GetComponent<XRGrabInteractable>();
        if (cloneGrab != null)
        {
            // Убеждаемся что клон готов к взаимодействию
            cloneGrab.enabled = true;

            // Настраиваем те же параметры что у оригинала
            cloneGrab.trackPosition = grabInteractable.trackPosition;
            cloneGrab.trackRotation = grabInteractable.trackRotation;
            cloneGrab.throwOnDetach = grabInteractable.throwOnDetach;
        }

        // Временно делаем коллайдеры триггерами
        var colliders = clone.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.isTrigger = true;
        }
    }

    private void EnableCloneColliders(GameObject clone)
    {
        var colliders = clone.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.isTrigger = false;
        }
    }

    // Альтернативный вариант - более безопасный
    private IEnumerator MakeCloneSafe(IXRSelectInteractor interactor, XRInteractionManager manager)
    {
        if (isProcessing) yield break;

        isProcessing = true;

        // Сохраняем ссылку на оригинал
        var originalInteractable = grabInteractable;

        // Ждем конец кадра
        yield return new WaitForEndOfFrame();

        try
        {
            // Создаем клон
            GameObject clone = _container.InstantiatePrefab(
                clonePrefab,
                originalPosition,
                originalRotation,
                originalParent
            );

            clone.name = $"{origName}{cloneNum++}";
            clone.transform.localScale = originalScale;

            // Настраиваем клон
            var cloneGrab = clone.GetComponent<XRGrabInteractable>();
            if (cloneGrab != null)
            {
                cloneGrab.enabled = true;
            }

            // Убираем аниматор у оригинала
            var animator = GetComponent<Animator>();
            if (animator != null)
            {
                Destroy(animator);
            }

            isClonable = false;

            // Даем время на инициализацию
            yield return new WaitForSeconds(0.05f);

            // Включаем коллайдеры клона
            var cloneColliders = clone.GetComponentsInChildren<Collider>();
            foreach (var collider in cloneColliders)
            {
                collider.isTrigger = false;
            }
        }
        finally
        {
            isProcessing = false;
        }
    }

    // Метод для принудительного сброса состояния
    public void ResetCloneState()
    {
        isProcessing = false;
    }

    // Визуализация оригинальной позиции в редакторе
    private void OnDrawGizmosSelected()
    {
        if (Application.isPlaying)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(originalPosition, Vector3.one * 0.05f);
            Gizmos.DrawLine(transform.position, originalPosition);
        }
    }

    private void OnValidate()
    {
        if (Application.isPlaying) return;

        originalPosition = transform.position;
        originalRotation = transform.rotation;
        originalScale = transform.localScale;
    }
}