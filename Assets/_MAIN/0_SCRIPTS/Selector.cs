using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class Selector : MonoBehaviour
{

    [SerializeField] private XRBaseInteractor[] interactors;
    [SerializeField] private InputActionReference aActionRef;
    private InputAction aAction;
    private IPropertiesChangable hoveredPart;
    private IPropertiesChangable selectedPart;

    public event Action<IPropertiesChangable> OnPartSelected;

    private InputAction leftTriggerAction;
    private InputAction rightTriggerAction;

    private void Awake()
    {
        aAction = InputSystem.actions.FindAction("AButton");
        //leftTriggerAction = InputSystem.actions.FindAction("PartSelect");
        //rightTriggerAction = InputSystem.actions.FindAction("Activate");
    }

    void OnEnable()
    {
        
        //aActionRef.action.performed += OnSelectPressed;
        //aAction.performed += OnSelectPressed;

        foreach (var interactor in interactors)
        {
            interactor.hoverEntered.AddListener(OnHoverEntered);
            interactor.hoverExited.AddListener(OnHoverExited);
            interactor.selectEntered.AddListener(OnSelected);
        }

        //leftTriggerAction.performed += OnTriggerPressed;
        //rightTriggerAction.performed += OnTriggerPressed;
    }

    private void OnSelected(SelectEnterEventArgs arg0)
    {
        if (hoveredPart == null) return;
        selectedPart = hoveredPart;
        OnPartSelected?.Invoke(selectedPart);
    }

    void OnDisable()
    {
        //aActionRef.action.performed -= OnSelectPressed;
        //aActionRef.action.Disable();
        //aAction.performed -= OnSelectPressed;
        //aAction.Disable();

        foreach (var inter in interactors)
        {
            inter.hoverEntered.RemoveListener(OnHoverEntered);
            inter.hoverExited.RemoveListener(OnHoverExited);
        }
        //leftTriggerAction.performed -= OnTriggerPressed;
        //rightTriggerAction.performed -= OnTriggerPressed;
    }

    private void Update()
    {

        if (Input.GetKeyDown(KeyCode.E))
        {

        }

        if (Input.GetKeyUp(KeyCode.Alpha1))
        {

        }


    }
    private void OnTriggerPressed(InputAction.CallbackContext context)
    {
        if(hoveredPart == null) return;
        selectedPart = hoveredPart;
        selectedPart.VisualSelect(true);

        OnPartSelected?.Invoke(selectedPart);
    }


    void OnHoverEntered(HoverEnterEventArgs args)
    {
        var part = args.interactableObject.transform.GetComponent<IPropertiesChangable>();
        if (part == null) return;

        hoveredPart = part;
        hoveredPart.VisualSelect(true);
    }

    void OnHoverExited(HoverExitEventArgs args)
    {
        var part = args.interactableObject.transform.GetComponent<IPropertiesChangable>();
        if (part == null) return;

        part.VisualSelect(false);
        if (hoveredPart == part) hoveredPart = null;
    }



    void OnSelectPressed(InputAction.CallbackContext ctx)
    {
        SelectPart(hoveredPart);   
    }

    public void SelectPart(IPropertiesChangable part)
    {
        if (part == null) return;
        //part.Select(false);
        selectedPart = part;
        //selectedPart.Select(true);
        OnPartSelected?.Invoke(selectedPart);

    }
}
