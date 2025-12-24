using UnityEngine;
using Zenject;

public class PerformanceMonitorInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.Bind<IPerformanceMonitor>()
           .To<MockPerformanceMonitor>()
           .AsSingle()
           .NonLazy();

        Debug.Log("[PerformanceMonitorInstaller] IPerformanceMonitor installed");
    }
}