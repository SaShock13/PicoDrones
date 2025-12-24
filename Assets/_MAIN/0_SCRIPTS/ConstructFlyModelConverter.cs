using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit;
using Zenject;
using TMPro;

public class ConstructFlyModelConverter : MonoBehaviour
{

    public TMP_Text rotationText;  // todo Временная тема. Убрать потом
    public TMP_Text rotationText2;




    GameObject _flyModel;
    List<Transform> _rotorTransforms;
    [SerializeField] DroneFlyController _droneControllerPrefab;
    [SerializeField] GameObject _droneCameraPrefab;

    private string flyLayerName = "FlyDrone";
    private int flyLayerIndex;
    private bool _isFlyMode = false;
    private XRGrabInteractable _ramaInteractable;
    private ChangeToFlyMode _changeToFlyMode;

    [Inject]
    public void Construct(ChangeToFlyMode changeToFlyMode)
    {
        _changeToFlyMode = changeToFlyMode;
    }



    private void Awake()
    {
        _ramaInteractable = GetComponent<XRGrabInteractable>();
        flyLayerIndex = LayerMask.NameToLayer(flyLayerName);
    }

    private void OnEnable()
    {
        _ramaInteractable.selectEntered.AddListener(OnSelectEntered);
    }

    private void OnDisable()
    {
        _ramaInteractable.selectEntered.RemoveListener(OnSelectEntered);
    }
    private void OnSelectEntered(SelectEnterEventArgs arg0)
    {

        Debug.Log($"_changeToFlyMode.SetModelConverter(this) {this}");
        _changeToFlyMode.SetModelConverter(this);
    }


    [ContextMenu("Consolidate Object")]
    public void Consolidate()
    {
        // Создаем новый родительский объект
        _flyModel = new GameObject($"{gameObject.name}_FlyDrone");
        _flyModel.transform.position = transform.position;
        _flyModel.transform.rotation = transform.rotation;
        _flyModel.transform.localScale = transform.localScale;
        _flyModel.layer = flyLayerIndex;
        _rotorTransforms = new();
        // Переносим Rigidbody если есть
        Rigidbody originalRigidbody = GetComponent<Rigidbody>();
        if (originalRigidbody != null)
        {
            Rigidbody newRigidbody = _flyModel.AddComponent<Rigidbody>();
            CopyRigidbodyProperties(originalRigidbody, newRigidbody);
        }

        // Собираем все дочерние объекты включая корневой
        List<Transform> allTransforms = new List<Transform>();
        GetAllTransforms(transform, allTransforms);

        // Словари для хранения соответствий трансформов и их новых копий
        Dictionary<Transform, Transform> transformMap = new Dictionary<Transform, Transform>();

        // Сначала создаем все трансформы
        foreach (Transform originalTransform in allTransforms)
        {
            GameObject newObject = new GameObject(originalTransform.name + "_Consolidated");


            // Устанавливаем позицию относительно мировых координат
            newObject.transform.position = originalTransform.position;
            newObject.transform.rotation = originalTransform.rotation;
            newObject.transform.localScale = originalTransform.lossyScale; // Используем lossyScale для мирового масштаба
            newObject.SetActive(originalTransform.gameObject.activeSelf);
            newObject.layer = flyLayerIndex;
            // если есть тэг "OnlyConstruct" , то деактивируем обьект
            if (originalTransform.CompareTag("OnlyConstruct")) newObject.SetActive(false);

            // Добавляем трансформы роторов в список, для последующей анимации пропеллеров.
            if (originalTransform.CompareTag("RotorTransform"))
            {
                _rotorTransforms.Add(newObject.transform);

                Debug.Log($" CompareTag RotorTransform {originalTransform.name} is true");
            }

            // Определяем родителя для нового объекта
            if (originalTransform == transform)
            {
                // Корневой объект становится дочерним новому родителю
                newObject.transform.SetParent(_flyModel.transform, true);
            }
            else if (transformMap.ContainsKey(originalTransform.parent))
            {
                // Устанавливаем правильного родителя из созданных
                newObject.transform.SetParent(transformMap[originalTransform.parent], true);
            }

            transformMap[originalTransform] = newObject.transform;

            if (originalTransform.CompareTag("DroneCamera"))
            {
                var cameraObj = Instantiate(_droneCameraPrefab, newObject.transform);
                cameraObj.transform.localPosition = Vector3.zero;
                cameraObj.transform.localRotation = Quaternion.identity;
            }
        }


        Debug.Log($"_rotorTransforms  count {_rotorTransforms.Count}");
        // Затем копируем компоненты
        foreach (Transform originalTransform in allTransforms)
        {
            Transform newTransform = transformMap[originalTransform];
            CopyComponents(originalTransform.gameObject, newTransform.gameObject);
        }

        var droneController = Instantiate<DroneFlyController>(_droneControllerPrefab, _flyModel.transform);

        //var droneController = newParent.AddComponent<DroneFlyController>();
        droneController.SetRotorTransforms(_rotorTransforms);
        droneController.SetBodytransform(_flyModel.transform);


        //droneController.ApplyCoeffToRotationTorque(droneController.transform.lossyScale.x);
        Debug.Log($"droneController.transform.lossyScale.x {droneController.transform.lossyScale.x}");



        droneController.rotationText = rotationText;
        droneController.rotationText2 = rotationText2;
        droneController.enabled = true;

        MakeLights();

        //Debug.Log($"Consolidated object created: {_flyModel.name}");

        // Опционально: деактивируем оригинальный объект
        DeactivateConstructDrone();
    }

    private void MakeLights()
    {
        // Преобразование и инициализация фонарей
    }


    // todo Доработать , чтобы обьект дрона отключался временно. пока конфлиут присвоения родителя при выходе из сокета.
    private void DeactivateConstructDrone()
    {
        gameObject.SetActive(false);       
    }

    private void DeactivateInteractables()
    {
        var interactables = gameObject.GetComponentsInChildren<XRBaseInteractable>();
        foreach (var interactable in interactables)
        {
            interactable.enabled = false;
            
            //if(interactable.gameObject.activeSelf) interactable.gameObject.SetActive(false);
            if(interactable.gameObject.activeSelf) Destroy(interactable.gameObject);
        }
    }

    IEnumerator DeactivateCoroutine() // todo сделатоь деактивацию вместо удалениея
    {
        yield return new WaitForEndOfFrame();
        gameObject.SetActive(false);
    }


    private void GetAllTransforms(Transform current, List<Transform> transforms)
    {
        transforms.Add(current);
        foreach (Transform child in current)
        {
            GetAllTransforms(child, transforms);
        }
    }

    private void CopyComponents(GameObject source, GameObject target)
    {
        // Копируем MeshFilter и MeshRenderer
        MeshFilter sourceMeshFilter = source.GetComponent<MeshFilter>();
        MeshRenderer sourceMeshRenderer = source.GetComponent<MeshRenderer>();

        if (sourceMeshFilter != null && sourceMeshRenderer != null)
        {
            MeshFilter newMeshFilter = target.AddComponent<MeshFilter>();
            MeshRenderer newMeshRenderer = target.AddComponent<MeshRenderer>();

            newMeshFilter.mesh = sourceMeshFilter.mesh;

            CopyMeshRendererProperties(sourceMeshRenderer, newMeshRenderer);
            CopyMaterialPropertyBlocks(sourceMeshRenderer, newMeshRenderer);
        }


        // Копируем коллайдеры
        CopyColliders(source, target);

        //var meshCollider = target.GetComponent<MeshCollider>();
        //if(meshCollider!= null)
        //{

        //    Debug.Log($"meshCollider!= null {meshCollider != null}");
        //    meshCollider.convex = true;
        //}

        // Копируем другие нужные компоненты
        //CopyComponent<MeshCollider>(source, target);
    }

    private void CopyColliders(GameObject source, GameObject target)
    {
        // BoxCollider
        BoxCollider sourceBox = source.GetComponent<BoxCollider>();
        if (sourceBox != null)
        {
            BoxCollider newBox = target.AddComponent<BoxCollider>();
            newBox.center = sourceBox.center;
            newBox.size = sourceBox.size;
            newBox.isTrigger = sourceBox.isTrigger;
            CopyColliderProperties(sourceBox, newBox);
        }

        // SphereCollider
        SphereCollider sourceSphere = source.GetComponent<SphereCollider>();
        if (sourceSphere != null)
        {
            SphereCollider newSphere = target.AddComponent<SphereCollider>();
            newSphere.center = sourceSphere.center;
            newSphere.radius = sourceSphere.radius;
            newSphere.isTrigger = sourceSphere.isTrigger;
            CopyColliderProperties(sourceSphere, newSphere);
        }

        // CapsuleCollider
        CapsuleCollider sourceCapsule = source.GetComponent<CapsuleCollider>();
        if (sourceCapsule != null)
        {
            CapsuleCollider newCapsule = target.AddComponent<CapsuleCollider>();
            newCapsule.center = sourceCapsule.center;
            newCapsule.radius = sourceCapsule.radius;
            newCapsule.height = sourceCapsule.height;
            newCapsule.direction = sourceCapsule.direction;
            newCapsule.isTrigger = sourceCapsule.isTrigger;
            CopyColliderProperties(sourceCapsule, newCapsule);
        }

        // MeshCollider
        MeshCollider sourceMeshCollider = source.GetComponent<MeshCollider>();
        if (sourceMeshCollider != null)
        {
            MeshCollider newMeshCollider = target.AddComponent<MeshCollider>();
            newMeshCollider.sharedMesh = sourceMeshCollider.sharedMesh;
            newMeshCollider.convex = true;
            newMeshCollider.isTrigger = sourceMeshCollider.isTrigger;
            CopyColliderProperties(sourceMeshCollider, newMeshCollider);
        }
    }

    private void CopyColliderProperties(Collider source, Collider target)
    {
        target.material = source.material;
        target.sharedMaterial = source.sharedMaterial;
    }

    private void CopyMeshRendererProperties(MeshRenderer source, MeshRenderer target)
    {
        target.materials = source.materials;
        target.sharedMaterials = source.sharedMaterials;
        target.lightProbeUsage = source.lightProbeUsage;
        target.reflectionProbeUsage = source.reflectionProbeUsage;
        target.shadowCastingMode = source.shadowCastingMode;
        target.receiveShadows = source.receiveShadows;
    }

    private void CopyMaterialPropertyBlocks(MeshRenderer sourceRenderer, MeshRenderer targetRenderer)
    {
        MaterialPropertyBlock sourcePropertyBlock = new MaterialPropertyBlock();
        sourceRenderer.GetPropertyBlock(sourcePropertyBlock);

        // Проверяем есть ли свойства в property block
        if (sourcePropertyBlock.isEmpty) return;

        // Копируем все свойства
        targetRenderer.SetPropertyBlock(sourcePropertyBlock);

        //Debug.Log($"Copied material property block from {sourceRenderer.gameObject.name} to {targetRenderer.gameObject.name}");
    }

    private void CopyRigidbodyProperties(Rigidbody source, Rigidbody target)
    {
        target.mass = source.mass;
        target.linearDamping = source.linearDamping;
        target.angularDamping = source.angularDamping;
        target.useGravity = true; // включаем гравитацию для полета
        target.isKinematic = false; // для полета должен быть НЕ кинематик
        target.interpolation = source.interpolation;
        target.collisionDetectionMode = source.collisionDetectionMode;
        target.constraints = source.constraints;
    }

    private void CopyComponent<T>(GameObject source, GameObject target) where T : Component
    {
        T sourceComponent = source.GetComponent<T>();
        if (sourceComponent != null)
        {
            // Для специфических компонентов можно добавить специальную логику
            target.AddComponent<T>();
        }
    }

    public void ToggleMode()
    {
        _isFlyMode = !_isFlyMode;
        if (_isFlyMode)
        {
            SetFlyMode();
        }
        else
        {
            SetConstructorMode();
        }
    }

    /// <summary>
    /// Метод для создания консолидированного объекта в рантайме
    /// </summary>
    /// <returns></returns>
    private GameObject SetFlyMode()
    {
        Consolidate();
        return _flyModel;
    }

    /// <summary>
    /// Обратно к конструктору
    /// </summary>
    private void SetConstructorMode()
    {
        gameObject.SetActive(true);
        Destroy(_flyModel);
    }


    //private void Update()
    //{

    //    if (Input.GetKeyDown(KeyCode.N))
    //    {
    //        _isFlyMode = !_isFlyMode;
    //        if (_isFlyMode)
    //        {
    //            SetFlyMode();
    //        }
    //        else
    //        {
    //            SetConstructorMode();
    //        }
    //    }

    //}
}