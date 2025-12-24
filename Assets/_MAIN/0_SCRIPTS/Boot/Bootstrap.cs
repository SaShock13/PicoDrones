using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;
/// <summary>
/// Задает порядок инициализации сервисов
/// </summary>
public class Bootstrap : IInitializable
{
    [Inject] private IEventBus _eventBus;
    [Inject] private IAppLogger _logger;
    [Inject] private IPerformanceMonitor _performanceMonitor;
    [Inject] private ISceneLoader _sceneLoader;
    [Inject] private IApplicationStateService _stateService;


    public void Initialize()
    {

        Debug.Log($"Bootstrap started Initializing {this}");


        _logger.Initialize();
        _eventBus.Initialize();
        _sceneLoader.Initialize();
        _stateService.Initialize();
        _performanceMonitor.Initialize();

        Debug.Log($"Bootstrap finished Initializing {this}");
    }
}
