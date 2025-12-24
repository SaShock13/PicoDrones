using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class AdvancedSurfaceMagneticAttraction : MonoBehaviour
{
    [Header("Magnetic Settings")]
    public float attractionRadius = 0.2f;
    public float snapDistance = 0.03f;
    public float rotationSpeed = 8f;
    public float positionLerpSpeed = 10f;

    [Header("Surface Detection")]
    public LayerMask surfaceLayerMask = -1;
    public string surfaceTag = "AttractableSurface";
    public bool useMultiRaycast = true;
    public int raysPerAxis = 3;

    [Header("Advanced Settings")]
    public bool maintainOffset = false;
    public Vector3 surfaceOffset = Vector3.zero;
    public bool alignToSurface = true;
    public bool useLocalUp = true;

    [Header("Visual Feedback")]
    public Material validSurfaceMaterial;
    public Material invalidSurfaceMaterial;

    private XRGrabInteractable grabInteractable;
    private Rigidbody rb;
    private bool isAttracted = false;
    private bool isInPlace = false;
    private bool isHovering = false;
    private Vector3 targetPosition;
    private Quaternion targetRotation;
    private Renderer surfaceRenderer;
    private Material originalSurfaceMaterial;

    private void Start()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();

        grabInteractable.hoverEntered.AddListener(OnHoverStarted);
        grabInteractable.hoverExited.AddListener(OnHoverEnded);
        grabInteractable.selectEntered.AddListener(OnGrabbed);
        grabInteractable.selectExited.AddListener(OnReleased);
    }

    private void Update()
    {
        if (isHovering && !isAttracted)
        {
            UpdateSurfaceDetection();
        }
    }

    private void FixedUpdate()
    {
        if (isAttracted && !isInPlace)
        {
            ApplyMagneticAttraction();
        }
    }

    private void UpdateSurfaceDetection()
    {
        SurfaceDetectionResult result = DetectBestSurface();

        if (result.found)
        {
            ShowSurfacePreview(result);

            if (result.distance < snapDistance)
            {
                StartAttraction(result);
            }
        }
        else
        {
            HideSurfacePreview();
        }
    }

    private SurfaceDetectionResult DetectBestSurface()
    {
        SurfaceDetectionResult bestResult = new SurfaceDetectionResult();

        if (useMultiRaycast)
        {
            bestResult = MultiRaycastDetection();
        }
        else
        {
            bestResult = SingleRaycastDetection();
        }

        return bestResult;
    }

    private SurfaceDetectionResult MultiRaycastDetection()
    {
        SurfaceDetectionResult bestResult = new SurfaceDetectionResult();
        float bestScore = float.MaxValue;

        // Генерируем несколько лучей вокруг объекта
        for (int x = -raysPerAxis; x <= raysPerAxis; x++)
        {
            for (int y = -raysPerAxis; y <= raysPerAxis; y++)
            {
                for (int z = -raysPerAxis; z <= raysPerAxis; z++)
                {
                    if (x == 0 && y == 0 && z == 0) continue;

                    Vector3 direction = new Vector3(x, y, z).normalized;
                    SurfaceDetectionResult result = CastDetectionRay(direction);

                    if (result.found)
                    {
                        float score = CalculateSurfaceScore(result);
                        if (score < bestScore)
                        {
                            bestScore = score;
                            bestResult = result;
                        }
                    }
                }
            }
        }

        return bestResult;
    }

    private SurfaceDetectionResult SingleRaycastDetection()
    {
        // Основной луч вниз (самый частый случай)
        SurfaceDetectionResult downResult = CastDetectionRay(-transform.up);
        if (downResult.found) return downResult;

        // Дополнительные лучи в другие направления
        Vector3[] fallbackDirections = {
            transform.forward, -transform.forward,
            transform.right, -transform.right,
            Vector3.down
        };

        foreach (Vector3 direction in fallbackDirections)
        {
            SurfaceDetectionResult result = CastDetectionRay(direction);
            if (result.found) return result;
        }

        return new SurfaceDetectionResult();
    }

    private SurfaceDetectionResult CastDetectionRay(Vector3 direction)
    {
        SurfaceDetectionResult result = new SurfaceDetectionResult();

        RaycastHit hit;
        if (Physics.Raycast(transform.position, direction, out hit, attractionRadius, surfaceLayerMask))
        {
            if (string.IsNullOrEmpty(surfaceTag) || hit.collider.CompareTag(surfaceTag))
            {
                result.found = true;
                result.hitPoint = hit.point;
                result.hitNormal = hit.normal;
                result.distance = hit.distance;
                result.surfaceTransform = hit.transform;
                result.surfaceCollider = hit.collider;
            }
        }

        return result;
    }

    private float CalculateSurfaceScore(SurfaceDetectionResult result)
    {
        // Чем меньше расстояние и чем лучше выравнивание - тем лучше
        float distanceScore = result.distance;
        float alignmentScore = Vector3.Angle(transform.up, result.hitNormal);

        return distanceScore + alignmentScore * 0.01f;
    }

    private void ShowSurfacePreview(SurfaceDetectionResult result)
    {
        // Визуальная обратная связь - можно подсветить поверхность
        //if (validSurfaceMaterial != null && result.surfaceRenderer != null)
        //{
        //    if (surfaceRenderer != result.surfaceRenderer)
        //    {
        //        // Сохраняем оригинальный материал и применяем preview
        //        if (surfaceRenderer != null)
        //        {
        //            surfaceRenderer.material = originalSurfaceMaterial;
        //        }

        //        surfaceRenderer = result.surfaceRenderer;
        //        originalSurfaceMaterial = surfaceRenderer.material;
        //        surfaceRenderer.material = validSurfaceMaterial;
        //    }
        //}

        //// Debug визуализация
        //Debug.DrawRay(result.hitPoint, result.hitNormal * 0.1f, Color.green, 0.1f);
        //Debug.DrawLine(transform.position, result.hitPoint, Color.yellow, 0.1f);
    }

    private void HideSurfacePreview()
    {
        //if (surfaceRenderer != null && originalSurfaceMaterial != null)
        //{
        //    surfaceRenderer.material = originalSurfaceMaterial;
        //    surfaceRenderer = null;
        //}
    }

    private void StartAttraction(SurfaceDetectionResult result)
    {
        isAttracted = true;

        // Вычисляем целевую позицию с учетом offset
        targetPosition = result.hitPoint;
        if (maintainOffset)
        {
            targetPosition += surfaceOffset;
        }

        // Вычисляем целевую ориентацию
        if (alignToSurface)
        {
            if (useLocalUp)
            {
                targetRotation = Quaternion.FromToRotation(transform.up, result.hitNormal) * transform.rotation;
            }
            else
            {
                targetRotation = Quaternion.LookRotation(result.hitNormal);
            }
        }
        else
        {
            targetRotation = transform.rotation;
        }

        // Настраиваем физику
        if (rb)
        {
            rb.isKinematic = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        HideSurfacePreview();
    }

    private void ApplyMagneticAttraction()
    {
        // Плавное перемещение
        transform.position = Vector3.Lerp(transform.position, targetPosition,
            positionLerpSpeed * Time.fixedDeltaTime);

        // Плавный поворот
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation,
            rotationSpeed * Time.fixedDeltaTime);

        // Проверяем завершение
        if (IsAttractionComplete())
        {
            OnAttractionComplete();
        }
    }

    private bool IsAttractionComplete()
    {
        float positionDiff = Vector3.Distance(transform.position, targetPosition);
        float rotationDiff = Quaternion.Angle(transform.rotation, targetRotation);

        return positionDiff < 0.001f && rotationDiff < 0.5f;
    }

    private void OnAttractionComplete()
    {
        isAttracted = false;
        isInPlace = true;
        //Debug.Log("Surface attraction completed");
    }

    private void OnHoverStarted(HoverEnterEventArgs args)
    {
        isHovering = true;
    }

    private void OnHoverEnded(HoverExitEventArgs args)
    {
        isHovering = false;
        HideSurfacePreview();
    }

    private void OnGrabbed(SelectEnterEventArgs args)
    {
        isAttracted = false;
        isHovering = false;
        isInPlace = false;

        if (rb)
        {
            rb.isKinematic = false;
        }

        HideSurfacePreview();
    }

    private void OnReleased(SelectExitEventArgs args)
    {
        isHovering = true;
        
        // Немедленно ищем поверхность для притяжения
        SurfaceDetectionResult result = DetectBestSurface();
        if (result.found && result.distance < attractionRadius)
        {
            StartAttraction(result);
        }
    }

    private void OnDestroy()
    {
        HideSurfacePreview();
    }

    [System.Serializable]
    public struct SurfaceDetectionResult
    {
        public bool found;
        public Vector3 hitPoint;
        public Vector3 hitNormal;
        public float distance;
        public Transform surfaceTransform;
        public Collider surfaceCollider;

        public Renderer surfaceRenderer
        {
            get
            {
                if (surfaceCollider != null)
                    return surfaceCollider.GetComponent<Renderer>();
                return null;
            }
        }
    }
}