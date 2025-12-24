using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class testtttt : MonoBehaviour
{
        public InputActionAsset inputActions;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var activeMaps = InputSystem.ListEnabledActions()
           .Select(action => action.actionMap)
           .Distinct();

        foreach (var map in activeMaps)
        {
            Debug.Log($"Active: {map.name}");
        }
    }


}
