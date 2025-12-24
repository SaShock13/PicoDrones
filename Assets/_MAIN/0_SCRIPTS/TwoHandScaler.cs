using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using Zenject;

[RequireComponent(typeof(XRGrabInteractable))]
public class TwoHandScaler : MonoBehaviour  /// todo !!!! На сокетирование влияет - из сокета не достается просто так. только через зажатие снап и то не всегда!!!! Если удалить этот скрипт - Вс тавляется и вынимается без лишних нажатий , что и надо мне.
{
    [SerializeField] private bool lockRotationWhileScaling = true;

    private XRGrabInteractable grabInteractable;
    private XRBaseInteractor firstInteractor;
    private XRBaseInteractor secondInteractor;

    private float initialDistance = 1;
    private Vector3 initialScale;

    private Vector3 _startPosition;
    private Quaternion _startRotation;
    private Vector3 _startScale;
    private Transform _startParent;

    // Cached grab settings
    private bool initialMatchAttachRotation;
    private bool initialMatchAttachPosition;
    private bool initialTrackRotation;
    private bool initialTrackPosition;

    private Cancelator _cancelator;  // todo как его получить по Zenject после инстанцирования нового префаба
    private UndoHandler _undoHandler;

    public Transform origParent;


    [Inject]
    public void Construct(UndoHandler undoHandler)  // todo чтото с инъекцией не так???
    {
        //_cancelator = cancelator;
        _undoHandler = undoHandler;
    }


    private void Awake()
    {
        firstInteractor = null;
        secondInteractor = null;
        initialScale = transform.localScale;
        origParent = transform.parent;
        _cancelator = FindFirstObjectByType<Cancelator>();
        grabInteractable = GetComponent<XRGrabInteractable>();
        

        initialMatchAttachRotation = grabInteractable.matchAttachRotation;
        initialMatchAttachPosition = grabInteractable.matchAttachPosition;
        initialTrackRotation = grabInteractable.trackRotation;
        initialTrackPosition = grabInteractable.trackPosition;
    }
    //private void OnEnable()
    //{
    //    initialDistance = 1;
    //    firstInteractor = null;
    //    secondInteractor = null;
    //    grabInteractable.selectEntered.AddListener(OnSelectEntered);
    //    grabInteractable.selectExited.AddListener(OnSelectExited);
    //    grabInteractable.hoverEntered.AddListener(OnHoverEntered);
    //    grabInteractable.hoverExited.AddListener(OnHoverExited);
    //}

    //private void OnDisable()
    //{
    //    firstInteractor = null;
    //    secondInteractor = null;
    //}
    private void OnHoverExited(HoverExitEventArgs arg0)
    {
        
    }

    private void OnHoverEntered(HoverEnterEventArgs arg0)
    {
        origParent = transform.parent;
    }

    private void OnDestroy()
    {
        grabInteractable.selectEntered.RemoveListener(OnSelectEntered);
        grabInteractable.selectExited.RemoveListener(OnSelectExited);
        grabInteractable.hoverEntered.RemoveListener(OnHoverEntered);
        grabInteractable.hoverExited.RemoveListener(OnHoverExited);
    }
    private void OnEnable()
    {
        ResetState();
        grabInteractable.selectEntered.AddListener(OnSelectEntered);
        grabInteractable.selectExited.AddListener(OnSelectExited);
        grabInteractable.hoverEntered.AddListener(OnHoverEntered);
        grabInteractable.hoverExited.AddListener(OnHoverExited);
    }

    private void OnDisable()
    {
        ResetState();
        grabInteractable.selectEntered.RemoveListener(OnSelectEntered);
        grabInteractable.selectExited.RemoveListener(OnSelectExited);
        grabInteractable.hoverEntered.RemoveListener(OnHoverEntered);
        grabInteractable.hoverExited.RemoveListener(OnHoverExited);
    }

    private void ResetState()
    {
        firstInteractor = null;
        secondInteractor = null;
        initialDistance = 1f;

        // Восстанавливаем настройки grab при выключении
        if (grabInteractable != null)
        {
            grabInteractable.matchAttachPosition = initialMatchAttachPosition;
            grabInteractable.matchAttachRotation = initialMatchAttachRotation;
            grabInteractable.trackPosition = initialTrackPosition;
            grabInteractable.trackRotation = initialTrackRotation;
        }
    }

    private void OnSelectEntered(SelectEnterEventArgs args)
    {
        var interactor = args.interactorObject as XRBaseInteractor;
        if (interactor is ParentingSocketInteractor)
        {
            Debug.Log($"intercator is ParentingSocketInteractor {this}");
            return;
        }
        if (firstInteractor == null)
        {
            _startPosition = transform.position;
            _startRotation = transform.rotation;
            _startScale = transform.localScale;
            _startParent = transform.parent;
            
            firstInteractor = interactor;
        }
        else if (secondInteractor == null)
        {
            secondInteractor = interactor;
            BeginTwoHandedScaling();
        }
    }

    private void OnSelectExited(SelectExitEventArgs args)
    {
        var interactor = args.interactorObject as XRBaseInteractor;

        if (interactor == secondInteractor)
        {
            secondInteractor = null;
            grabInteractable.matchAttachPosition = initialMatchAttachPosition;

            //grabInteractable.trackRotation = initialTrackRotation;
            //grabInteractable.trackPosition = initialTrackPosition;
        }
        else if (interactor == firstInteractor)
        {
            firstInteractor = secondInteractor;
            secondInteractor = null;
            grabInteractable.matchAttachPosition = initialMatchAttachPosition;


            //Debug.Log($"message {transform.name + _startPosition+ _startRotation+ _startScale+ _startParent+transform.position+ transform.rotation+ transform.localScale+ transform.parent}");

            //Debug.Log($"_undoHandler {_undoHandler!= null}");
            _undoHandler.ExecuteCommand(new MoveCommand(transform, _startPosition, _startRotation, _startScale, _startParent,   // todo ломаентся при взятии второй раз
                transform.position, transform.rotation, transform.localScale, transform.parent));
            //grabInteractable.trackRotation = initialTrackRotation;
            //grabInteractable.trackPosition = initialTrackPosition;
        }

        if (firstInteractor == null && secondInteractor == null)
        {
            EndTwoHandedScaling();
        }
    }

    private void BeginTwoHandedScaling()
    {
        initialScale = transform.localScale;
        initialDistance = Vector3.Distance(
            firstInteractor.transform.position,
            secondInteractor.transform.position
            );

        grabInteractable.matchAttachPosition = false;
        if (lockRotationWhileScaling)
            grabInteractable.matchAttachRotation = false;
        grabInteractable.trackPosition = false;
        grabInteractable.trackRotation = false;
    }

    private void Update()
    {
        if (firstInteractor != null && secondInteractor != null)
        {

            float currentDistance = Vector3.Distance(
                firstInteractor.transform.position,
                secondInteractor.transform.position
            );

            //Debug.Log($"currentDistance  {currentDistance}");

            //Debug.Log($"!!!!!!!!!!!! currentDistance {currentDistance} initialDistance {initialDistance} ");
            float scaleFactor = currentDistance / initialDistance;


            //Debug.Log($"!!!!!!!!!!!! initialScale {initialScale} scaleFactor {scaleFactor} ");
            if (scaleFactor!=null)
            {
                transform.localScale = initialScale * scaleFactor;  // todo Скейл при возвращении в режим конструктора ломаентся NaNaNa
            }
        }

        

    }
    private void EndTwoHandedScaling()
    {
        grabInteractable.matchAttachPosition = initialMatchAttachPosition;
        grabInteractable.matchAttachRotation = initialMatchAttachRotation;
        grabInteractable.trackPosition = initialTrackPosition;
        grabInteractable.trackRotation = initialTrackRotation;
        initialDistance = 0f;
        initialScale = transform.localScale;
    }
}
