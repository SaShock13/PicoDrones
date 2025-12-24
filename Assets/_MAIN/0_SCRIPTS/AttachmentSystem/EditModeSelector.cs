using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class EditModeSelector : MonoBehaviour  // todo ПЕРЕНЕСТИ функционал в Part так как выключение слотов для конкретного обьекта, то возможно, лучше это на обьекте и делать, так меньше движений будет.
{
    private List<XRSocketInteractor> _parts = new ();
    [SerializeField] InputActionReference snapButtonReference;
    private InputAction snapAction;
    private bool isEditMode = true;
   
    private XRBaseInteractable interactable;
    private XRSocketInteractor currentSocket;
    XRBaseInteractable hovered;
    PartChildable part;

    [SerializeField] private XRBaseInteractor interactor;


    private void Awake()
    {
        snapAction = InputSystem.actions.FindAction("Snap");
    }

    private void OnEnable()
    {
        interactor.hoverEntered.AddListener(OnHoverEnter);
        interactor.hoverExited.AddListener(OnHoverExit);
        snapAction.started += SnapOffPressed;
        snapAction.canceled += SnapOnPressed;
    }

    private void OnDisable()
    {
        interactor.hoverEntered.RemoveListener(OnHoverEnter);
        interactor.hoverExited.RemoveListener(OnHoverExit);
        snapAction.started -= SnapOffPressed;
        snapAction.canceled -= SnapOnPressed;
    }

    private void OnHoverEnter(HoverEnterEventArgs args)
    {
        // args.interactableObject — это XRBaseInteractable
        hovered = args.interactableObject as XRBaseInteractable;
        //Debug.Log("Навёлся на объект: " + hovered.name);
    }

    private void OnHoverExit(HoverExitEventArgs args)
    {

        //Debug.Log("Ушёл с объекта: " + hovered.name);
        if(hovered == args.interactableObject as XRBaseInteractable) hovered = null ;
    }

    private void Start()
    {
        
        FindAllSockets();
        
        //snapButtonReference.action.started += SnapOff;
        //snapButtonReference.action.canceled += SnapOn;
    }

    private void SnapOffPressed(InputAction.CallbackContext context)
    {
        SnapOff();
    }

    private void SnapOff()
    {
        if (hovered != null)
        {
            //

            StartCoroutine(SnapOffCoroutine());
        }
    }

    private void SnapOnPressed(InputAction.CallbackContext context)
    {
        SnapOn();
    }

    private void SnapOn()
    {
        
        StartCoroutine(SnapOnCoroutine());
    }


    IEnumerator SnapOnCoroutine()
    {
        yield return null;

        if (currentSocket != null) currentSocket.enabled = true;
        if (part != null && part.isInParentZone)
        {
            part.IsDraggable = false;
            //Debug.Log($"Snap ON {this}");
        }

    }
    IEnumerator SnapOffCoroutine()
    {
        yield return null;

        if (hovered!= null)
        {
            //ProcessHitObject(hovered.gameObject);  // todo Когда twoHandScaler пофиксят, можно убрать. Пока без этого не отсоединяется. Либо скалер и это, либо ни того ни другого.
            part = hovered as PartChildable;
            if (part == null)
            {
                part = hovered as GravityChildable;
            }
                if (part != null)
            {
                part.IsDraggable = true;
                //($"Snap Off {this}");
            } 
        }
    }


    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Space))
        {
            SnapOff();
        }

        if (Input.GetKeyUp(KeyCode.Space))
        {
            SnapOn();
        }

    }

    private void FindAllSockets()
    {
        _parts.Clear ();
        _parts.AddRange(FindObjectsByType<XRSocketInteractor>(FindObjectsSortMode.None));
    }




    private void ProcessHitObject(GameObject hitObject)
    {
        // Вызываем события на объекте
        hitObject.SendMessage("OnControllerButtonPressed", SendMessageOptions.DontRequireReceiver);

        //Debug.Log($"hitObject {hitObject.name}");
        // Или работаем с конкретными компонентами
        
        //interactable = hitObject.GetComponent<XRBaseInteractable>();
        currentSocket = GetAttachedSocketInteractor();
        if(currentSocket != null) currentSocket.enabled = false;
    }


    

  

    // Получить слот, к которому прикреплен этот объект
    public XRSocketInteractor GetAttachedSocketInteractor()
    {
        if (hovered == null) return null;

        // Получаем менеджер взаимодействий
        var interactionManager = hovered.interactionManager;
        if (interactionManager == null) return null;
          

        // Проверяем, выбран ли этот объект каким-либо интерактором
        foreach (var interactor in hovered.interactorsHovering)
        {
            if (interactor is XRSocketInteractor socketInteractor)
            {
                    //Debug.Log($"socketInteractor found {socketInteractor}");
                if (socketInteractor.hasSelection && socketInteractor.firstInteractableSelected == hovered)
                {

                    return socketInteractor;

                }
            }
        }

        //Debug.Log($"socketInteractor NOT found  {this}");

        return null;
    }

    //// Проверить, прикреплен ли объект к слоту
    //public bool IsAttachedToSocket()
    //{
    //    return GetAttachedSocketInteractor() != null;
    //}

    //// Получить Transform слота
    //public Transform GetSocketTransform()
    //{
    //    var socket = GetAttachedSocketInteractor();
    //    return socket?.transform;
    //}
}
