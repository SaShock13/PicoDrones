using UnityEngine;

[CreateAssetMenu(fileName = "FlySettings", menuName = "Scriptable Objects/FlySettings")]
public class FlySettingsSO : ScriptableObject
{
    public float tiltVelocity = 2f;
    public float thrustVelocity = 5f;
    [Header("Physics Settings")]
    public float _baseThrust = 15f;
    [Range(0.1f, 2)] public float thrustForceCoeff = 0.5f;
    public float _tiltForce = 8f;
    public float _rotationTorque = 5f;
    public float _stabilizationStrength = 3f;
    public float _maxTiltAngle = 45f;

}
