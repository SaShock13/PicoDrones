using UnityEditor;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit;

public class TestUndoSystem : MonoBehaviour
{
    private XRGrabInteractable _grab;
    //private Transform _startTransform;

    private Vector3 _startPosition;
    private Quaternion _startRotation;
    private Vector3 _startScale;
    private Transform _startParent;

    private ICommand moveCommand;

    private void Awake()
    {
        _grab = GetComponent<XRGrabInteractable>();
        _grab.selectEntered.AddListener(OnGrabStart);
        _grab.selectExited.AddListener(OnGrabEnd);
    }

    private void OnDestroy()
    {
        _grab.selectEntered.RemoveListener(OnGrabStart);
        _grab.selectExited.RemoveListener(OnGrabEnd);
    }

    private void OnGrabStart(SelectEnterEventArgs args)
    {
        _startPosition = transform.position;
        _startRotation = transform.rotation;
        _startScale = transform.localScale;
        _startParent = transform.parent;

    }

    private void OnGrabEnd(SelectExitEventArgs args)
    {
        // Сохраняем позицию ПОСЛЕ перетаскивания
        Vector3 endPos = transform.position;



        moveCommand = new MoveCommand(transform, _startPosition,_startRotation,_startScale,_startParent , 
                transform.position,transform.rotation,transform.localScale,transform.parent );
    }

    private void Update()
    {

        


    }
}
