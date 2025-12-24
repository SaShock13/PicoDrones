using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using Zenject;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class UIPart_reversed : MonoBehaviour  // todo сделать превью меша из префаба с коллайдером, доработать CreatePreviewExactHierarchy();
{
    [Tooltip("Префаб копии, которая будет уходить в руку")]
    public GameObject partPrefab;
    public Transform originalParent;
    public bool isClonable = true;

    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private Vector3 originalScale;

    private XRGrabInteractable grabInteractable;
    private bool isProcessing = false;

    private MeshRenderer originalRenderer;

    [SerializeField] private Material previewMaterial; // Опционально
    [SerializeField] private Transform previewParent;
    [SerializeField] private TMP_Text partNameText; 

    [Header("Default Material Settings")]
    public bool useDefaultMaterial = true;
    public string defaultMaterialPath = "Materials/PreviewMaterial"; // Путь в папке Resources
    private AudioSource clickOutSound;

    private DiContainer _container;
    private Selector _selector;

    private Transform _cloneParent;

    [Inject]
    public void Construct(DiContainer container, Selector selector)
    {
        _container = container;
        _selector = selector;
    }


    private void Awake()
    {
        originalRenderer = GetComponentInChildren<MeshRenderer>();
        originalRenderer.enabled = false;
        originalParent = transform.parent;
        grabInteractable = GetComponent<XRGrabInteractable>();
        grabInteractable.selectEntered.AddListener(OnSelectEntered);
        clickOutSound = GetComponent<AudioSource>();
        clickOutSound.playOnAwake = false;
        _cloneParent = GameObject.Find("ConstructorEvironmentObjects").transform;

        grabInteractable.enabled = true;
    }

    private void Start()
    {
        CreateSimplePreview();

        
    }



    private void CreateSimplePreview()
    {
        if (partPrefab == null) return;

       
        var dronePart = partPrefab.GetComponent<DronePart>();
        partNameText.text = dronePart!=null ? dronePart.PartName : "Деталь";


        // Находим объект с мешем в префабе
        MeshFilter meshFilterInPrefab = partPrefab.GetComponentInChildren<MeshFilter>();
        if (meshFilterInPrefab == null) return;


        GameObject meshObject = new GameObject("PreviewMesh");
        meshObject.transform.SetParent(previewParent);

        //ВЫЧИСЛЯЕМ ОТНОСИТЕЛЬНЫЙ МАСШТАБ ОБЪЕКТА С МЕШЕМ ОТНОСИТЕЛЬНО КОРНЯ ПРЕФАБА
       Vector3 relativeScale = CalculateRelativeScale(meshFilterInPrefab.transform, partPrefab.transform);
        meshObject.transform.localScale = relativeScale;

        meshObject.transform.localPosition = Vector3.zero;
        meshObject.transform.localRotation = meshFilterInPrefab.transform.rotation;

        //Копируем меш
        MeshFilter newMeshFilter = meshObject.AddComponent<MeshFilter>();
        newMeshFilter.mesh = meshFilterInPrefab.sharedMesh;

        MeshRenderer meshRenderer = meshObject.AddComponent<MeshRenderer>();
        meshRenderer.material = GetPreviewMaterial();




        //var meshFilters = partPrefab.GetComponentsInChildren<MeshFilter>();
        //foreach (var meshFilter in meshFilters)
        //{
        //    if (meshFilter == null) break;

        //    GameObject meshObject = new GameObject("PreviewMesh");
        //    meshObject.transform.SetParent(transform);

        //    // ВЫЧИСЛЯЕМ ОТНОСИТЕЛЬНЫЙ МАСШТАБ ОБЪЕКТА С МЕШЕМ ОТНОСИТЕЛЬНО КОРНЯ ПРЕФАБА
        //    Vector3 relativeScale = CalculateRelativeScale(meshFilter.transform, partPrefab.transform);
        //    meshObject.transform.localScale = relativeScale;

        //    meshObject.transform.localPosition = Vector3.zero;
        //    meshObject.transform.localRotation = meshFilter.transform.rotation;

        //    // Копируем меш
        //    MeshFilter newMeshFilter = meshObject.AddComponent<MeshFilter>();
        //    newMeshFilter.mesh = meshFilter.sharedMesh;

        //    MeshRenderer meshRenderer = meshObject.AddComponent<MeshRenderer>();
        //    meshRenderer.material = GetPreviewMaterial();
        //}
    }

    // Вычисляем масштаб объекта относительно корня префаба
    private Vector3 CalculateRelativeScale(Transform target, Transform root)
    {
        Vector3 scale = target.localScale;
        Transform current = target.parent;

        // Перемножаем масштабы по иерархии до корня префаба
        while (current != null && current != root)
        {
            scale = Vector3.Scale(scale, current.localScale);
            current = current.parent;
        }

        return scale;
    }
      

    /// <summary>
    /// МЕТОД ДЛЯ ПОЛУЧЕНИЯ МАТЕРИАЛА ПРЕВЬЮ
    /// </summary>
    /// <returns></returns>
    private Material GetPreviewMaterial()
    {
        // 1. Если в инспекторе назначен материал - используем его
        if (previewMaterial != null)
        {
            return previewMaterial;
        }

        // 2. Если включено использование материала по умолчанию
        if (useDefaultMaterial)
        {
            // Пытаемся загрузить материал из Resources
            Material defaultMat = Resources.Load<Material>(defaultMaterialPath);
            if (defaultMat != null)
            {
                return defaultMat;
            }
            else
            {
                Debug.LogWarning($"Default material not found at path: {defaultMaterialPath}. Using fallback material.");
            }
        }

        // 3. Создаем fallback материал если ничего не найдено
        return CreateFallbackMaterial();
    }

    // Fallback материал если ничего не задано
    private Material CreateFallbackMaterial()
    {
        // Основные URP шейдеры
        string[] urpShaderNames = {
        "Universal Render Pipeline/Lit",
        "Universal Render Pipeline/Unlit",
        "Shader Graphs/URPLit",
        "URP/Lit"
        };

        Shader urpShader = null;
        foreach (string shaderName in urpShaderNames)
        {
            urpShader = Shader.Find(shaderName);
            if (urpShader != null) break;
        }

        // Если URP шейдеры не найдены, используем стандартный
        if (urpShader == null)
        {
            urpShader = Shader.Find("Standard");
        }

        Material material = new Material(urpShader);
        material.name = "URP_PreviewMaterial";
        material.color = new Color(0.3f, 0.7f, 1f, 0.8f); // Голубой с меньшей прозрачностью

        // Для URP просто устанавливаем цвет, остальные настройки по умолчанию
        return material;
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
            StartCoroutine(CloneAndTransferGrab(args.interactorObject, args.manager));
        }
    }

    

    private IEnumerator CloneAndTransferGrab(IXRSelectInteractor interactor, XRInteractionManager manager)
    {
        if (isProcessing) yield break;

        isProcessing = true;
        clickOutSound.Play();

        // Сохраняем оригинальные трансформы
        originalPosition = transform.position;
        originalRotation = transform.rotation;
        originalScale = transform.localScale;

        // 1. Сразу отпускаем оригинал
        manager.SelectExit(interactor, grabInteractable);

        // 2. Ждем один кадр
        yield return null;
        // 3. Создаем клон в ТОЧНОЙ позиции оригинала
        GameObject clone = _container.InstantiatePrefab(
            partPrefab,
            transform.position, // Текущая позиция (уже перемещенного оригинала)
            transform.rotation,
            _cloneParent // родитель по умолчанию
        );

        
        Debug.Log($"clone.parent {clone.transform.parent.name}");

        // 4. Настраиваем клон
        SetupClone(clone);

        // 5. Передаем захват на клон
        yield return StartCoroutine(TransferGrabToClone(interactor, manager, clone));

        // 6. Возвращаем оригинал на место
        //ResetOriginalToPlace();
        transform.SetParent(originalParent);

        isProcessing = false;
    }

    private void SetupClone(GameObject clone)
    {
        // Настраиваем трансформы как у оригинала в момент захвата
        clone.transform.localScale = transform.localScale; // TODO МАСштаб надо сделать универсальным, сейчас зависит от чегото.
        clone.name = $"{gameObject.name}_Clone";

        // Настраиваем grab interactable клона
        var cloneGrab = clone.GetComponent<XRGrabInteractable>();
        if (cloneGrab != null)
        {
            cloneGrab.enabled = true;
            // Копируем настройки grab
            CopyGrabSettings(grabInteractable, cloneGrab);
        }      
        
        var cloneDronePart = clone.GetComponent<DronePart>();
        if (cloneDronePart != null)
        {
            cloneDronePart.PartPrefab = partPrefab;
        }
    }

    private void CopyGrabSettings(XRGrabInteractable source, XRGrabInteractable target)
    {
        target.trackPosition = source.trackPosition;
        target.trackRotation = source.trackRotation;
        target.throwOnDetach = source.throwOnDetach;
        target.attachEaseInTime = source.attachEaseInTime;
        target.movementType = source.movementType;
        target.retainTransformParent = source.retainTransformParent;
        //target.retainTransformParent = true;
    }

    private IEnumerator TransferGrabToClone(IXRSelectInteractor interactor, XRInteractionManager manager, GameObject clone)
    {
        var cloneGrab = clone.GetComponent<XRGrabInteractable>();

        if (cloneGrab != null && interactor != null)
        {
            // Ждем немного для инициализации
            yield return new WaitForEndOfFrame();
            Debug.Log($"clone.parent {clone.transform.parent.name}");
            // Захватываем клон
            manager.SelectEnter(interactor, cloneGrab);
            clone.transform.localScale = transform.localScale;
            // Выделяем часть для отображения Параметров в UI
            var dronePart = clone.GetComponent<DronePart>();
            if (dronePart != null) { _selector.SelectPart(dronePart); }
            //Debug.Log($"Grab transferred to clone: {clone.name}");
        }
        else
        {
            Debug.LogError("Failed to transfer grab - clone or interactor is null");
        }
    }

    private void ResetOriginalToPlace()
    {         
        StartCoroutine(SmoothReturnToOriginalPosition());
    }


    /// <summary>
    /// Плавно возвращает оригинал на место
    /// </summary>
    /// <returns></returns>
    private IEnumerator SmoothReturnToOriginalPosition()
    {
        float duration = 0.3f;
        float elapsed = 0f;

        Vector3 startPosition = transform.position;
        Quaternion startRotation = transform.rotation;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            transform.position = Vector3.Lerp(startPosition, originalPosition, t);
            //transform.rotation = Quaternion.Slerp(startRotation, originalRotation, t);

            yield return null;
        }

        // Точная установка в конечную позицию
        transform.position = originalPosition;
        //transform.rotation = originalRotation;
        //transform.localScale = originalScale;

        // Возвращаем родителя
        transform.SetParent(originalParent);

        //Debug.Log("Original returned to place");
    }

    // Метод для принудительного сброса позиции оригинала
    [ContextMenu("Reset To Original Position")]
    public void ResetToOriginalPosition()
    {
        StopAllCoroutines();
        transform.position = originalPosition;
        transform.rotation = originalRotation;
        transform.localScale = originalScale;
        transform.SetParent(originalParent);
        isProcessing = false;
    }

    // Визуализация в редакторе
    private void OnDrawGizmosSelected()
    {
        if (Application.isPlaying)
        {
            // Показываем оригинальную позицию
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(originalPosition, Vector3.one * 0.03f);

            // Линия от текущей позиции к оригинальной
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, originalPosition);
        }
        if (partPrefab != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(transform.TransformPoint(partPrefab.transform.localPosition), Vector3.one * 0.05f);
        }
    }

    private void OnValidate()
    {
        if (Application.isPlaying) return;

        // В редакторе обновляем оригинальные трансформы
        originalPosition = transform.position;
        originalRotation = transform.rotation;
        originalScale = transform.localScale;
    }
}