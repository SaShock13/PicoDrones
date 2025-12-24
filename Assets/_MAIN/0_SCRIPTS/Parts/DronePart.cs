using System;
using System.Collections;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.XR.Interaction.Toolkit;
using Zenject;
using static UnityEngine.Rendering.DebugUI;


public class DronePart : MonoBehaviour, IPropertiesChangable
{

    enum SelectionVisualisationType
    {
        Outlined,
        Highlited
    }
    private LayerMask originalLayer;
    //public PartData data;

    [SerializeField] private SelectionVisualisationType _selectionVisualisationType = SelectionVisualisationType.Outlined;

    public PartType Type  = PartType.Simple;

    //[SerializeField] private bool ownMaterial = false;  // если true , то материал оставляем родной.
    
    [SerializeField] private bool hasConstantMaterial = false;

    public bool HasConstantMaterial
    {
        get { return hasConstantMaterial; }
        set { hasConstantMaterial = value; }
    }



    [SerializeField] private Material transparentMaterial;
    private Material opaqueMaterial;
    [SerializeField] private string partName;
    [SerializeField] private Material[] availableMaterials;
    private Material defaultMaterial;
    [SerializeField] private Vector3[] sizePresets;
    public string defaultMaterialPath = "Materials/PreviewMaterial"; // Путь в папке Resources
    private string defaultTransparentMaterialPath = "Materials/PartTranparentMaterial";

    private PartChildable partChildable;
    private Color _currentColor;
    private Material _constantMaterial;
    private UndoHandler _undoHandler;
    InteractionLayerMask originalInteractionLayers ;
    public float Smoothness => materialPropertyBlock.GetFloat("_Smoothness");



    [SerializeField] private Renderer mainRenderer;
    private MaterialPropertyBlock materialPropertyBlock;

    public string PartName => partName;
    public Material[] AvailableMaterials => availableMaterials;
    public Vector3[] SizePresets => sizePresets;
    public Vector3 LocalScale => transform.localScale;

    private Material currentMaterial;
    public Material CurrentMaterial
    {
        get { return mainRenderer.sharedMaterial; }
        set { mainRenderer.sharedMaterial = value; }
    }

    


    public Color GetColor
    {
        get
        {
            mainRenderer.GetPropertyBlock(materialPropertyBlock);
            if (materialPropertyBlock.HasColor("_BaseColor"))
                return materialPropertyBlock.GetColor("_BaseColor");
            else
            {
                return mainRenderer.sharedMaterial.GetColor("_BaseColor");
            }
        }
    }

    public bool IsFree 
    {
        get { return isFreePositioning; }
    }

    private DiContainer _container;
    private MaterialList _materialList;
    [SerializeField] private Material mainMaterial;
    private float highlightFactor = 1.2f;
    public bool isFreePositioningAllowed = true;
    public bool isFreePositioning = false;
    [SerializeField] private float transparentAlpha = 0.5f;
    private bool isTransparent = false;


    

    [Inject]
    public void Construct(DiContainer container, MaterialList materialList, UndoHandler undoHandler)
    {
        _container = container;
        _materialList = materialList;
        _undoHandler = undoHandler;
    }

    [SerializeField] private GameObject partPrefab;

    public GameObject PartPrefab
    {
        get { return partPrefab; }
        set { partPrefab = value; }
    }

    

    [Header("Duplicate Settings")]
    private float verticalOffset = 0.15f; // Смещение вверх
    public Vector3 additionalRotation = Vector3.zero; // Дополнительный поворот
    private bool highlighted = false;
    private float dublicateFlyOutDuration = 0.2f;

    // Основной метод дублирования
    private GameObject DuplicateObject(GameObject originalObject)
    {
        if (originalObject == null)
        {
            Debug.LogError("Original object is null!");
            return null;
        }




        // Устанавливаем позицию с смещением вверх
        var dublicatePosition = transform.position + Vector3.up * verticalOffset;
        var dublicateRotation = transform.rotation* Quaternion.Euler(additionalRotation);
        var dublicateScale = transform.lossyScale;

        // Создаем дубликат
        GameObject duplicate = _container.InstantiatePrefab(originalObject,transform.position,dublicateRotation,null);

        StartCoroutine(SmoothMove(duplicate.transform, dublicatePosition , dublicateScale, dublicateFlyOutDuration));


        //// Устанавливаем позицию с смещением вверх
        //duplicate.transform.position = originalObject.transform.position + Vector3.up * verticalOffset;

        //// Сохраняем оригинальный поворот и добавляем дополнительный
        //duplicate.transform.rotation = originalObject.transform.rotation * Quaternion.Euler(additionalRotation);

        // Копируем масштаб
        duplicate.transform.localScale = transform.localScale;

        var dublicateDronePart = duplicate.GetComponent<DronePart>();
        if (HasConstantMaterial)
        {
            dublicateDronePart.SetMaterial(_constantMaterial);
            dublicateDronePart.HasConstantMaterial = HasConstantMaterial;


        }

        if (dublicateDronePart != null) dublicateDronePart.SetColor(_currentColor);
        dublicateDronePart.partPrefab = partPrefab;
        //// Устанавливаем того же родителя
        //duplicate.transform.SetParent(originalObject.transform.parent);

        //// Устанавливаем порядок в иерархии (после оригинала)
        //duplicate.transform.SetSiblingIndex(originalObject.transform.GetSiblingIndex() + 1);

        Debug.Log($"Object duplicated: {duplicate.name}");
        return duplicate;
    }


    public static IEnumerator SmoothMove(Transform targetTransform, Vector3 targetPosition, Vector3 targetScale, float duration = 0.5f)
    {
        Vector3 startPosition = targetTransform.position;
        Vector3 startScale = Vector3.zero;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / duration;

            // Плавное перемещение с Lerp
            targetTransform.position = Vector3.Lerp(startPosition, targetPosition, progress);
            // Плавный скейл с нуля
            targetTransform.localScale = Vector3.Lerp(startScale, targetScale, progress);
            yield return null;
        }

        // Финальная коррекция позиции
        targetTransform.position = targetPosition;
        targetTransform.localScale = targetScale;
    }

    // Метод для дублирования с кастомным смещением
    public GameObject DuplicateObject(GameObject originalObject, float customOffset)
    {
        float originalOffset = verticalOffset;
        verticalOffset = customOffset;
        GameObject duplicate = DuplicateObject(originalObject);
        verticalOffset = originalOffset;
        return duplicate;
    }

    // Метод для дублирования текущего объекта
    public void DuplicateThisObject()
    {
        DuplicateObject(partPrefab);
    }

    // Метод для множественного дублирования
    public GameObject[] DuplicateMultiple(GameObject originalObject, int count)
    {
        if (originalObject == null || count <= 0)
            return null;

        GameObject[] duplicates = new GameObject[count];

        for (int i = 0; i < count; i++)
        {
            float offset = verticalOffset * (i + 1);
            duplicates[i] = DuplicateObject(originalObject, offset);
        }

        return duplicates;
    }











    public void DeletePart()
    {
        Destroy(this.gameObject);

    }




    private void Awake()
    {
        partChildable = GetComponent<PartChildable>();
        if(partChildable != null) originalInteractionLayers = partChildable.interactionLayers;
        if (mainRenderer == null)
        {
            mainRenderer = GetComponentInChildren<Renderer>();

            //Debug.Log($"renderer founded in children {renderer != null}");
        }

        verticalOffset = mainRenderer.bounds.size.y + 0.05f; // смещение позиции дубликата на высоту обьекта + небольшой отступ
        originalLayer = gameObject.layer;
        materialPropertyBlock = new MaterialPropertyBlock();
        //if (_materialList != null)
        //{
        //    var randomIndex = Random.Range(0, _materialList.list.Length);
        //    SetMaterial(_materialList.list[randomIndex]); 
        //}
        _currentColor = mainRenderer.material.GetColor("_BaseColor");
        _constantMaterial = mainRenderer.material;
        defaultMaterial = mainMaterial;
        if (defaultMaterial == null) defaultMaterial = Resources.Load<Material>(defaultMaterialPath); 
        if(defaultMaterial == null ) defaultMaterial = _materialList.list[0];

        SetMaterial(defaultMaterial);

        if(transparentMaterial == null)
        {
            transparentMaterial = Resources.Load<Material>(defaultTransparentMaterialPath);
        }
        //renderer.GetPropertyBlock(materialPropertyBlock);

        //if (renderer.sharedMaterial.HasProperty("_BaseColor"))
        //    _currentColor = renderer.sharedMaterial.GetColor("_BaseColor");
        //else
        //{

        //    Debug.Log($"renderer {this} {renderer != null}");
        //    _currentColor = Color.white;
        //}
    }

    public void SetMaterial(Material mat)
    {     
        if(hasConstantMaterial) return;
        //renderer.sharedMaterial = mat;
        CurrentMaterial = mat;
        var newColor = mat.GetColor("_BaseColor");
        SetColor(newColor);
        _currentColor = newColor;
    }

    public void MakeTransparent()
    {
        // todo проверить с изменением цвета
        isTransparent = true;
        opaqueMaterial = mainRenderer.material;
        float smoothness = mainRenderer.material.GetFloat("_Smoothness");
        mainRenderer.material = transparentMaterial;
        mainRenderer.GetPropertyBlock(materialPropertyBlock);
        var col = materialPropertyBlock.GetColor("_BaseColor");
        col.a = transparentAlpha;
        materialPropertyBlock.SetColor("_BaseColor", col);
        materialPropertyBlock.SetFloat("_Smoothness", smoothness);

        mainRenderer.SetPropertyBlock(materialPropertyBlock);
    }
    public void MakeOpaque()
    {

        isTransparent = false;
        mainRenderer.material = opaqueMaterial;
        mainRenderer.GetPropertyBlock(materialPropertyBlock);
        var col = materialPropertyBlock.GetColor("_BaseColor");
        col.a = 1;
        materialPropertyBlock.SetColor("_BaseColor", col);
        mainRenderer.SetPropertyBlock(materialPropertyBlock);
    }



    public void SetColor(Color col)
    {
        if (hasConstantMaterial) return;
        _undoHandler.ExecuteCommand(new ChangeColorCommand(mainRenderer, col));
        _currentColor = col;
        mainRenderer.GetPropertyBlock(materialPropertyBlock);
        materialPropertyBlock.SetColor("_BaseColor", col);
        mainRenderer.SetPropertyBlock(materialPropertyBlock);
    }

    

    public void SetSmoothness(float value)
    {

        mainRenderer.GetPropertyBlock(materialPropertyBlock);
        materialPropertyBlock.SetFloat("_Smoothness", value);
        mainRenderer.SetPropertyBlock(materialPropertyBlock);
    }

    public void SetSize(float value)
    {
        var newScale = new Vector3(value, value, value);
        //Debug.Log($"newScale {newScale}");
        transform.localScale = newScale ;
        //Debug.Log($"[Check] Applied scale = {transform.localScale}");
    }

    public void VisualSelect(bool on) // todo пережелать на контурное выделение ?
    {

        //Debug.Log($"VisualSelect {on}");
        if (!isTransparent)
        {
            
            if (on)
            {
                if (!highlighted)
                {
                   //if (_selectionVisualisationType == SelectionVisualisationType.Outlined) 
                   // Outlining(true);
                   // else 
                        HighLight(true);
                    highlighted = true;
                }
            }
            else
            {
                if (highlighted)
                {
                    //if (_selectionVisualisationType == SelectionVisualisationType.Outlined) 
                    // Outlining(false);
                    //else 
                        HighLight(false);
                    highlighted = false;
                }
            }


            // Устанавливаем BaseColor

            //// Получаем текущий PropertyBlock (на случай, если он был изменён где-то ещё)
            //if (_selectionVisualisationType == SelectionVisualisationType.Highlited)
            //{
            //    if (on )
            //    {
            //        if (!highlighted)
            //        {
                        
            //        }
            //    }
                
            //}
            //else
            //{
            //    if(on )
            //    {
            //            if (!highlighted)
            //            {
            //                renderer.gameObject.layer = LayerMask.NameToLayer("Outlined");
            //                highlighted = true;
            //            }
            //    }
            //    else
            //    {
            //        if (highlighted)
            //        {
            //            renderer.gameObject.layer = originalLayer;
            //            highlighted = false; 
            //        }
            //    }
            //}
        }
    }

    public void Select(bool on)
    {
        ///todo Реализовать выделение детали , свойства которой отображаются в меню сейчас.
        ///Free Outline ассет ТОРМОЗИТ , сделан через RenderFeature , пришлось удалить.
        
    }

    private void HighLight(bool on)
    {
        mainRenderer.GetPropertyBlock(materialPropertyBlock);
        Color highlightedColor;

        highlightedColor = on? _currentColor * highlightFactor: _currentColor;
        materialPropertyBlock.SetColor("_BaseColor", highlightedColor);
        // Применяем
        mainRenderer.SetPropertyBlock(materialPropertyBlock);
    }

    public void SetFreePositioning(bool isFree)
    {
        if (!isFreePositioningAllowed) return;

        if(partChildable!= null)
        {
            isFreePositioning = isFree;
            //Debug.Log($"partChildable {partChildable.name}  is free positioning {isFree}");

            var unsocketableMask = InteractionLayerMask.GetMask("Unsocketable");
            partChildable.isParentable = isFree;
            partChildable.retainTransformParent = isFree;  // обязательно . Только при свободном позиционировании восстанавливать родителя!!.
            partChildable.interactionLayers = isFree ? unsocketableMask : originalInteractionLayers; // todo при попадании в слот масштаб меняется 
        }
    }

    GameObject IPropertiesChangable.PartPrefab()
    {
        throw new System.NotImplementedException();
    }
}
