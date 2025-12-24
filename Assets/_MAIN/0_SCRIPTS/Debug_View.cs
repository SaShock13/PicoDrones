
using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Zenject;

public class Debug_View : MonoBehaviour
{
    [SerializeField, Tooltip("Интервал обновления в секундах")]
    private float updateInterval = 0.5f;
    public bool showFPS = true;
    //public bool showTrisS = true;

    private float timeLeft;
    private float currentFps;
    private DynamicGraphicOptimizer _renderScaler;

    public bool additionalDebugFunctions = false;

    private int frameCount;
    private int totalFrames;

    [SerializeField] private Button aButton;
    [SerializeField] private Button bButton;
    [SerializeField] private Button SWButton;

    [SerializeField] private TMP_Text fpsText;
    [SerializeField] private TMP_Text RenderScaleText;
    [SerializeField] private TMP_Text UpscalingText;
    //[SerializeField] private TMP_Text TrisCountText;


    [SerializeField] private GameObject AVariant;
    [SerializeField] private GameObject BVariant;
    private bool isSimpleShowed = false;
    private bool isHardShowed = true;

    private bool _isSWOn = true;

    private InputAction debugAction;
    [SerializeField] private GameObject debugPanel;
    private bool isDebugShowed = true;


    [Inject]
    public void Construct( DynamicGraphicOptimizer renderScaler)
    {
        
        _renderScaler = renderScaler;
    }

    public void ToggleAVariant()
    {
        isSimpleShowed = !isSimpleShowed;
        AVariant.SetActive(isSimpleShowed);
    } 
    
    public void ToggleSW()
    {
        _isSWOn = !_isSWOn;
        if (_isSWOn)
        {
            SpacewarpFeature.SetSpacewarp(true);
        }
        else
        {
            SpacewarpFeature.SetSpacewarp(false);
        }
    }
    public void ToggleBVariant()
    {
        isHardShowed = !isHardShowed;
        BVariant.SetActive(isHardShowed);
    }

    private void OnEnable()
    {
        _renderScaler.RenderScaleChangedEvent += UpdateRenderScale;
        _renderScaler.UpscaleModeChangedEvent += UpdateUpscaleMode;
        BVariant.SetActive(isHardShowed);
        AVariant.SetActive(isSimpleShowed);
    }

    private void UpdateUpscaleMode(string obj)
    {
        UpscalingText.text = obj;
    }

    private void OnDisable()
    {
        _renderScaler.RenderScaleChangedEvent -= UpdateRenderScale;
        _renderScaler.UpscaleModeChangedEvent -= UpdateUpscaleMode;

    }

    private void UpdateRenderScale(float newRS)
    {
        RenderScaleText.text = newRS.ToString();
    }

    private void Start()
    {
        aButton.enabled = false;
        bButton.enabled = false;
        AVariant.SetActive(isSimpleShowed);
        BVariant.SetActive(isHardShowed);
        debugPanel.SetActive(true);
        debugAction = InputSystem.actions.FindAction("Debug");
        debugAction.performed += DebugPressed;
        if (additionalDebugFunctions)
        {
            aButton.enabled = true;
            bButton.enabled = true; 
        }



        if (showFPS)
            fpsText.enabled = true;
        else fpsText.enabled = false;

        timeLeft = updateInterval;
    }

    private void DebugPressed(InputAction.CallbackContext context)
    {
        DebugToggle();
    }
    
  
    void DebugToggle()
    {
        if (isDebugShowed)
        {
            debugPanel.SetActive(false);
            isDebugShowed = false;
        }
        else
        {
            debugPanel.SetActive(true);
            isDebugShowed = true;
        }
    }



    private void Update()
    {
        frameCount++;
        totalFrames++;
        timeLeft -= Time.unscaledDeltaTime;
        if (timeLeft <= 0f)
        {
            // текущее мгновенное FPS
            currentFps = 1f / Time.unscaledDeltaTime;
            timeLeft = updateInterval;
            fpsText.text = currentFps.ToString("F0");
        }
        //if(showTrisS && totalFrames % 60 == 0)
        //{
        //    CountTrianglesOptimized();
        //}


        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            DebugToggle();
        }


    }

    private void CountTrianglesOptimized()  // Нужен доступ read/write на каждоцй модели. Можно обойтись
    {
        //int triangles = 0;
        //int objects = 0;

        //// Быстрый подсчет только активных объектов
        //MeshFilter[] meshFilters = FindObjectsByType<MeshFilter>(FindObjectsSortMode.None);
        //foreach (MeshFilter mf in meshFilters)
        //{
        //    if (mf.gameObject.activeInHierarchy && mf.sharedMesh != null)
        //    {
        //        triangles += mf.sharedMesh.triangles.Length / 3;
        //        objects++;
        //    }
        //}
    }

}
