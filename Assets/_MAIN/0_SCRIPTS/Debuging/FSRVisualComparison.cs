// Добавьте этот скрипт для наглядного сравнения
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;
using UnityEngine;
using System.Collections;

public class FSRVisualComparison : MonoBehaviour
{
    //[Header("Тестовые параметры")]
    //[Range(0.1f, 1.0f)] public float renderScale = 0.6f;
    //[Range(0.0f, 1.0f)] public float fsrSharpness = 0.5f;

    //[Header("Сравнение бок о бок")]
    //public bool splitScreenComparison = true;
    //[Range(0.0f, 1.0f)] public float splitPosition = 0.5f;

    //private Material comparisonMaterial;
    //private Camera leftCamera, rightCamera;

    //void Start()
    //{
    //    CreateComparisonSetup();
    //    StartCoroutine(RunComparisonTest());
    //}

    //void CreateComparisonSetup()
    //{
    //    // Создаем две камеры для сравнения
    //    CreateComparisonCameras();

    //    // Создаем тестовую сцену с мелкими деталями
    //    //CreateTestScene();

    //    // Создаем материал для отображения разницы
    //    //comparisonMaterial = new Material(Shader.Find("Hidden/TextureDiff"));
    //}

    //void CreateComparisonCameras()
    //{
    //    // Левая камера: Linear upscaling
    //    GameObject leftCamObj = new GameObject("LinearCamera");
    //    leftCamera = leftCamObj.AddComponent<Camera>();
    //    leftCamera.depth = 0;
    //    leftCamera.rect = new Rect(0, 0, splitPosition, 1);

    //    // Правая камера: FSR upscaling  
    //    GameObject rightCamObj = new GameObject("FSRCamera");
    //    rightCamera = rightCamObj.AddComponent<Camera>();
    //    rightCamera.depth = 0;
    //    rightCamera.rect = new Rect(splitPosition, 0, 1 - splitPosition, 1);

    //    // Настройка URP для каждой камеры
    //    ConfigureCameraUpscaling(leftCamera, UpscalingFilterSelection.Point);
    //    ConfigureCameraUpscaling(rightCamera, UpscalingFilterSelection.FSR);
    //}

    //void ConfigureCameraUpscaling(Camera cam, UpscalingFilterSelection upscaler)
    //{
    //    // В URP нужно создавать отдельные Renderer Assets для сравнения
    //    // Это сложно, поэтому проще делать сравнение во времени
    //}

    //IEnumerator RunComparisonTest()
    //{
    //    Debug.Log("=== НАЧАЛО ТЕСТА FSR ===");

    //    UniversalRenderPipelineAsset urp =
    //        GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;

    //    // Тест 1: Только Linear (должно быть размыто)
    //    Debug.Log("ТЕСТ 1: Только Linear upscaling (ожидаем размытость)");
    //    urp.renderScale = renderScale;
    //    urp.upscalingFilter = UpscalingFilterSelection.Point;
    //    yield return new WaitForSeconds(3);

    //    // Тест 2: FSR с низкой резкостью
    //    Debug.Log("ТЕСТ 2: FSR с низкой резкостью (sharpness = 0.1)");
    //    urp.upscalingFilter = UpscalingFilterSelection.FSR;
    //    urp.fsrOverrideSharpness = true;
    //    urp.fsrSharpness = 0.1f;
    //    yield return new WaitForSeconds(3);

    //    // Тест 3: FSR с максимальной резкостью
    //    Debug.Log("ТЕСТ 3: FSR с максимальной резкостью (sharpness = 1.0)");
    //    urp.fsrOverrideSharpness = true;
    //    urp.fsrSharpness= 1.0f;
    //    yield return new WaitForSeconds(3);

    //    // Тест 4: Сравнение с нативным разрешением
    //    Debug.Log("ТЕСТ 4: Нативное разрешение (scale = 1.0)");
    //    urp.renderScale = 1.0f;
    //    urp.upscalingFilter = UpscalingFilterSelection.Point;
    //    yield return new WaitForSeconds(3);

    //    Debug.Log("=== КОНЕЦ ТЕСТА ===");
    //}
}