using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using System.Collections;

public class SmartGrabInteractable : PartChildable
{
    [Header("Root Settings")]
    public Transform rootTransform; // Корневой трансформ для перемещения
    public bool useRootWhenInPlace = true;

    [Header("Part Settings")]
    public bool isInPlace = false;

    private Vector3 initialLocalPosition;
    private Quaternion initialLocalRotation;
    private Transform originalParent;
    private Transform rootOriginalParent;
    private Vector3 rootInitialPosition;
    private Quaternion rootInitialRotation;
    private bool isParentSwapped = false;
    private Vector3 savedRootWorldPosition;
    private Quaternion savedRootWorldRotation;

    protected override void Awake()
    {
        base.Awake();

        // Сохраняем начальные трансформы
        initialLocalPosition = transform.localPosition;
        initialLocalRotation = transform.localRotation;
        originalParent = transform.parent;

        // Если rootTransform не назначен, используем родителя
        if (rootTransform == null)
            rootTransform = transform.parent;

        // Сохраняем оригинальные трансформы корневого объекта
        if (rootTransform != null)
        {
            rootOriginalParent = rootTransform.parent;
            rootInitialPosition = rootTransform.position;
            rootInitialRotation = rootTransform.rotation;
        }
    }

    protected override void OnSelectEntering(SelectEnterEventArgs args)
    {

        //Debug.Log($"Select Entering on {this}");
        // Если объект на месте - меняем родителя корневого объекта


        //Debug.Log($"isInPlace {isInPlace}");  
        //Debug.Log($"useRootWhenInPlace {useRootWhenInPlace}");
        //Debug.Log($"rootTransform {rootTransform != null}");
        if (isInPlace && useRootWhenInPlace && rootTransform != null)
        {
            //Debug.Log($"Меняем родителя корневого объекта на дочерний {this}");
            SwapParentHierarchy();
        }

        base.OnSelectEntering(args);
    }

   

    protected override void OnSelectExiting(SelectExitEventArgs args)
    {
        base.OnSelectExiting(args);

        // Если была смена родителя - возвращаем иерархию обратно
        if (isParentSwapped)
        {
            //Debug.Log($"Возвращаем иерархию обратно {this}");
            RestoreParentHierarchy();
        }
    }

    private void SwapParentHierarchy()
    {
        if (isParentSwapped || rootTransform == null) return;

        // Сохраняем мировые трансформы корневого объекта ДО смены родителя
        savedRootWorldPosition = rootTransform.position;
        savedRootWorldRotation = rootTransform.rotation;

        // Сохраняем мировую позицию дочернего объекта
        Vector3 childWorldPosition = transform.position;
        Quaternion childWorldRotation = transform.rotation;

        // 1. Сохраняем всех детей корневого объекта (кроме текущего дочернего)
        var rootChildren = new System.Collections.Generic.List<Transform>();
        foreach (Transform child in rootTransform)
        {
            if (child != transform) // Исключаем текущий дочерний объект
            {
                rootChildren.Add(child);
            }
        }

        // 2. Временно отключаем всех детей корневого объекта
        foreach (var child in rootChildren)
        {
            child.SetParent(null);
        }

        // 3. Делаем корневой объект ребенком дочернего
        rootTransform.SetParent(transform);

        // 4. Восстанавливаем мировые позиции
        rootTransform.position = savedRootWorldPosition;
        rootTransform.rotation = savedRootWorldRotation;
        transform.position = childWorldPosition;
        transform.rotation = childWorldRotation;

        // 5. Возвращаем детей обратно к корневому объекту
        foreach (var child in rootChildren)
        {
            child.SetParent(rootTransform);
        }

        isParentSwapped = true;

        //Debug.Log($"Иерархия изменена. Теперь {rootTransform.name} является ребенком {transform.name}");
    }

    private void RestoreParentHierarchy()
    {
        if (!isParentSwapped || rootTransform == null) return;

        // Сохраняем текущие мировые трансформы корневого объекта
        Vector3 currentRootWorldPosition = rootTransform.position;
        Quaternion currentRootWorldRotation = rootTransform.rotation;

        // Сохраняем мировую позицию дочернего объекта
        Vector3 childWorldPosition = transform.position;
        Quaternion childWorldRotation = transform.rotation;

        // 1. Сохраняем всех детей корневого объекта (кроме текущего дочернего)
        var rootChildren = new System.Collections.Generic.List<Transform>();
        foreach (Transform child in rootTransform)
        {
            if (child != transform) // Исключаем текущий дочерний объект
            {
                rootChildren.Add(child);
            }
        }

        // 2. Временно отключаем всех детей корневого объекта
        foreach (var child in rootChildren)
        {
            child.SetParent(null);
        }

        // 3. Возвращаем корневой объект к оригинальному родителю
        rootTransform.SetParent(rootOriginalParent);

        // 4. Восстанавливаем мировые трансформы корневого объекта
        rootTransform.position = currentRootWorldPosition;
        rootTransform.rotation = currentRootWorldRotation;

        // 5. Возвращаем дочерний объект к корневому
        transform.SetParent(rootTransform);

        // 6. Восстанавливаем локальные трансформы дочернего объекта
        transform.localPosition = initialLocalPosition;
        transform.localRotation = initialLocalRotation;

        // 7. Восстанавливаем мировую позицию дочернего объекта
        // (чтобы он остался на том же месте где был при отпускании)
        transform.position = childWorldPosition;
        transform.rotation = childWorldRotation;

        // 8. Возвращаем детей обратно к корневому объекту
        foreach (var child in rootChildren)
        {
            child.SetParent(rootTransform);
        }

        isParentSwapped = false;

        //Debug.Log($"Иерархия восстановлена. {rootTransform.name} снова родитель {transform.name}");
    }

    // Метод для установки состояния "на месте"
    public void SetInPlace(bool inPlace, Transform newRoot = null)
    {
        bool wasInPlace = isInPlace;
        isInPlace = inPlace;

        if (newRoot != null)
        {
            rootTransform = newRoot;
            rootOriginalParent = rootTransform.parent;
        }

        if (isInPlace)
        {
            // Фиксируем позицию при установке на место
            if (rootTransform != null && !isParentSwapped)
            {
                transform.SetParent(rootTransform);
                transform.localPosition = initialLocalPosition;
                transform.localRotation = initialLocalRotation;
            }
        }
        else
        {
            // Возвращаем оригинального родителя
            if (!isParentSwapped)
            {
                transform.SetParent(originalParent);
            }

            // Если была смена родителя и объект выбран - возвращаем иерархию
            if (isParentSwapped && isSelected)
            {
                RestoreParentHierarchy();
            }
        }
    }

    // Для отладки в редакторе
    private void OnValidate()
    {
        if (rootTransform == null)
            rootTransform = transform.parent;
    }

    private void Update()
    {
        // Отладочная информация
        if (Debug.isDebugBuild && isSelected)
        {
            Debug.DrawLine(transform.position, rootTransform.position, Color.red);
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Визуализация связей в редакторе
        if (rootTransform != null)
        {
            Gizmos.color = isParentSwapped ? Color.green : Color.blue;
            Gizmos.DrawLine(transform.position, rootTransform.position);

            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(rootTransform.position, Vector3.one * 0.1f);

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(transform.position, Vector3.one * 0.05f);
        }
    }
}