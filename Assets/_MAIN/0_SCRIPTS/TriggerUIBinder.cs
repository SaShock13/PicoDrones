using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class TriggerUIBinder : MonoBehaviour
{
    [Header("UI Элементы")]
    public Slider targetSlider;
    public float sliderValue;
    public Button targetButton;

    XRBaseInteractable interactable;

    void Awake()
    {
        interactable = GetComponent<XRBaseInteractable>();
        interactable.selectEntered.AddListener(OnSelect);
        interactable.activated.AddListener(OnActivated);
    }

    private void OnActivated(ActivateEventArgs arg0)
    {
        //Debug.Log($"OnActivated {this}");

        // Это вызывается, когда по этой зоне стреляют и нажимают кнопку
        //if (targetSlider != null)
        //    targetSlider.value = sliderValue;
        //if (targetButton != null)
        //    targetButton.onClick.Invoke();
    }

    void OnDestroy()
    {
        interactable.selectEntered.RemoveListener(OnSelect);
        interactable.activated.RemoveListener(OnActivated);
    }

    public void OnSelectTest()
    {

        //Debug.Log($"Test Work {this}");
    }

    private void OnSelect(SelectEnterEventArgs args)
    {
        //Debug.Log($"OnSelect {this}");

        // Это вызывается, когда по этой зоне стреляют и нажимают кнопку
        if (targetSlider != null)
            targetSlider.value = sliderValue;
        if (targetButton != null)
            targetButton.onClick.Invoke();
    }
}
