using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectCarousel : MonoBehaviour
{
    [Header("Настройки карусели")]
    public List<GameObject> defaultObjects = new List<GameObject>();
    List<GameObject> currentObjects = new List<GameObject>();
    public int maxVisibleObjects = 3;
    public float radius = 5f;
    public float rotationSpeed = 2f;
    public float frontScaleMultiplier = 1.5f;

    [Header("Направление передней части")]
    public bool useTransformForward = true;
    public Transform frontDirectionReference;

    private int currentIndex = 0;
    private float targetRotation = 0f;
    private float currentRotation = 0f;
    private Transform carouselCenter;
    private Vector3 frontDirection = Vector3.forward;

    void Start()
    {
        InitializeCarousel();
        FillCorousel();
        ArrangeObjects();
    }

    public void FillCorousel(List<GameObject> newObjects = null)
    {
        currentObjects.Clear();
        if (newObjects == null)
        {
            foreach (var obj in defaultObjects)
            {
                currentObjects.Add(obj);
            }
        }
        else
        {
            foreach (var obj in newObjects)
            {
                currentObjects.Add(obj);
            }
        }
        
    }

    void InitializeCarousel()
    {
        if (useTransformForward)
        {
            frontDirection = transform.forward;
        }

        if (carouselCenter == null)
        {
            GameObject centerObj = new GameObject("CarouselCenter");
            carouselCenter = centerObj.transform;
            carouselCenter.SetParent(transform);
        }

        // Центр карусели в позиции объекта и с его поворотом
        carouselCenter.position = transform.position;
        carouselCenter.rotation = transform.rotation;
        carouselCenter.localScale = transform.localScale;
    }

    void Update()
    {
        HandleInput();
        UpdateRotation();
        UpdateCarouselTransform();
        UpdateScales();
    }

    void UpdateCarouselTransform()
    {
        if (carouselCenter != null)
        {
            // Карусель следует за позицией и поворотом объекта
            carouselCenter.position = transform.position;
            carouselCenter.rotation = transform.rotation;
            carouselCenter.localScale = transform.localScale;
        }
    }

    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            RotateCarousel(-1);
        }
        else if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            RotateCarousel(1);
        }

        for (int i = 0; i < 10; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                int targetIndex = Mathf.Clamp(i, 0, currentObjects.Count - 1);
                SetCarouselIndex(targetIndex);
            }
        }

        
    }

    public void RotateFrontDirection(float yAngle)
    {
        Quaternion rotation = Quaternion.Euler(0, yAngle, 0);
        frontDirection = rotation * frontDirection;

        if (useTransformForward)
        {
            // Сохраняем текущий наклон, меняем только направление по Y
            Vector3 currentEuler = transform.eulerAngles;
            transform.rotation = Quaternion.LookRotation(frontDirection);
            transform.eulerAngles = new Vector3(currentEuler.x, transform.eulerAngles.y, currentEuler.z);
        }
    }

    void ResetFrontDirection()
    {
        if (useTransformForward)
        {
            frontDirection = transform.forward;
        }
        else
        {
            frontDirection = Vector3.forward;
        }
    }

    public void RotateCarousel(int direction)
    {
        currentIndex = (currentIndex + direction + currentObjects.Count) % currentObjects.Count;
        targetRotation = (float)currentIndex / currentObjects.Count * 360f;
    }

    void SetCarouselIndex(int index)
    {
        currentIndex = index;
        targetRotation = (float)currentIndex / currentObjects.Count * 360f;
    }

    void UpdateRotation()
    {
        currentRotation = Mathf.LerpAngle(currentRotation, targetRotation, Time.deltaTime * rotationSpeed);
    }

    void UpdateScales()
    {
        Vector3 worldFrontDirection = GetWorldFrontDirection();

        for (int i = 0; i < currentObjects.Count; i++)
        {
            Vector3 objectLocalPos = GetObjectLocalPosition(i);
            Vector3 worldPos = carouselCenter.TransformPoint(objectLocalPos);
            Vector3 toObject = (worldPos - carouselCenter.position).normalized;

            float angle = Vector3.Angle(worldFrontDirection, toObject);
            float visibleAngle = 180f / maxVisibleObjects;
            float frontFactor = 1f - Mathf.Clamp01(angle / visibleAngle);

            //float scale = Mathf.Lerp(1f, frontScaleMultiplier, frontFactor);
            //allObjects[i].transform.localScale = Vector3.one * scale;

            //bool shouldBeVisible = frontFactor > 0.1f;
            //if (allObjects[i].activeSelf != shouldBeVisible)
            //{
            //    allObjects[i].SetActive(shouldBeVisible);
            //}

            //if (shouldBeVisible)
            //{
            //    allObjects[i].transform.position = worldPos;
            //    // Объекты смотрят в направлении передней части с учетом наклона
            //    allObjects[i].transform.rotation = Quaternion.LookRotation(worldFrontDirection);
            //}
            currentObjects[i].transform.position = worldPos;
            // Объекты смотрят в направлении передней части с учетом наклона
            currentObjects[i].transform.rotation = Quaternion.LookRotation(worldFrontDirection);
        }
    }

    Vector3 GetWorldFrontDirection()
    {
        if (frontDirectionReference != null)
        {
            return frontDirectionReference.forward;
        }

        if (useTransformForward)
        {
            return transform.forward;
        }

        return carouselCenter.TransformDirection(frontDirection);
    }

    Vector3 GetObjectLocalPosition(int index)
    {
        float angleStep = 360f / currentObjects.Count;
        float objectAngle = (index * angleStep + currentRotation) * Mathf.Deg2Rad;

        // Создаем позицию в локальном пространстве карусели
        Vector3 localPos = new Vector3(
            Mathf.Cos(objectAngle) * radius,
            0,
            Mathf.Sin(objectAngle) * radius
        );

        return localPos;
    }

    void ArrangeObjects()
    {
        for (int i = 0; i < currentObjects.Count; i++)
        {
            Vector3 localPos = GetObjectLocalPosition(i);
            currentObjects[i].transform.position = carouselCenter.TransformPoint(localPos);
            currentObjects[i].transform.rotation = Quaternion.LookRotation(GetWorldFrontDirection());
        }
    }

    // Методы для внешнего управления
    public void SetCarouselPosition(Vector3 newPosition)
    {
        transform.position = newPosition;
    }

    public void SetCarouselRotation(Quaternion newRotation)
    {
        transform.rotation = newRotation;
        if (useTransformForward)
        {
            frontDirection = transform.forward;
        }
    }

    public void SetFrontDirection(Vector3 direction)
    {
        frontDirection = direction.normalized;
        if (useTransformForward)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    public GameObject GetFrontObject()
    {
        Vector3 worldFrontDirection = GetWorldFrontDirection();
        int frontIndex = 0;
        float minAngle = float.MaxValue;

        for (int i = 0; i < currentObjects.Count; i++)
        {
            Vector3 objectLocalPos = GetObjectLocalPosition(i);
            Vector3 worldPos = carouselCenter.TransformPoint(objectLocalPos);
            Vector3 toObject = (worldPos - carouselCenter.position).normalized;
            float angle = Vector3.Angle(worldFrontDirection, toObject);

            if (angle < minAngle)
            {
                minAngle = angle;
                frontIndex = i;
            }
        }

        return currentObjects[frontIndex];
    }

    void OnDrawGizmos()
    {
        if (carouselCenter != null)
        {
            // Рисуем круг карусели с учетом наклона
            DrawCarouselCircle();

            // Направление передней части
            Gizmos.color = Color.green;
            Vector3 direction = GetWorldFrontDirection() * (radius + 1f);
            Gizmos.DrawRay(carouselCenter.position, direction);

            // Позиция объекта
            Gizmos.color = Color.blue;
            Gizmos.DrawWireCube(transform.position, Vector3.one * 0.3f);
        }
        else
        {
            // Предварительная визуализация
            Gizmos.color = Color.red;
            DrawCircle(transform.position, transform.rotation, radius);

            Gizmos.color = Color.green;
            Vector3 direction = (useTransformForward ? transform.forward : Vector3.forward) * (radius + 1f);
            Gizmos.DrawRay(transform.position, direction);
        }
    }

    void DrawCarouselCircle()
    {
        DrawCircle(carouselCenter.position, carouselCenter.rotation, radius);
    }

    void DrawCircle(Vector3 center, Quaternion rotation, float radius)
    {
        int segments = 36;
        float angleStep = 360f / segments;
        Vector3 prevPoint = center + rotation * new Vector3(Mathf.Cos(0) * radius, 0, Mathf.Sin(0) * radius);

        for (int i = 1; i <= segments; i++)
        {
            float angle = i * angleStep * Mathf.Deg2Rad;
            Vector3 point = center + rotation * new Vector3(Mathf.Cos(angle) * radius, 0, Mathf.Sin(angle) * radius);
            Gizmos.DrawLine(prevPoint, point);
            prevPoint = point;
        }
    }

    void OnDestroy()
    {
        if (carouselCenter != null)
        {
            if (Application.isPlaying)
            {
                Destroy(carouselCenter.gameObject);
            }
            else
            {
                DestroyImmediate(carouselCenter.gameObject);
            }
        }
    }
}