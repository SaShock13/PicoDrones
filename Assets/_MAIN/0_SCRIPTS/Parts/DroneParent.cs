using UnityEngine;

public class DroneParent : MonoBehaviour
{
    public MainColliderDeactivator mainColliderDeactivator;

    private void Awake()
    {
        mainColliderDeactivator = GetComponentInParent<MainColliderDeactivator>();
    }
    public void ActivateCollider()
    {
        mainColliderDeactivator.ActivateBySocket();
    }
    public void DeactivateCollider()
    {
        mainColliderDeactivator.DeactivateBySocket();
    }
}
