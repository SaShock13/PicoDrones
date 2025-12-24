using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;

public class MoveVignette : MonoBehaviour
{
    [Header("Vignette Settings")]
    [SerializeField] VolumeProfile volumeProfile;
    [SerializeField] CanvasGroup canvasGroup;

    [SerializeField] float minIntensity = 1f;
    [SerializeField] float maxIntensity = 0f;
    [SerializeField] float speedForMax = 2f; // скорость, при которой виньетка достигает max

    [SerializeField] private Transform playerTransform;
    [SerializeField] private float stopThreshold = 0.05f;
    [SerializeField] private float smoothTime = 0.3f;
    private Vector3 lastPosition;
    private float currentSpeed;
    private float speedVelocity;

    private Vignette vignette;
    private CharacterController controller; // может быть и другой компонент движения

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        lastPosition = controller.transform.position;
        // Ищем Vignette внутри VolumeProfile
        //if (!volumeProfile.TryGet<Vignette>(out vignette))
        //{
        //    Debug.LogError("Vignette override не найден в указанном VolumeProfile!");
        //}
    }

    void Update()
    {
        //if (vignette == null) return;

        // Получаем текущую скорость
        float speed = controller.velocity.magnitude;
        // Расчет скорости по изменению позиции
        Vector3 currentPosition = controller.transform.position;
        float rawSpeed = Vector3.Distance(currentPosition, lastPosition) / Time.deltaTime;
        lastPosition = currentPosition;

        // Сглаживание скорости
        currentSpeed = Mathf.SmoothDamp(currentSpeed, rawSpeed, ref speedVelocity, smoothTime);

        // Порог остановки
        if (currentSpeed < stopThreshold)
            currentSpeed = 0f;

        //Debug.Log($"Position Speed: {currentSpeed:F2}");

        //Debug.Log($"speed {speed}");
        // Нормализуем в диапазон [0,1]
        float t = Mathf.Clamp01(currentSpeed / speedForMax);
        // Интерполируем интенсивность
        float intensity = Mathf.Lerp(minIntensity, maxIntensity, t);

        //Debug.Log($"intensity {intensity}");
        canvasGroup.alpha = intensity;

        //vignette.intensity.value = intensity;
    }
}
