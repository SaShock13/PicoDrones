using UnityEngine;
using System.Collections.Generic;
using System.IO;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class MeshCombinerWithSave : MonoBehaviour  // компилятор ругается при билде на шлем. Разобраться или просто закомментировать, и при необходимости раскомментировать!
{
    [Header("Mesh Combining Settings")]
    [SerializeField] private bool combineOnStart = false;
    [SerializeField] private bool destroyOriginalObjects = true;
    [SerializeField] private string combinedObjectName = "CombinedMesh";
    [SerializeField] private Material combinedMaterial;

    [Header("Save Settings")]
    [SerializeField] private string meshSavePath = "Assets/CombinedMeshes/";
    [SerializeField] private string meshAssetName = "CombinedMesh";

    [Header("Optimization")]
    [SerializeField] private bool generateLightmapUVs = false;
    [SerializeField] private bool createCollider = true;

    private Mesh combinedMesh; // Ссылка на созданный меш

//    private void Start()
//    {
//        if (combineOnStart)
//        {
//            CombineMeshes();
//        }
//    }

//    [ContextMenu("Combine Meshes")]
//    public void CombineMeshes()
//    {
//        MeshRenderer[] meshRenderers = GetComponentsInChildren<MeshRenderer>();
//        MeshFilter[] meshFilters = GetComponentsInChildren<MeshFilter>();

//        if (meshFilters.Length == 0)
//        {
//            Debug.LogWarning("No mesh filters found to combine!");
//            return;
//        }

//        List<MeshFilter> validMeshFilters = new List<MeshFilter>();
//        List<CombineInstance> combineInstances = new List<CombineInstance>();

//        for (int i = 0; i < meshFilters.Length; i++)
//        {
//            MeshFilter meshFilter = meshFilters[i];

//            if (meshFilter == null || meshFilter.sharedMesh == null ||
//                meshFilter.transform == transform || meshFilter.name.Contains("CombinedMesh"))
//                continue;

//            validMeshFilters.Add(meshFilter);
//        }

//        if (validMeshFilters.Count == 0)
//        {
//            Debug.LogWarning("No valid meshes found to combine!");
//            return;
//        }

//        // Создаем новый объект для объединенного меша
//        GameObject combinedObject = new GameObject(combinedObjectName);
//        combinedObject.transform.SetParent(transform);
//        combinedObject.transform.localPosition = Vector3.zero;
//        combinedObject.transform.localRotation = Quaternion.identity;
//        combinedObject.transform.localScale = Vector3.one;

//        MeshFilter combinedMeshFilter = combinedObject.AddComponent<MeshFilter>();
//        MeshRenderer combinedMeshRenderer = combinedObject.AddComponent<MeshRenderer>();

//        // Создаем меш
//        combinedMesh = new Mesh();
//        combinedMesh.name = meshAssetName + "_" + System.Guid.NewGuid().ToString();

//        if (WillExceed16BitIndexBuffer(combineInstances))
//        {
//            combinedMesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
//        }

//        // Заполняем CombineInstance
//        foreach (MeshFilter meshFilter in validMeshFilters)
//        {
//            CombineInstance combineInstance = new CombineInstance();
//            combineInstance.mesh = meshFilter.sharedMesh;
//            combineInstance.transform = meshFilter.transform.localToWorldMatrix;
//            combineInstances.Add(combineInstance);
//        }

//        combinedMesh.CombineMeshes(combineInstances.ToArray(), true);
//        combinedMesh.Optimize();

//        if (generateLightmapUVs)
//        {
//            Unwrapping.GenerateSecondaryUVSet(combinedMesh);
//        }

//        // Сохраняем меш как ассет (только в редакторе)
//#if UNITY_EDITOR
//        SaveMeshAsAsset(combinedMesh);
//#endif

//        combinedMeshFilter.mesh = combinedMesh;

//        // Настраиваем материал
//        if (combinedMaterial != null)
//        {
//            combinedMeshRenderer.material = combinedMaterial;
//        }
//        else
//        {
//            Material firstMaterial = GetFirstValidMaterial(validMeshFilters);
//            combinedMeshRenderer.material = firstMaterial != null ? firstMaterial :
//                new Material(Shader.Find("Standard"));
//        }

//        if (createCollider)
//        {
//            MeshCollider meshCollider = combinedObject.AddComponent<MeshCollider>();
//            meshCollider.sharedMesh = combinedMesh;
//            meshCollider.convex = false;
//        }

//        if (destroyOriginalObjects)
//        {
//            DestroyOriginalObjects(validMeshFilters);
//        }

//        Debug.Log($"Successfully combined {validMeshFilters.Count} meshes into one!");
//    }

//#if UNITY_EDITOR
//    private void SaveMeshAsAsset(Mesh mesh)
//    {
//        if (!Directory.Exists(meshSavePath))
//        {
//            Directory.CreateDirectory(meshSavePath);
//        }

//        string assetPath = meshSavePath + mesh.name + ".asset";

//        // Проверяем, существует ли уже меш с таким именем
//        Mesh existingMesh = AssetDatabase.LoadAssetAtPath<Mesh>(assetPath);
//        if (existingMesh != null)
//        {
//            // Если существует, используем существующий
//            combinedMesh = existingMesh;
//        }
//        else
//        {
//            // Создаем новый ассет
//            AssetDatabase.CreateAsset(mesh, assetPath);
//            AssetDatabase.SaveAssets();
//            AssetDatabase.Refresh();
//            Debug.Log($"Mesh saved as asset: {assetPath}");
//        }
//    }
//#endif

//    // Метод для использования существующего меша из ассета
//    public void UseExistingMesh(Mesh existingMesh)
//    {
//        if (existingMesh == null) return;

//        // Находим или создаем объект с объединенным мешем
//        MeshFilter existingFilter = GetComponentInChildren<MeshFilter>();
//        if (existingFilter != null && existingFilter.name.Contains("CombinedMesh"))
//        {
//            existingFilter.mesh = existingMesh;
//        }
//        else
//        {
//            GameObject combinedObject = new GameObject(combinedObjectName);
//            combinedObject.transform.SetParent(transform);
//            combinedObject.transform.localPosition = Vector3.zero;

//            MeshFilter meshFilter = combinedObject.AddComponent<MeshFilter>();
//            MeshRenderer meshRenderer = combinedObject.AddComponent<MeshRenderer>();

//            meshFilter.mesh = existingMesh;
//            meshRenderer.material = combinedMaterial != null ? combinedMaterial :
//                new Material(Shader.Find("Standard"));
//        }
//    }

//    private bool WillExceed16BitIndexBuffer(List<CombineInstance> combineInstances)
//    {
//        int totalVertices = 0;
//        foreach (CombineInstance instance in combineInstances)
//        {
//            if (instance.mesh != null)
//            {
//                totalVertices += instance.mesh.vertexCount;
//            }
//        }
//        return totalVertices > 65535;
//    }

//    private Material GetFirstValidMaterial(List<MeshFilter> meshFilters)
//    {
//        foreach (MeshFilter meshFilter in meshFilters)
//        {
//            MeshRenderer renderer = meshFilter.GetComponent<MeshRenderer>();
//            if (renderer != null && renderer.sharedMaterial != null)
//            {
//                return renderer.sharedMaterial;
//            }
//        }
//        return null;
//    }

//    private void DestroyOriginalObjects(List<MeshFilter> meshFiltersToDestroy)
//    {
//        foreach (MeshFilter meshFilter in meshFiltersToDestroy)
//        {
//            if (meshFilter != null && meshFilter.gameObject != null)
//            {
//                if (Application.isPlaying)
//                {
//                    Destroy(meshFilter.gameObject);
//                }
//                else
//                {
//                    DestroyImmediate(meshFilter.gameObject);
//                }
//            }
//        }
//    }

//    // Получить ссылку на созданный меш
//    public Mesh GetCombinedMesh()
//    {
//        return combinedMesh;
//    }
}