using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Video;

public class Tutorial : MonoBehaviour
{

    [SerializeField] private GameObject videoTutorCanvas ;
    [SerializeField] private GameObject tipsTutorCanvas ;

    [SerializeField] private Vector3 offset  = Vector3.zero; 

    Transform headTransform; // todo  получать трансформ головы.
    private bool isShowed = false;

    public float distance = 1f;
    Vector3 targetPosition;

    public InputActionAsset inputActions;

    public float tutorialTime = 1;

    private Coroutine stopTutorCoroutine;
    private VideoPlayer videoPlayer;


    [SerializeField] private bool allowShowTutorial = true;
    private InputAction tutorAction;

    private void Start()
    {
        videoTutorCanvas.SetActive(isShowed);
        tipsTutorCanvas.SetActive(isShowed);

        headTransform = Camera.main.transform;
        videoPlayer = GetComponentInChildren<VideoPlayer>();
        videoPlayer.Stop();

        tutorAction = InputSystem.actions.FindAction("Tutorial");
        tutorAction.performed += TutorPerformed;

    }

    private void TutorPerformed(InputAction.CallbackContext context)
    {
        ToggleTutorCanvas();
    }

    private void Update()
    {
        HandleDebugInput();

    }

    private void HandleDebugInput()
    {
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            ToggleTutorCanvas();
        }
    }

    private void ToggleTutorCanvas()
    {
        if (allowShowTutorial)
        {
            isShowed = !isShowed;
            if (isShowed)
            {
                videoPlayer.Play();
                CanvasPositioning();
                videoTutorCanvas.SetActive(true);
                tipsTutorCanvas.SetActive(true);
                inputActions.Disable();// todo предусмотреть выход из туториала. Оставлять мапу какю-то включенной или по времени.
                stopTutorCoroutine = StartCoroutine(StopTutorialCoroutine());
            }
            else
            {
                videoPlayer.Stop();
                videoTutorCanvas.SetActive(false);
                tipsTutorCanvas.SetActive(false);
                inputActions.Enable();
                StopCoroutine(stopTutorCoroutine);
            } 
        }
    }


    IEnumerator StopTutorialCoroutine()
    {
        yield return new WaitForSeconds(tutorialTime);
        videoPlayer.Stop();
        if (isShowed) ToggleTutorCanvas();
    }


    private void CanvasPositioning()
    {
        targetPosition = headTransform.position + headTransform.forward * distance;
        videoTutorCanvas.transform.position = targetPosition;
        // Поворачиваем объект к камере 
        videoTutorCanvas.transform.LookAt(headTransform);
        videoTutorCanvas.transform.Rotate(0, 180, 0); // Развернуть лицом к пользователю
    }
}
