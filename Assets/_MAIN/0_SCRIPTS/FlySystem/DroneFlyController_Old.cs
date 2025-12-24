using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(Rigidbody))]
public class DroneFlyController_Old : MonoBehaviour
{
    [Header("Physics Settings")]
    [SerializeField] private float _baseThrust = 15f;
    [SerializeField] private float _tiltForce = 8f;
    [SerializeField] private float _rotationTorque = 5f;
    [SerializeField] private float _stabilizationStrength = 3f;
    [SerializeField] private float _maxTiltAngle = 45f;

    [Header("VR Controls (Bind in Inspector)")]
    [SerializeField] private InputActionAsset _inputActions;
    [SerializeField] private InputAction _leftStickAction;
    [SerializeField] private InputAction _rightStickAction;

    [Header("Drone Model Reference")]
    [SerializeField] private Transform _droneBody;
    [SerializeField] private Transform[] _rotorTransforms;

    private Vector2 _leftInput;
    private Vector2 _rightInput;
    private float _currentThrust;
    private bool _isStabilizationEnabled = true;
    private XROrigin _xrOrigin;
    private Rigidbody _rb;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _xrOrigin = FindObjectOfType<XROrigin>();

        if (_rb == null)
        {
            Debug.LogError("Rigidbody component is required on the drone object.");
            return;
        }
        //_inputActions.FindActionMap("XRI Left Locomotion")?.Disable();
        //_inputActions.FindActionMap("XRI Right Locomotion")?.Disable();
        SwithActionMap();
        //_leftStickAction = _inputActions.FindAction("Fly/LeftJoystick");
        //_rightStickAction = _inputActions.FindAction("Fly/RightJoystick");
        _rb.maxAngularVelocity = 5f;
        _currentThrust = _rb.mass * Physics.gravity.magnitude;
    }

    private void SwithActionMap()
    {
        foreach (var actionMap in _inputActions.actionMaps)
        {
            actionMap.Disable();
        }
        _inputActions.FindActionMap("Fly")?.Enable();
    }

    void Update()
    {
        //ReadControllerInput();
        var hor = Input.GetAxis("Horizontal");
        var vert = Input.GetAxis("Vertical");

        _leftInput = new Vector2(hor, vert);
        _rightInput = Vector2.zero;
        UpdateRotorVisuals();
    }

    void FixedUpdate()
    {
        ApplyThrust();
        ApplyTiltMovement();
        ApplyRotation();

        if (_isStabilizationEnabled)
        {
            ApplyStabilization();
        }

        ApplyTiltLimits();
    }


    private void ReadControllerInput()
    {


        _leftInput = _leftStickAction.ReadValue<Vector2>()== null ? Vector2.zero : _leftStickAction.ReadValue<Vector2>();
        _rightInput = _rightStickAction.ReadValue<Vector2>() == null ? Vector2.zero : _rightStickAction.ReadValue<Vector2>();
    }

    private void ApplyThrust()
    {
        float targetThrust = _baseThrust + _leftInput.y * _baseThrust * 0.5f;
        _currentThrust = Mathf.Lerp(_currentThrust, targetThrust, Time.fixedDeltaTime * 2f);

        Vector3 thrustVector = Vector3.up * _currentThrust;
        _rb.AddForce(thrustVector);
    }

    private void ApplyTiltMovement()
    {
        Vector3 tiltDirection = new Vector3(_rightInput.x, 0, _rightInput.y);

        if (tiltDirection.magnitude > 0.1f)
        {
            Vector3 tiltForce = new Vector3(tiltDirection.x * _tiltForce, 0, tiltDirection.z * _tiltForce);
            _rb.AddRelativeForce(tiltForce);
            ApplyVisualTilt(tiltDirection);
        }
        else
        {
            ApplyVisualTilt(Vector3.zero);
        }
    }

    private void ApplyRotation()
    {
        float rotationInput = _leftInput.x;
        if (Mathf.Abs(rotationInput) > 0.1f)
        {
            Vector3 rotationTorque = Vector3.up * rotationInput * _rotationTorque;
            _rb.AddTorque(rotationTorque);
        }
    }

    private void ApplyStabilization()
    {
        Vector3 currentAngularVelocity = _rb.angularVelocity;
        Vector3 stabilizationTorque = -currentAngularVelocity * _stabilizationStrength;

        float pitchStabilization = -GetPitchAngle() * _stabilizationStrength * 0.1f;
        float rollStabilization = -GetRollAngle() * _stabilizationStrength * 0.1f;

        stabilizationTorque.x += pitchStabilization;
        stabilizationTorque.z += rollStabilization;

        _rb.AddTorque(stabilizationTorque);
    }

    private void ApplyVisualTilt(Vector3 tiltDirection)
    {
        if (_droneBody == null) return;

        float targetRoll = -tiltDirection.x * _maxTiltAngle;
        float targetPitch = -tiltDirection.z * _maxTiltAngle;

        Quaternion targetRotation = Quaternion.Euler(targetPitch, _droneBody.eulerAngles.y, targetRoll);
        _droneBody.rotation = Quaternion.Lerp(_droneBody.rotation, targetRotation, Time.deltaTime * 4f);
    }

    private void ApplyTiltLimits()
    {
        if (Mathf.Abs(GetPitchAngle()) > _maxTiltAngle || Mathf.Abs(GetRollAngle()) > _maxTiltAngle)
        {
            Vector3 localVelocity = transform.InverseTransformDirection(_rb.linearVelocity);
            localVelocity.x *= 0.8f;
            localVelocity.z *= 0.8f;
            _rb.linearVelocity = transform.TransformDirection(localVelocity);
        }
    }

    private void UpdateRotorVisuals()
    {
        if (_rotorTransforms == null || _rotorTransforms.Length == 0) return;

        //float rotorSpeed = _currentThrust * 20f;
        float rotorSpeed = _currentThrust * 500; // todo Подогнать параметры
        foreach (Transform rotor in _rotorTransforms)
        {
            rotor.Rotate(0, rotorSpeed * Time.deltaTime, 0);
        }
    }

    private float GetPitchAngle()
    {
        return Vector3.SignedAngle(transform.up, Vector3.up, transform.right);
    }

    private float GetRollAngle()
    {
        return Vector3.SignedAngle(transform.up, Vector3.up, transform.forward);
    }

    //void OnEnable()
    //{
    //    _leftStickAction.EnableDirectAction();
    //    _rightStickAction.EnableDirectAction();
    //    _leftStickAction.
    //}

    //void OnDisable()
    //{
    //    _leftStickAction.DisableDirectAction();
    //    _rightStickAction.DisableDirectAction();
    //}
}
