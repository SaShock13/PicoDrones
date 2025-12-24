using System.Runtime.InteropServices;
using UnityEditor;
using UnityEngine;
using UnityEngine.XR.OpenXR.Features;


#if UNITY_EDITOR
// OpenXR feature declaration.
[UnityEditor.XR.OpenXR.Features.OpenXRFeature(UiName = "URP Application Spacewarp",
    Desc = @"URP Application Spacewarp feature",
    Company = "Unity",
    DocumentationLink = "",
    OpenxrExtensionStrings = "XR_FB_space_warp",
    Version = "1.0.0",
    BuildTargetGroups = new[] { BuildTargetGroup.Android },
    FeatureId = featureId)]
#endif
public class SpacewarpFeature : OpenXRFeature
{
    // The feature id string. This is used to give the feature a well known id for reference.
    public const string featureId = "com.unity.openxr.feature.Spacewarp";


    // Turn spacewarp on or off.
    public static bool SetSpacewarp(bool enabled)
    {
        return MetaSetSpaceWarp(enabled);
    }

    // Update spacewarp for camera movement.
    public static bool SetAppSpaceTransform(Vector3 position, Quaternion rotation)
    {
        return MetaSetAppSpacePosition(
                   position.x,
                   position.y,
                   position.z)
               &&
               MetaSetAppSpaceRotation(
                   rotation.x,
                   rotation.y,
                   rotation.z,
                   rotation.w);
    }

    // Import functions from the UnityOpenXR dll.
    [DllImport("UnityOpenXR", EntryPoint = "MetaSetSpaceWarp")]
    private static extern bool MetaSetSpaceWarp(bool enabled);

    [DllImport("UnityOpenXR", EntryPoint = "MetaSetAppSpacePosition")]
    private static extern bool MetaSetAppSpacePosition(float x, float y, float z);

    [DllImport("UnityOpenXR", EntryPoint = "MetaSetAppSpaceRotation")]
    private static extern bool MetaSetAppSpaceRotation(float x, float y, float z, float w);
}