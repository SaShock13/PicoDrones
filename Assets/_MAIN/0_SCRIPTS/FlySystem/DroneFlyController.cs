using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class DroneFlyController : MonoBehaviour
{
    //[SerializeField] private float tiltVelocity = 2f;
    //[SerializeField] private float thrustVelocity = 5f;
    //[Header("Physics Settings")]
    //[SerializeField] private float _baseThrust = 15f;
    //[SerializeField,UnityEngine.Range(0.1f,2)] private float thrustForceCoeff = 0.5f;
    //[SerializeField] private float _tiltForce = 8f;
    //[SerializeField] private float _rotationTorque = 5f;
    //[SerializeField] private float _stabilizationStrength = 3f;
    //[SerializeField] private float _maxTiltAngle = 45f;


    public TMP_Text rotationText ;  // todo Временная тема. Убрать потом
    public TMP_Text rotationText2 ;

    private bool isFirstApply = true;




    private float _currentBaseThrust;

    private AudioSource _engineSound;


    [SerializeField] private FlySettingsSO flySettings;

    [Header("VR Controls (Bind in Inspector)")]
    [SerializeField] private InputActionAsset _inputActions;
    //[SerializeField] private InputAction _leftStickAction;
    //[SerializeField] private InputAction _rightStickAction;

    [Header("Drone Model Reference")]
    [SerializeField] private Transform _droneBody;
    public List<Transform> _rotorTransforms = new();

    [Header("Floating Settings")]
    [SerializeField] private float _floatFrequency = 2f;    // Частота колебаний по Y
    [SerializeField] private float _floatAmplitude = 0.2f;  // Амплитуда колебаний по Y

    private float _floatTimer;


    private Vector2 _leftInput;
    private Vector2 _rightInput;
    private float _currentThrust;
    public bool _isStabilizationEnabled = false;
    //private XROrigin _xrOrigin;
    private Rigidbody _rb;
    [SerializeField] float _currentGravity = 20f;



    float rU, rD, rR, rL; // настройки для управления клавиатурой
    [SerializeField] private float _acceleration = 2f;
    [SerializeField] private float _deceleration = 3f;
    [SerializeField] private float _maxValue = 1f;
    private float _currentVertical;
    private float _currentHorizontal;
    private float targetVertical = 0f;
    private float targetHorizontal = 0f;

    InputAction tiltAction;
    InputAction leftStickAction;
    InputAction ignitionAction;
    public bool isIgnited = true;

    private float maxEngineVolume = 1f;

    private SeamlessFX _seamlessFX;

    private void OnEnable()
    {
        ignitionAction.performed += IgnitionPerformed;
    }

    

    private void OnDisable()
    {
        ignitionAction.performed -= IgnitionPerformed;
        
    }
    private void IgnitionPerformed(InputAction.CallbackContext context)
    {

        //Debug.Log($"Ignition Performed {this}");
        isIgnited = !isIgnited;
        if (isIgnited) 
        {
            _seamlessFX.Volume = maxEngineVolume;
            //_engineSound.volume = maxEngineVolume; 
        }
        else 
        {
            _seamlessFX.Volume = 0f;
            //_engineSound.volume = 0f; 
        }
        if (!isIgnited)
        {
            _currentBaseThrust = 0f;
        }
        else _currentBaseThrust = flySettings._baseThrust;
    }
    private void Awake()
    {
        tiltAction = _inputActions.FindAction("Tilt");
        leftStickAction = _inputActions.FindAction("LeftStick");
        ignitionAction = _inputActions.FindAction("Ignition");
        _seamlessFX = GetComponentInChildren<SeamlessFX>();
        isFirstApply = true;


    }

    void Start()
    {
        _rb = GetComponentInParent<Rigidbody>();
        _currentBaseThrust = flySettings._baseThrust;
        //_xrOrigin = FindObjectOfType<XROrigin>();
        //_rotorTransforms = new List<Transform>();

        if (_rb == null)
        {
           _rb = transform.root.gameObject.AddComponent<Rigidbody>();
        }
        if (_rb == null)
        {
            //Debug.LogError("Rigidbody component is required on the drone object.");
            return;
        }
        //_inputActions.FindActionMap("XRI Left Locomotion")?.Disable();
        //_inputActions.FindActionMap("XRI Right Locomotion")?.Disable();
        //SwithActionMap();
        //_leftStickAction = _inputActions.FindAction("Move");
        //_rightStickAction = null;
        //_rightStickAction = _inputActions.FindAction("Look");
        _rb.maxAngularVelocity = 5f;
        _currentGravity = Physics.gravity.magnitude * _rb.mass;
        _seamlessFX.Volume *= transform.parent.localScale.x;
        //_engineSound.volume *= transform.parent.localScale.x;  // размер имеет значение(влияет на громкость шума от моторов)
        maxEngineVolume = _seamlessFX.Volume;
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
        if (isIgnited)
        {
            ReadControllerInput();
            UpdateRotorVisuals();
        } 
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

        //ApplyTiltLimits();
    }


    private void ReadControllerInput()
    {


        _rightInput = tiltAction.ReadValue<Vector2>()== null ? Vector2.zero : tiltAction.ReadValue<Vector2>();
        _rightInput.x *= -1;
        //_leftInput = tiltAction.ReadValue<Vector2>();

        _leftInput = leftStickAction.ReadValue<Vector2>();


        //var vert = Input.GetAxis("Vertical");
        //var hor = Input.GetAxis("Horizontal");
        //_leftInput = new Vector2(hor, vert);

        rU = Input.GetKey(KeyCode.I) ? 1 : 0;
        rD = Input.GetKey(KeyCode.K) ? -1 : 0;
        rR = Input.GetKey(KeyCode.L) ? -1 : 0;
        rL = Input.GetKey(KeyCode.J) ? 1 : 0;
        targetVertical = rU + rD;
        targetHorizontal = rL + rR;
        //if (Input.GetKey(KeyCode.I)) targetVertical = 1f;
        //if (Input.GetKey(KeyCode.K)) targetVertical = -1f;
        //if (Input.GetKey(KeyCode.J)) targetHorizontal = 1f;
        //if (Input.GetKey(KeyCode.L)) targetHorizontal = -1f;

        _currentVertical = Mathf.MoveTowards(_currentVertical, targetVertical,
            (targetVertical != 0f ? _acceleration : _deceleration) * Time.deltaTime);
        _currentHorizontal = Mathf.MoveTowards(_currentHorizontal, targetHorizontal,
            (targetHorizontal != 0f ? _acceleration : _deceleration) * Time.deltaTime);

        //_rightInput = new Vector2(_currentHorizontal, _currentVertical);
        

        //Debug.Log($"_leftStickAction {_leftStickAction.ReadValue<Vector2>()}");
        //Debug.Log($"_leftInput {_leftInput}");
        //_rightInput = _rightStickAction.ReadValue<Vector2>() == null ? Vector2.zero : _rightStickAction.ReadValue<Vector2>();
        //_rightInput = new Vector2(rL+rR, rU + rD);
    }



    
    private void ApplyThrust()
    {
        //Vector3 thrustVector = Vector3.zero;
        //if (isIgnited)
        //{
        //    float targetThrust = _leftInput.y * thrustForceCoeff * _baseThrust * 0.5f + _currentGravity;
        //    _currentThrust = Mathf.Lerp(_currentThrust, targetThrust, Time.fixedDeltaTime * thrustVelocity);

        //    // Добавляем колебания по времени
        //    _floatTimer += Time.fixedDeltaTime * _floatFrequency;
        //    float floatOffset = Mathf.Sin(_floatTimer) * _floatAmplitude;

        //    thrustVector = transform.up * (_currentThrust + floatOffset);

        //}
        //else thrustVector = transform.up * _currentGravity;
        ////Debug.Log($"thrustVector {thrustVector}, floatOffset: {floatOffset}");

        //_rb.AddForce(thrustVector );



        Vector3 thrustVector = Vector3.zero;

        if (isIgnited)
        {
            float targetThrust = _leftInput.y * flySettings.thrustForceCoeff * _currentBaseThrust * 0.5f + _currentGravity;
            _currentThrust = Mathf.Lerp(_currentThrust, targetThrust, Time.fixedDeltaTime * flySettings.thrustVelocity);

            _floatTimer += Time.fixedDeltaTime * _floatFrequency;
            float floatOffset = Mathf.Sin(_floatTimer) * _floatAmplitude;

            thrustVector = transform.up * (_currentThrust + floatOffset);
        }
        else
        {
            // ПРОСТАЯ ВЕРСИЯ - УСИЛЕННАЯ ГРАВИТАЦИЯ
            float gravityMultiplier = 2f; // Усиливаем гравитацию в 2 раза
            thrustVector = Vector3.down * _currentGravity * gravityMultiplier;

            // Дополнительное замедление когда близко к земле
            if (IsNearGround())
            {
                thrustVector *= 1.5f; // Еще сильнее притягиваем к земле
            }
        }

        _rb.AddForce(thrustVector);
    }

    [Header("Ground Attraction Settings")]
    [SerializeField] private LayerMask groundLayerMask = 1; // Слой земли
    [SerializeField] private float groundAttractionForce = 5f;
    [SerializeField] private float maxGroundAttractionDistance = 10f;

    private bool IsNearGround()
    {
        // Простая проверка расстояния до земли
        return Physics.Raycast(transform.position, Vector3.down, 5f, groundLayerMask);
    }

    private void ApplyTiltMovement()
    {
        Vector3 tiltDirection = new Vector3(_rightInput.x, 0, _rightInput.y);


        //Debug.Log($"tiltDirection {tiltDirection}");
        //Debug.Log($"_rightInput {_rightInput}");
        if (tiltDirection.magnitude > 0.1f)
        {
            Vector3 tiltForce = new Vector3(tiltDirection.x * flySettings._tiltForce, 0, tiltDirection.z * flySettings._tiltForce);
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
        //rotationText.text = rotationInput.ToString();
        if (Mathf.Abs(rotationInput) > 0.1f)
        {

            Vector3 rotationTorque = Vector3.up * rotationInput * flySettings._rotationTorque;
            //rotationText2.text = flySettings._rotationTorque.ToString();
            _rb.AddTorque(rotationTorque);
        }
    }

    private void ApplyStabilization()
    {       
        // Просто демпфируем угловую скорость без стабилизации ориентации
        Vector3 localAngularVelocity = transform.InverseTransformDirection(_rb.angularVelocity);
        Vector3 dampingTorque = -localAngularVelocity * flySettings._stabilizationStrength;

        _rb.AddRelativeTorque(dampingTorque);
    }

    private void ApplyVisualTilt(Vector3 tiltDirection)
    {
        if (_droneBody == null) return;

        float targetRoll = -tiltDirection.x * flySettings._maxTiltAngle;
        float targetPitch = -tiltDirection.z * flySettings._maxTiltAngle;

        Quaternion targetRotation = Quaternion.Euler(targetPitch, _droneBody.eulerAngles.y, targetRoll);
        _droneBody.rotation = Quaternion.Lerp(_droneBody.rotation, targetRotation, Time.deltaTime * flySettings.tiltVelocity);
    }

    private void ApplyTiltLimits()
    {
        if (Mathf.Abs(GetPitchAngle()) > flySettings._maxTiltAngle || Mathf.Abs(GetRollAngle()) > flySettings._maxTiltAngle)
        {
            Vector3 localVelocity = transform.InverseTransformDirection(_rb.linearVelocity);
            localVelocity.x *= 0.8f;
            localVelocity.z *= 0.8f;
            _rb.linearVelocity = transform.TransformDirection(localVelocity);
        }
    }

    private void UpdateRotorVisuals()
    {
        if (!isIgnited || _rotorTransforms == null || _rotorTransforms.Count == 0) return;

        // Простая линейная зависимость от тяги
        float rotorSpeed = _currentThrust * 300f;

        foreach (Transform rotor in _rotorTransforms)
        {
            // локальное вращение
            Vector3 localRotation = rotor.localEulerAngles;
            localRotation.y += rotorSpeed * Time.deltaTime;
            rotor.localEulerAngles = localRotation;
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

    public void SetRotorTransforms(List<Transform> rotorTransforms)
    {
        _rotorTransforms.Clear();
        //Debug.Log($"rotorTransforms Count{rotorTransforms.Count}");
        foreach (var rotor in rotorTransforms)
        {
            _rotorTransforms.Add(rotor);
        }
    }

    public void SetBodytransform(Transform bodyTransform)
    {
        _droneBody = bodyTransform;
    }
    public void ApplyCoeffToRotationTorque(float coeff) // todo Идемпотентность нужна
    {
            //rotationText.text = coeff.ToString();
            flySettings._rotationTorque *= coeff; // todo Поменять принцип, скейл вроде слишком маленький
           // rotationText2.text = flySettings._rotationTorque.ToString();
        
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
