using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.OpenXR.Features;

// Add to main scene camera
public class SpacewarpController : MonoBehaviour
{

    [SerializeField] private bool isSpaceWarpEnable  = false;

    void Start()
    {
        // Enable spacewarp when scene loads
        //if (isSpaceWarpEnable)
        //{
        //    SpacewarpFeature.SetSpacewarp(true); 
        //}
    }

    void Update()
    {
        // Update spacewarp with camera position and rotation
        //SpacewarpFeature.SetAppSpaceTransform(transform.position, transform.rotation);
    }


    //[SerializeField] private XROrigin xrOrigin;
    //[SerializeField] private Camera xrCamera;

    //[SerializeField] private bool enableSpacewarp = true;

    //private InputDevice headDevice;
    //private bool spacewarpActive = false;

    //void Start()
    //{
    //    // Enable spacewarp when scene loads
    //    //SpacewarpFeature.SetSpacewarp(true);
        
    //    if (xrOrigin == null)
    //        xrOrigin = FindFirstObjectByType<XROrigin>();
    //    if (xrCamera == null && xrOrigin != null)
    //        xrCamera = xrOrigin.Camera;

    //    EnableSpacewarp();
    //}
    



    //void Update()
    //{
    //    // XR Origin обычно сам обновляет камеру,
    //    // но для Spacewarp нужно убедиться в ручном обновлении
    //    UpdateHeadTracking();
    //}

    //void UpdateHeadTracking()
    //{
    //    if (!spacewarpActive || xrCamera == null) return;

    //    // Явно получаем данные трекинга головы
    //    if (headDevice.isValid)
    //    {
    //        // Получаем позицию и ротацию
    //        if (headDevice.TryGetFeatureValue(CommonUsages.centerEyePosition, out Vector3 headPosition) &&
    //            headDevice.TryGetFeatureValue(CommonUsages.centerEyeRotation, out Quaternion headRotation))
    //        {
    //            // ПРИМЕНЯЕМ напрямую к камере
    //            xrCamera.transform.localPosition = headPosition;
    //            xrCamera.transform.localRotation = headRotation;

    //            // Для отладки (можно убрать)
    //            Debug.Log($"Camera updated - Pos: {headPosition}, Rot: {headRotation.eulerAngles}");
    //        }
    //        else
    //        {
    //            Debug.LogWarning("Failed to get head tracking data");
    //        }
    //    }
    //    else
    //    {
    //        // Переполучаем устройство если потеряно
    //        headDevice = InputDevices.GetDeviceAtXRNode(XRNode.Head);
    //    }
    //}


    //public void EnableSpacewarp()
    //{
    //    OVRManager.SetSpaceWarp(true);
    //    //SpacewarpFeature.SetSpacewarp(true);
    //    Debug.Log("Spacewarp enabled for XR Origin");
    //}
}