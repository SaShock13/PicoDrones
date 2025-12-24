using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class ActiveSocketHandler : MonoBehaviour
{
    ParentingSocketInteractor activeSocket;
    ParentingSocketInteractor unActiveSocket;

    [SerializeField] ParentingSocketInteractor firstSocket;
    [SerializeField] ParentingSocketInteractor secondSocket;


    private void Start()
    {
        firstSocket.selectEntered.AddListener(SocketEntered);
        secondSocket.selectEntered.AddListener(SocketEntered);

        firstSocket.selectExited.AddListener(SocketExited);
        secondSocket.selectExited.AddListener(SocketExited);
    }

    private void OnEnable()
    {
        if (activeSocket != null) activeSocket.enabled = true;
        if (unActiveSocket != null) unActiveSocket.enabled = false;
    }

    private void OnDisable()
    {
        
    }


    // Селект один сокет - другой отключается
    private void SocketEntered(SelectEnterEventArgs arg0)
    {

        Debug.Log($"Entered socken  {arg0.interactorObject.transform.name}");
        if (firstSocket == arg0.interactorObject as ParentingSocketInteractor)
        {

            Debug.Log($"Entered firstSocket {this}");
            activeSocket = firstSocket;
            unActiveSocket = secondSocket;
            secondSocket.enabled = false;

        }
        else if(secondSocket == arg0.interactorObject as ParentingSocketInteractor)
        {
            Debug.Log($"Entered secondSocket {this}");
            activeSocket = secondSocket;
            unActiveSocket = firstSocket;
            firstSocket.enabled = false;
        }
        else Debug.Log($"Entered NOT SOcket {this}");


    }
    private void SocketExited(SelectExitEventArgs arg0)
    {

        if (unActiveSocket!=null)
        {
            unActiveSocket.enabled = true; 
        }
            
    }



}
