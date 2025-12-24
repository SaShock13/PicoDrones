using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class MeshAttachmentPointGenerator : MonoBehaviour // НЕ ОЧЕНЬ, ТОЧКИ НЕ РАВНОМЕРНО РАМПОЛАГАЮТСЯ. СОКЕТЫ НАКЛАДЫВАЮТСЯ НА ДРУГ ДРУГА
{
    [Header("Mesh Settings")]
    public MeshFilter meshFilter;
    public bool generateOnStart = true;
    public float pointSpacing = 0.1f;
    public float maxDistanceFromSurface = 0.05f;

    [Header("Point Settings")]
    public bool showGizmos = true;
    [SerializeField] GameObject socketPrefab;
    [SerializeField] bool autoDisableNearbySockets = true;
    [SerializeField] float socketDisableRadius = 0.05f;

    private List<XRSocketInteractor> generatedPoints = new List<XRSocketInteractor>();
    private List<GameObject> generatedPointObjs = new List<GameObject>();

    private void Start()
    {
        if (generateOnStart)
        {
            GeneratePointsFromMesh();
        }
    }

    public void GeneratePointsFromMesh()
    {
        if (meshFilter == null)
            meshFilter = GetComponent<MeshFilter>();

        if (meshFilter == null || meshFilter.mesh == null)
        {
            Debug.LogError("No mesh found for point generation!");
            return;
        }

        ClearExistingPoints();

        Mesh mesh = meshFilter.mesh;
        Bounds bounds = mesh.bounds;

        // Создаем точки по сетке в пределах bounds меша
        int pointsCount = 0;
        for (float x = bounds.min.x; x <= bounds.max.x; x += pointSpacing)
        {
            for (float y = bounds.min.y; y <= bounds.max.y; y += pointSpacing)
            {
                for (float z = bounds.min.z; z <= bounds.max.z; z += pointSpacing)
                {
                    Vector3 localPoint = new Vector3(x, y, z);

                    // Проверяем, находится ли точка близко к поверхности меша
                    if (IsPointOnMeshSurface(localPoint, maxDistanceFromSurface))
                    {
                        // Получаем ТОЧНУЮ позицию на поверхности
                        Vector3 surfacePoint = GetExactSurfacePoint(localPoint);
                        Vector3 normal = GetSurfaceNormal(surfacePoint);
                        CreateAttachmentPoint(surfacePoint, normal);
                        pointsCount++;
                    }
                }
            }
        }

        // Отключаем соседние сокеты чтобы избежать множественного подсвечивания
        if (autoDisableNearbySockets)
        {
            DisableOverlappingSockets();
        }

        //Debug.Log($"Generated {pointsCount} attachment points from mesh with spacing {pointSpacing}");
    }

    private Vector3 GetExactSurfacePoint(Vector3 localPoint)
    {
        Vector3 worldPoint = transform.TransformPoint(localPoint);

        // Используем рейкаст чтобы найти точную позицию на поверхности
        Ray ray = new Ray(worldPoint + transform.up * 0.2f, -transform.up);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 0.3f) && hit.collider.gameObject == gameObject)
        {
            return hit.point;
        }

        // Fallback: используем оригинальную точку
        return worldPoint;
    }

    private void CreateAttachmentPoint(Vector3 position, Vector3 normal)
    {
        GameObject pointObj = Instantiate(socketPrefab);
        pointObj.name = $"MeshPoint_{generatedPointObjs.Count}";
        pointObj.transform.SetParent(transform);

        // Точное позиционирование на поверхности
        pointObj.transform.position = position;

        // Правильная ориентация: Y-ось вдоль нормали поверхности
        pointObj.transform.rotation = Quaternion.FromToRotation(Vector3.up, normal);

        // Настраиваем сокет
        XRSocketInteractor socket = pointObj.GetComponent<XRSocketInteractor>();
        if (socket != null)
        {
            // Подписываемся на события сокета
            socket.selectEntered.AddListener((args) => OnSocketFilled(socket));
            socket.selectExited.AddListener((args) => OnSocketEmptied(socket));

            generatedPoints.Add(socket);
        }

        generatedPointObjs.Add(pointObj);
    }

    // Отключаем соседние сокеты чтобы избежать множественного подсвечивания
    private void DisableOverlappingSockets()
    {
        for (int i = 0; i < generatedPoints.Count; i++)
        {
            if (generatedPoints[i] == null) continue;

            for (int j = i + 1; j < generatedPoints.Count; j++)
            {
                if (generatedPoints[j] == null) continue;

                float distance = Vector3.Distance(
                    generatedPoints[i].transform.position,
                    generatedPoints[j].transform.position
                );

                if (distance < socketDisableRadius)
                {
                    // Отключаем один из соседних сокетов
                    generatedPoints[j].socketActive = false;
                    // Можно также скрыть визуально
                    generatedPointObjs[j].SetActive(false);
                }
            }
        }
    }

    // Сокет заполнен - отключаем соседние сокеты
    private void OnSocketFilled(XRSocketInteractor filledSocket)
    {
        if (!autoDisableNearbySockets) return;

        foreach (var socket in generatedPoints)
        {
            if (socket != null && socket != filledSocket)
            {
                float distance = Vector3.Distance(
                    socket.transform.position,
                    filledSocket.transform.position
                );

                if (distance < socketDisableRadius * 1.5f) // Немного больший радиус
                {
                    socket.socketActive = false;
                }
            }
        }
    }

    // Сокет освободился - включаем соседние сокеты обратно
    private void OnSocketEmptied(XRSocketInteractor emptiedSocket)
    {
        if (!autoDisableNearbySockets) return;

        foreach (var socket in generatedPoints)
        {
            if (socket != null && socket != emptiedSocket)
            {
                // Проверяем нет ли других заполненных сокетов рядом
                bool hasNearbyFilledSocket = false;
                foreach (var otherSocket in generatedPoints)
                {
                    if (otherSocket != null && otherSocket != socket &&
                        otherSocket.hasSelection)
                    {
                        float distance = Vector3.Distance(
                            socket.transform.position,
                            otherSocket.transform.position
                        );

                        if (distance < socketDisableRadius * 1.5f)
                        {
                            hasNearbyFilledSocket = true;
                            break;
                        }
                    }
                }

                if (!hasNearbyFilledSocket)
                {
                    socket.socketActive = true;
                    if (socket.transform.parent.gameObject != null)
                    {
                        socket.transform.parent.gameObject.SetActive(true);
                    }
                }
            }
        }
    }

    public void ClearExistingPoints()
    {
        foreach (var point in generatedPointObjs)
        {
            if (point != null)
                DestroyImmediate(point);
        }
        generatedPointObjs.Clear();
        generatedPoints.Clear();
    }

    private bool IsPointOnMeshSurface(Vector3 localPoint, float maxDistance)
    {
        Vector3 worldPoint = transform.TransformPoint(localPoint);
        Collider meshCollider = GetComponent<Collider>();
        if (meshCollider == null) return false;

        // Более простой и точный метод с рейкастом
        Ray ray = new Ray(worldPoint + transform.up * 0.1f, -transform.up);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 0.2f) && hit.collider.gameObject == gameObject)
        {
            return hit.distance <= maxDistance;
        }

        return false;
    }

    private Vector3 GetSurfaceNormal(Vector3 worldPoint)
    {
        // Используем рейкаст для точного определения нормали
        Ray ray = new Ray(worldPoint + transform.up * 0.1f, -transform.up);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 0.2f) && hit.collider.gameObject == gameObject)
        {
            return hit.normal;
        }

        return transform.up;
    }

    // Альтернативный метод - генерация с меньшим количеством точек
    public void GenerateOptimizedPoints()
    {
        ClearExistingPoints();

        Mesh mesh = meshFilter.mesh;
        Bounds bounds = mesh.bounds;

        List<Vector3> validPoints = new List<Vector3>();

        for (float x = bounds.min.x; x <= bounds.max.x; x += pointSpacing)
        {
            for (float y = bounds.min.y; y <= bounds.max.y; y += pointSpacing)
            {
                for (float z = bounds.min.z; z <= bounds.max.z; z += pointSpacing)
                {
                    Vector3 localPoint = new Vector3(x, y, z);
                    Vector3 surfacePoint = GetExactSurfacePoint(localPoint);

                    // Проверяем расстояние до уже созданных точек
                    bool tooClose = false;
                    foreach (var existingPoint in validPoints)
                    {
                        if (Vector3.Distance(surfacePoint, existingPoint) < pointSpacing * 0.7f)
                        {
                            tooClose = true;
                            break;
                        }
                    }

                    if (!tooClose && IsPointOnMeshSurface(localPoint, maxDistanceFromSurface))
                    {
                        validPoints.Add(surfacePoint);
                        Vector3 normal = GetSurfaceNormal(surfacePoint);
                        CreateAttachmentPoint(surfacePoint, normal);
                    }
                }
            }
        }
    }

    private void OnDrawGizmos()
    {
        if (!showGizmos || generatedPointObjs == null) return;

        foreach (var point in generatedPointObjs)
        {
            if (point != null)
            {
                // Красный - активные сокеты
                // Серый - неактивные сокеты
                bool isActive = point.activeInHierarchy;
                Gizmos.color = isActive ? Color.cyan : Color.gray;

                Gizmos.DrawSphere(point.transform.position, 0.01f);

                // Стрелка нормали
                Gizmos.color = isActive ? Color.yellow : Color.gray;
                Gizmos.DrawRay(point.transform.position, point.transform.up * 0.03f);
            }
        }
    }
}