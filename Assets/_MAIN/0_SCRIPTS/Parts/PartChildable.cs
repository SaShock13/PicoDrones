using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class PartChildable : XRGrabInteractable
{
    [SerializeField] InputActionReference aButtonReference;
    protected Transform parentTransform = null;
    private Transform originalParent;

    private AudioSource clickSound;
    public AudioClip clickIn;
    public AudioClip clickOut;
    public AudioClip clickSilent;


    private bool isDraggable = true;
    public bool isParentable = true;
    public bool isInParentZone = false;

    public bool IsDraggable 
    {
        get { return isDraggable; }
        set 
        {
            if (isDraggable != value)
            {
                if (isDraggable)
                {
                    clickSound.volume = 1f;
                    clickSound.PlayOneShot(clickIn);
                }
                else
                {
                    clickSound.volume = 0.6f;
                    clickSound.PlayOneShot(clickOut);
                }
            }
            else
            {
                clickSound.volume = 0.4f;
                clickSound.PlayOneShot(clickSilent);
            }
            isDraggable = value;
        }
    }



    private void Start()
    {
        clickSound = GetComponent<AudioSource>();
        if (clickSound == null) { clickSound = gameObject.AddComponent<AudioSource>(); }
        clickSound.playOnAwake = false;
        retainTransformParent = isParentable;
    }

    public override bool IsSelectableBy(IXRSelectInteractor interactor)
    {
        return IsDraggable && base.IsSelectableBy(interactor);
    }


    private void OnTriggerEnter(Collider other)
    {

        //ebug.Log($"OnTriggerEnter {this}");
        if (isParentable)
        {
            if (other.CompareTag("DronParent"))
            {
                isInParentZone = true;
                parentTransform = other.transform;
                //Debug.Log($"parentTransform  {parentTransform}");


            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (isParentable)
        {
            //Debug.Log($"OnTriggerExit");
            if (other.CompareTag("DronParent"))
            {
                isInParentZone = false;
                //Debug.Log($"DroneParent exit {this}");
                parentTransform = null;
            }
        }
    }

    protected override void OnSelectExited(SelectExitEventArgs args) 
    {
        base.OnSelectExited(args);
        if (isInParentZone)
        {
            if (parentTransform != null && parentTransform.gameObject.activeInHierarchy)
            {
                if (isParentable)
                {
                    transform.parent = parentTransform;
                    if (parentTransform.TryGetComponent<DroneParent>(out var parent) && this.transform.CompareTag("Shell"))
                    {
                        parent.ActivateCollider();
                    }
                    //clickSound.PlayOneShot(clickIn);
                    //Debug.Log($"{this.name} PArented with {parentTransform.name}");
                    IsDraggable = false; // если запарентился то уже просто так не сдвинуть.

                }

            }
            if (isParentable)
            {
                isInParentZone = true; 
            }
        }
        else
        {
            IsDraggable = true;
            if(isParentable) transform.parent = null;
        }
    }

}
