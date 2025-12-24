using System;
using UnityEngine;
using UnityEngine.InputSystem;


// По нажатию кнопки деактивирует коллайдер, охватывающий весь корпус  , и не дающий выделять детали на раме
public class MainColliderDeactivator : MonoBehaviour
{
	[SerializeField] GameObject mainColliderObj;
    InputAction snapAction;
    private Renderer mainRenderer;

    [SerializeField] private Material transparentMaterial;
    private Material originalMaterial;
    private bool isShellInSocket = false;
    private bool deactivatedBySocket = false;

    private DronePart dronePart;


    private void Awake()
    {
        snapAction = InputSystem.actions.FindAction("Snap");
    }
    private void Start()
    {       
        mainColliderObj.SetActive(true); // коллайдер изначально включен, но при зажатии клавиши Snap - отключается
        mainRenderer = GetComponentInChildren<Renderer>();
        dronePart = GetComponent<DronePart>();
    }


    private void OnEnable()
    {
        snapAction.started += DeactivateCollider;
        snapAction.canceled += ActivateCollider;
    }
    private void OnDisable()
    {
        snapAction.started -= DeactivateCollider;
        snapAction.canceled -= ActivateCollider;
    }


    private void Update()
    {

		if (Input.GetKeyDown(KeyCode.Space))
        {

            //Debug.Log($"5 pressed {this}");
            Deactivate();

        }

        if (Input.GetKeyUp(KeyCode.Space))
        {


            //Debug.Log($"5 released {this}");
            Activate();
        }


    }

    public void ActivateCollider(InputAction.CallbackContext context)
    {
        Debug.Log($"Try Activate main collider {this}");
        Activate();
    }

    public void DeactivateCollider(InputAction.CallbackContext context)
    {

        Debug.Log($"Try Deactivate main collider {this}");
        Deactivate(); 
    }
    private void Activate()
    {
        //if (isShellInSocket)
        //{
        //    mainColliderObj.SetActive(true);
        //}

        dronePart.MakeOpaque();        
        mainColliderObj.SetActive(true);
    }

    private void Deactivate()
    {

        //if (isShellInSocket)
        //{
        //    mainColliderObj.SetActive(false); 
        //}
        dronePart.MakeTransparent();        
        mainColliderObj.SetActive(false); 
    }

    public void DeactivateBySocket()
    {
        isShellInSocket = false;
        deactivatedBySocket = true;
        mainColliderObj.SetActive(false);
    }
    public void ActivateBySocket()
    {
        isShellInSocket = true;
        deactivatedBySocket = false;
        mainColliderObj.SetActive(true);
    }


}
