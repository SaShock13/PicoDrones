using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;
using System;
using System.Collections;

public class DynamicGraphicOptimizer : MonoBehaviour
{
    private UniversalRenderPipelineAsset urpAsset;
    public Action<float> RenderScaleChangedEvent;
    public Action<string> UpscaleModeChangedEvent;
    [SerializeField] private float defaultRS = 1;

    private void Awake()
    {
        urpAsset = GraphicsSettings.defaultRenderPipeline as UniversalRenderPipelineAsset;
    }

    private IEnumerator Start()
    {
        SetRenderScale(defaultRS);
        yield return new WaitForSeconds(0.5f);
        SetFSR_Upscaling();
    }

    public void SetRenderScale(float newRS)
    {
        if (urpAsset != null)
        {
            urpAsset.renderScale = newRS;
            RenderScaleChangedEvent?.Invoke(urpAsset.renderScale);

            //Debug.Log($"RenderScale is set up on {urpAsset.renderScale}");
        }
        else
        {

            //Debug.Log($"Cannot find URPAsset {this}, renderScale DID NOT changed");
        }
    }


    public void IncreaseRenderScale()
    {
        float newRS = GetCurrentRenderScale() + 0.1f;
        SetRenderScale(newRS);

    }
    public void DecreaseRenderScale()
    {
        float newRS = GetCurrentRenderScale() - 0.1f;
        SetRenderScale(newRS);

    }

    public void ResetRenderScale()
    {
        if (urpAsset != null)
        {
            urpAsset.renderScale = defaultRS;
            RenderScaleChangedEvent?.Invoke(urpAsset.renderScale);

            //Debug.Log($"RenderScale is set up on {urpAsset.renderScale}");
        }
        else
        {

            //Debug.Log($"Cannot find URPAsset {this}, renderScale DID NOT changed");
        }
    }



    public void SetFSR_Upscaling()
    {
        if (urpAsset != null)  urpAsset.upscalingFilter = UpscalingFilterSelection.FSR;
        //urpAsset.fsrOverrideSharpness = true;
        //urpAsset.fsrSharpness = 0.8f;
        // 2. Нужно принудительно обновить пайплайн
        //GraphicsSettings.defaultRenderPipeline = urpAsset;
        //QualitySettings.renderPipeline = urpAsset;

        // 3. Перезагрузить рендерер
        ForceURPUpdate(); // Принудительное обновление
        //UpscaleModeChangedEvent?.Invoke("FSR");

        Debug.Log($"upscalingFilter {urpAsset.upscalingFilter.ToString()}");

    }
    public void SetLinear_Upscaling()
    {
        if (urpAsset != null)  urpAsset.upscalingFilter = UpscalingFilterSelection.Linear;
        // 2. Нужно принудительно обновить пайплайн
        GraphicsSettings.defaultRenderPipeline = urpAsset;
        QualitySettings.renderPipeline = urpAsset;

        // 3. Перезагрузить рендерер
        ForceURPUpdate();// Принудительное обновление
        UpscaleModeChangedEvent?.Invoke("Linear");
        Debug.Log($"upscalingFilter {urpAsset.upscalingFilter.ToString()}");
    }
    public void SetPoint_Upscaling()
    {
        if (urpAsset != null)  urpAsset.upscalingFilter = UpscalingFilterSelection.Point;
        // 2. Нужно принудительно обновить пайплайн
        GraphicsSettings.defaultRenderPipeline = urpAsset;
        QualitySettings.renderPipeline = urpAsset;

        // 3. Перезагрузить рендерер
        ForceURPUpdate(); // Принудительное обновление
        UpscaleModeChangedEvent?.Invoke("Point");
        Debug.Log($"upscalingFilter {urpAsset.upscalingFilter.ToString()}");
    }

    private void ForceURPUpdate()
    {
        StartCoroutine(ReloadPipelineCoroutine());
    }

    private System.Collections.IEnumerator ReloadPipelineCoroutine()
    {
        // 1. Сохраняем текущий ассет
        var currentAsset = QualitySettings.renderPipeline;

        // 2. Устанавливаем null (деактивируем URP)
        QualitySettings.renderPipeline = null;
        GraphicsSettings.defaultRenderPipeline = null;

        // 3. Ждем один кадр
        yield return null;

        // 4. Восстанавливаем ассет
        QualitySettings.renderPipeline = currentAsset;
        GraphicsSettings.defaultRenderPipeline = currentAsset;

        Debug.Log("URP pipeline reloaded");
    }



    public float GetCurrentRenderScale()
    {
        return urpAsset!= null ? urpAsset.renderScale: 0f;
    }
}
