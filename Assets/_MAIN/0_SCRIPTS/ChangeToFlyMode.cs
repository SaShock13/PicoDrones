using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using Zenject;

public class ChangeToFlyMode : MonoBehaviour
{

    // todo Временная хрень. Убрать

    public TMP_Text text1;
    public TMP_Text text2;








    InputAction upAction;
    InputAction downAction;
    InputAction oldAction;
    InputAction moveAction;
    InputAction costructModeAction;
    InputAction flyModeAction;
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] GameObject turnObject;
    bool isFlyMode = false;
    [SerializeField] GameObject manModel;
    [SerializeField] GameObject flyControllerModel;
    [SerializeField] GameObject controllerRObject;
    [SerializeField] GameObject controllerLObject;
    [SerializeField] GameObject controllerLVisual;
    [SerializeField] GameObject controllerRVisual;
    [SerializeField] GameObject controllerRayL;
    [SerializeField] GameObject controllerRayR;
    [SerializeField] GameObject flyEvironmentObject;
    [SerializeField] GameObject constructorEvironmentObject;
    [SerializeField] DroneFlyController controller;
    [SerializeField] float flyModeRenderScale = 0.7f;
    [SerializeField] float constructModeRenderScale = 1f;
    private GameObject midObject;
    private List<DronePart> constructParts;
    
    [SerializeField] ConstructFlyModelConverter _modelConverter;
    public ConstructFlyModelConverter _activeModelConverter;

    public ReadyToFlyChecker readyChecker;


    private ReadOnlyArray<InputActionMap> allMaps;

    public ReadOnlyArray<InputActionMap> AllMaps
    {
        get { return inputActions.actionMaps; }
        set { allMaps = value; }
    }
    InputActionMap flyMap ;
    InputActionMap headMap ;
    InputActionMap leftCtrMap ;
    InputActionMap rightCtrlMap ;

    private DynamicGraphicOptimizer _renderScaler;
    [SerializeField] private bool isMovableFlyController = false; // будет ли контроллер управления дроно двигаться во время полета

    [Inject]
    public void Construct(DynamicGraphicOptimizer renderScaler)
    {
        _renderScaler = renderScaler;
    }


    private void Awake()
    {
        
        _activeModelConverter = _modelConverter;// todo Сделать выбор активной рамы, которая будет управляться.
        _modelConverter = GameObject.FindFirstObjectByType<ConstructFlyModelConverter>();
        //var allMaps = inputActions.actionMaps;
        flyMap =  inputActions.FindActionMap("Fly");
        headMap =  inputActions.FindActionMap("XRI Head");
        leftCtrMap =  inputActions.FindActionMap("XRI Left");
        rightCtrlMap =  inputActions.FindActionMap("XRI Right");
        costructModeAction = inputActions.FindAction("ConstructMode");
        flyModeAction = inputActions.FindAction("FlyMode");
        upAction = InputSystem.actions.FindAction("Up");
        downAction = InputSystem.actions.FindAction("Down");
        oldAction = InputSystem.actions.FindAction("Select");
        moveAction = InputSystem.actions.FindAction("Move");
        flyEvironmentObject.SetActive(false);
        //constructorEvironmentObject.SetActive(true);
        constructParts = new();
        // Создаем новый GameObject
        midObject = new GameObject("MidTransform");
        //Debug.Log($"newAction {upAction!= null}");
    }

    private void OnEnable()
    {
        //upAction.performed += UpActionMethod;
        //downAction.performed += DownActionMethod;
        //oldAction.performed += OldActionMethod;
        costructModeAction.performed += ChangeToConstructMode;
        flyModeAction.performed += ChangeToFlyingMode;
        manModel.SetActive(false);
        flyControllerModel.SetActive(false);

    }

    private void OnDisable()
    {
        //upAction.performed -= UpActionMethod;
        //downAction.performed -= DownActionMethod;
        //oldAction.performed -= OldActionMethod;
        costructModeAction.performed -= ChangeToConstructMode;
        flyModeAction.performed -= ChangeToFlyingMode;
    }

    public void SetModelConverter(ConstructFlyModelConverter converter)
    {
        _modelConverter = converter;
        _activeModelConverter = converter;
    }
    private void ChangeToConstructMode(InputAction.CallbackContext context)
    {
        SetConstructMode();

    }

    private void SetConstructMode()
    {
        if (_modelConverter == null) return;
        _renderScaler.ResetRenderScale() ;
        _modelConverter.ToggleMode();
        manModel.SetActive(false);
        flyControllerModel.SetActive(false);
        controllerLVisual.SetActive(true);
        controllerRVisual.SetActive(true);
        controllerRayL.SetActive(true);
        controllerRayR.SetActive(true);
        controllerLObject.SetActive(true);
        controllerRObject.SetActive(true);

        constructorEvironmentObject.SetActive(true);
        flyEvironmentObject.SetActive(false);
        foreach (var part in constructParts)
        {
            part.gameObject.SetActive(true);
        }
        ChangeMap();
    }

    private void ChangeToFlyingMode(InputAction.CallbackContext context)
    {
        if (_activeModelConverter == null) return;
        List<string> unequipedList = new List<string>();
        if (readyChecker.CheckModel(_activeModelConverter.gameObject, out unequipedList))
        {
            SetFlyMode();
        }
        else
        {
            //ПОКАЗАТЬ ПРЕДУПРЕЖДЕНИ О НЕСООТВЕТСТВИИ МОДЕЛИ.

            Debug.Log($"Ошибка сборки:  {this}");
            foreach (var item in unequipedList)
            {

                Debug.Log($"Не установлен  {item}");
            }
        }
    }

    private void SetFlyMode()
    {
        if (_modelConverter == null) return;
        _renderScaler.SetRenderScale(flyModeRenderScale);
        _modelConverter.rotationText = text1;
        _modelConverter.rotationText2 = text2;
        _modelConverter.ToggleMode();
        manModel.SetActive(true);
        flyControllerModel.SetActive(true);
        UpdateFlyControllerPosition();
        if (!isMovableFlyController)
        {
            controllerRObject.SetActive(false);
            controllerLObject.SetActive(false);
        }
        else
        {
            controllerRayL.SetActive(false);
            controllerRayR.SetActive(false);
            controllerLVisual.SetActive(false);
            controllerRVisual.SetActive(false);
        }
        FindAllParts();
        foreach (var part in constructParts)
        {
            if (part.gameObject.activeInHierarchy) part.gameObject.SetActive(false);
        }
        constructorEvironmentObject.SetActive(false);
        flyEvironmentObject.SetActive(true);
        ChangeMap();
    }

    private void UpdateFlyControllerPosition()
    {
        var fliControllerPosition = GetMiddlePoint(controllerLVisual.transform, controllerRVisual.transform, true);
        flyControllerModel.transform.position = fliControllerPosition.position;
        flyControllerModel.transform.rotation = fliControllerPosition.rotation;
    }

    private void FindAllParts()
    {
        constructParts.Clear();
        constructParts.AddRange(FindObjectsByType<DronePart>(FindObjectsSortMode.None));

    }

    private Transform GetMiddlePoint(Transform first, Transform second, bool useAverageUp = true)
    {
        if (first == null || second == null)
        {
            Debug.LogError("Один из трансформов равен null!");
            return null;
        }

       
        Transform midTransform = midObject.transform;

        // Устанавливаем позицию посередине
        midTransform.position = GetMidPoint(first.position, second.position);

        // Устанавливаем поворот
        midTransform.rotation = GetMidRotation(first, second, useAverageUp);

        return midTransform;
    }

    /// <summary>
    /// Вычисляет точку посередине между двумя позициями
    /// </summary>
    public static Vector3 GetMidPoint(Vector3 firstPos, Vector3 secondPos)
    {
        return Vector3.Lerp(firstPos, secondPos, 0.5f);
    }

    /// <summary>
    /// Вычисляет поворот посередине между двумя трансформами
    /// </summary>
    public static Quaternion GetMidRotation(Transform first, Transform second, bool useAverageUp = true)
    {
        // Направление от первого ко второму трансформу
        Vector3 direction = (second.position - first.position).normalized;

        if (direction == Vector3.zero)
            return Quaternion.identity;

        // Определяем вектор "вверх"
        Vector3 upVector = useAverageUp ?
            (first.up + second.up).normalized :
            Vector3.up;

        // Создаем поворот, смотрящий вдоль направления между трансформами
        return Quaternion.LookRotation(direction, upVector);
    }


    private void DownActionMethod(InputAction.CallbackContext context)
    {
        //Debug.Log($"DownActionMethod Performed  {this}");
    }

    private void UpActionMethod(InputAction.CallbackContext context)
    {

        //Debug.Log($"UpActionMethod Performed  {this}");
    }

    private void OldActionMethod(InputAction.CallbackContext context)
    {
        //Debug.Log($"Old Select Action Performed  {this}");
    }

    void Update()
    {


		if (Input.GetKeyDown(KeyCode.R))
		{
            if (isFlyMode) SetConstructMode();
            else
            {
                if (_activeModelConverter!=null)
                {
                    List<string> unequipedList = new List<string>();
                    if (readyChecker.CheckModel(_activeModelConverter.gameObject, out unequipedList))
                    {
                        SetFlyMode();
                    }
                    else
                    {
                        //ПОКАЗАТЬ ПРЕДУПРЕЖДЕНИ О НЕСООТВЕТСТВИИ МОДЕЛИ.

                        Debug.Log($"Ошибка сборки:  {this}");
                        foreach (var item in unequipedList)
                        {

                            Debug.Log($"Не установлен  {item}");
                        }
                    } 
                }
                //SetFlyMode();
            }
		}
	}
    private void FixedUpdate()
    {
        if (isMovableFlyController)
        {
            UpdateFlyControllerPosition(); 
        }
    }
    private void ChangeMap()
    {
        isFlyMode = !isFlyMode;
        if (isFlyMode)
        {
            SetFlyMap();
        }
        else
        {
            SetConstructMap();
        }
    }

    private void SetConstructMap()
    {
        foreach(var map in inputActions.actionMaps)
        { 
            map.Enable();
        }
            turnObject.SetActive(true);

        if(flyMap == null)
        {
            //Debug.Log($"CANT find flyMap {this}");
        }
        else
        {
            flyMap.Disable();
            //Debug.Log("Switched to Construct Map  controls");
        }
    }

    private void SetFlyMap()
    {
        if (inputActions == null)
        {
            Debug.Log($"CANT find Input Asset {this}");
            return;
        }

        foreach (var map in inputActions.actionMaps)
        {
            map.Disable();
        }

        headMap.Enable();
        leftCtrMap.Enable();
        rightCtrlMap.Enable();
        turnObject.SetActive(false);
        if (flyMap != null)
        {            
            flyMap.Enable();
            ////Debug.Log("Switched to flyMap controls");
            //moveAction = flyMap.FindAction("Move");
            //controller.enabled = true;
            ////Debug.Log($"moveAction {moveAction != null}");
        }
    }
}
