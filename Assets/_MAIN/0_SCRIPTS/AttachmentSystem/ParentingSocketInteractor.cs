using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using static UnityEngine.Rendering.GPUSort;

public class ParentingSocketInteractor : XRSocketInteractor
{
    [Header("Parenting Settings")]
    public Transform attachParent; 
    public bool useSocketParent = true;
    private Transform interactableOriginParent;
    private AudioSource clickSound;

    public PartType partType;
    public bool isNecessaryBusy = false;
    [SerializeField] private AudioClip clickIn;
    [SerializeField] private AudioClip clickOut;

    private void Start()
    {
        clickSound = GetComponent<AudioSource>();
        if (clickSound == null ) { clickSound = gameObject.AddComponent<AudioSource>(); }
        clickSound.playOnAwake = false;
    }


    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);

        // ??????????? ?????? ? ????????
        if (args.interactableObject != null)
        {
            
            SetObjectParent(args.interactableObject.transform);
            clickSound.PlayOneShot(clickIn);
            
            //var interactable = args.interactableObject as SmartGrabInteractable;
            //if (interactable != null)
            //{
            //    interactable.SetInPlace(true);

            //    Debug.Log($"interactable  {interactable.name}  IN the place");
            //}
        }
    }

    protected override void OnSelectExited(SelectExitEventArgs args)
    {
        // ????????? ?????? ????? ??????? base (??????? ????? ???????? ??)
        var interactableTransform = args.interactableObject?.transform;


        base.OnSelectExited(args);
        
        //var interactable = args.interactableObject as SmartGrabInteractable;
        //if (interactable != null)
        //{
        //    //interactable.SetInPlace(false);

        //    Debug.Log($"interactable  {interactable.name}  OUT of place");
        //}
        // ?????????? ?????? ?? ????????
        //if (this.gameObject.activeSelf)
        //{
        //    if (interactableTransform != null)
        //    {
        //        interactableTransform.SetParent(null, true);

        //        Debug.Log($"parent setted {this.gameObject.name}");
        //    }
        //    //StartCoroutine(SelectExitCoroutine(interactableTransform));
        //}

        if (this.gameObject.activeInHierarchy)
        {
            StartCoroutine(SelectExitCoroutine(interactableTransform));
            clickSound.PlayOneShot(clickOut);

        }
        //Debug.Log($"Socket Exit select {this.gameObject.name}");
        
    }


    IEnumerator SelectExitCoroutine(Transform interactableTransform)
    {
        yield return new WaitForEndOfFrame();

        if (this.gameObject.activeSelf)
        {
            if (interactableTransform != null)
            {
                
                //interactableTransform.SetParent(interactableOriginParent, true); // нужно ли это ??
                interactableTransform.SetParent(null);  // может без родителя??

                if (interactableTransform.parent == null)
                { 
                    Debug.Log($"NullParent for  {interactableTransform.name}"); 
                }
                else  Debug.Log($"interactableTransform parent {interactableTransform.parent.name}");
                //interactableTransform.SetParent(null, true);

                //Debug.Log($"parent setted {this.gameObject.name}");
            }
            //StartCoroutine(SelectExitCoroutine(interactableTransform));
        }
        //Debug.Log($"Socket Exit select {this.gameObject.name}");


        //if (interactableTransform != null)
        //{
        //    interactableTransform.SetParent(null, true);

        //    Debug.Log($"parent setted {this.gameObject.name}");
        //}
    }



    private void SetObjectParent(Transform objectTransform)
    {
        Transform targetParent = attachParent;
        interactableOriginParent = objectTransform.parent;
        if (targetParent == null && useSocketParent) // если не установлен напрямую, то берем attachmentTransform сокета в качестве родителя присоединяемого
        {
            targetParent = attachTransform;
        }

        if (targetParent != null)
        {
            objectTransform.SetParent(targetParent, true);
            //Debug.Log($"Object {objectTransform.name} parented to {targetParent.name}");
        }
    }

    public string GetRequiredPartName()
    {
        switch (partType)
        {
            case PartType.Body: return "Корпус";
            case PartType.Gears: return "Шасси";
            case PartType.Propeller: return "Пропеллер";
            case PartType.Engine: return "Двигатель";
            case PartType.ElectronicPlate: return "Плата управления";
            case PartType.Battery: return "Аккумулятор";
            default: return name;
        }
    }
}
