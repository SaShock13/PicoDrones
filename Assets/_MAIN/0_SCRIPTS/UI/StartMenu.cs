using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Zenject;

public class StartMenu : MonoBehaviour
{
    private AsyncOperation sceneLoading;
    private bool isLoading = false;
    private bool isReadyToActivate = false;
    private ISceneLoader _sceneLoader;
    [SerializeField] private TMP_Text startBtnText ;
    [SerializeField] private Button startBtn ;
    [SerializeField] private InputActionAsset inputActionsAsset;
    [SerializeField] private CharacterController controller;


    [Inject]
    public void Construct(ISceneLoader sceneLoader)
    {
        _sceneLoader = sceneLoader;
    }


    IEnumerator Start()
    {
        //var leftLoco = inputActionsAsset.FindActionMap("XRI Left Locomotion");
        //var rightLoco = inputActionsAsset.FindActionMap("XRI Right Locomotion");
        //var headMap = inputActionsAsset.FindActionMap("XRI Head");
        //var leftCtrMap = inputActionsAsset.FindActionMap("XRI Left");
        //var rightCtrlMap = inputActionsAsset.FindActionMap("XRI Right");

        //Debug.Log($"leftLoco {leftLoco != null}  rightLoco {rightLoco != null}");
        yield return null;
        
        //foreach (var actionMap in inputActionsAsset.actionMaps)
        //{
        //    actionMap.Disable();
        //}

        //headMap.Enable();
        //leftCtrMap.Enable();
        //rightCtrlMap.Enable();
        //leftLoco.Disable();
        //rightLoco.Disable();

        //Debug.Log($"Start Loading... {this}");
        //var time = Time.time;   
        //sceneLoading = SceneManager.LoadSceneAsync(1);
        //sceneLoading.allowSceneActivation = false;
        startBtnText.text = "ЗАГРУЗКА СЦЕНЫ ...";
        startBtn.enabled = false;
        // Ждем загрузки
        //while (!sceneLoading.isDone && sceneLoading.progress < 0.9f)
        //{
        //    float progress = sceneLoading.progress * 100f;
        //    Debug.Log($"📊 Прогресс загрузки: {progress:F1}%");
        //    yield return null;
        //}
        //isReadyToActivate = true;
        
        //Debug.Log($"Scene Loaded in {Time.time - time} ms");
        yield return new WaitForSeconds(1);
        //_sceneLoader.PreloadSceneAsync("MainScene", OnMainSceneLoaded);
        yield return null;
    }

    private void OnMainSceneLoaded()
    {
        startBtn.enabled = true;
        startBtnText.text = "НАЧАТЬ КОНСТРУИРОВАНИЕ";
        isReadyToActivate = true;
    }


    public void StartConstructor()
    {

        Debug.Log($"StartConstructor clicked {this}");
        StartCoroutine(OnStartClickedCoroutine());
    }

    private IEnumerator OnStartClickedCoroutine()
    {
        yield return null;
        yield return new WaitUntil(()=>isReadyToActivate);

        _sceneLoader.ActivatePreloadedScene();

        //sceneLoading.allowSceneActivation = true;
    }


    private void Update()
    {

        if (Input.GetKeyDown(KeyCode.Alpha1))  // todo Убрать. для отладки чисто. 
        {

            Debug.Log($"Alpha1 pressed {this}");
            _sceneLoader.ActivatePreloadedScene();
        }

    }
}
