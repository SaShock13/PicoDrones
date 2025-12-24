
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class GravityChildable : PartChildable
{
    
    protected override void OnSelectExited(SelectExitEventArgs args) // todo реализовать включение главного коллайдера, при вхождении корпуса(проверка по типу dronePart).
    {
        base.OnSelectExited(args);
        if (isInParentZone)
        {
            if (parentTransform != null && parentTransform.gameObject.activeInHierarchy)
            {
                transform.parent = parentTransform;
                if (parentTransform.TryGetComponent<DroneParent>(out var parent) && this.transform.CompareTag("Shell"))
                {
                    parent.ActivateCollider();
                }
                //clickSound.PlayOneShot(clickIn);
                //Debug.Log($"{this.name} PArented with {parentTransform.name}");
                IsDraggable = false; // если запарентился то уже просто так не сдвинуть.
                var rb = GetComponent<Rigidbody>();
                rb.isKinematic = true;

            }
            if (isParentable)
            {
                isInParentZone = true;
            }
        }
        else
        {
            IsDraggable = true;
            var rb = GetComponent<Rigidbody>();
            rb.isKinematic = false;
            if (isParentable) transform.parent = null;
        }
    }

}
