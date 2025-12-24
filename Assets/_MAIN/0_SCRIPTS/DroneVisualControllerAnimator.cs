using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;

public class DroneVisualControllerAnimator : MonoBehaviour
{
    [Header("RightThumbstick")]
    [SerializeField]
    Transform m_RightThumbstickTransform;

    [Header("LeftThumbstick")]
    [SerializeField]
    Transform m_LeftThumbstickTransform;

    [SerializeField]
    Vector2 m_StickRotationRange = new Vector2(20f, 20f);

    [SerializeField]
    XRInputValueReader<Vector2> m_RightStickInput = new XRInputValueReader<Vector2>("Thumbstick");

    [SerializeField]
    XRInputValueReader<Vector2> m_LeftStickInput = new XRInputValueReader<Vector2>("Thumbstick");

    [Header("Trigger")]
    [SerializeField]
    Transform m_TriggerTransform;

    [SerializeField]
    Vector2 m_TriggerXAxisRotationRange = new Vector2(0f, -15f);

    [SerializeField]
    XRInputValueReader<float> m_TriggerInput = new XRInputValueReader<float>("Trigger");

    [Header("Grip")]
    [SerializeField]
    Transform m_GripTransform;

    [SerializeField]
    Vector2 m_GripRightRange = new Vector2(-0.0125f, -0.011f);

    [SerializeField]
    XRInputValueReader<float> m_GripInput = new XRInputValueReader<float>("Grip");

    void OnEnable()
    {
        //if (m_ThumbstickTransform == null || m_GripTransform == null || m_TriggerTransform == null)
        //{
        //    enabled = false;
        //    Debug.LogWarning($"Controller Animator component missing references on {gameObject.name}", this);
        //    return;
        //}
        if (m_RightThumbstickTransform == null || m_LeftThumbstickTransform == null)
        {
            enabled = false;
            Debug.LogWarning($"Controller Animator component missing references on {gameObject.name}", this);
            return;
        }
    }

    void Update()
    {
        if (m_RightStickInput != null)
        {
            var rStickVal = m_RightStickInput.ReadValue();
            m_RightThumbstickTransform.localRotation = Quaternion.Euler(-rStickVal.y * m_StickRotationRange.x,0f, rStickVal.x * m_StickRotationRange.y);
        }
         if (m_LeftStickInput != null)
        {
            var lStickVal = m_LeftStickInput.ReadValue();
            m_LeftThumbstickTransform.localRotation = Quaternion.Euler(-lStickVal.y * m_StickRotationRange.x,0f, lStickVal.x * m_StickRotationRange.y);
        }



        //if (m_TriggerInput != null)
        //{
        //    var triggerVal = m_TriggerInput.ReadValue();
        //    m_TriggerTransform.localRotation = Quaternion.Euler(Mathf.Lerp(m_TriggerXAxisRotationRange.x, m_TriggerXAxisRotationRange.y, triggerVal), 0f, 0f);
        //}

        //if (m_GripInput != null)
        //{
        //    var gripVal = m_GripInput.ReadValue();
        //    var currentPos = m_GripTransform.localPosition;
        //    m_GripTransform.localPosition = new Vector3(Mathf.Lerp(m_GripRightRange.x, m_GripRightRange.y, gripVal), currentPos.y, currentPos.z);
        //}
    }
}




